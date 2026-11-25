using Microsoft.Data.SqlClient;
using System.Data;
using System.Text.RegularExpressions;

namespace baza_uchet
{
    public partial class formKladrPicker : Form
    {
        public string SelectedRegion { get; private set; } = "";
        public string SelectedCity { get; private set; } = "";
        public string SelectedStreet { get; private set; } = "";

        private DataView? _regionsView;
        private DataView? _citiesView;
        private DataView? _streetsView;
        private bool _bindingLists;
        private readonly Label _addressHint = GridStyle.CreateHint("Сначала выберите регион.");

        public formKladrPicker()
        {
            InitializeComponent();
            ClientSize = new Size(620, 300);
            Padding = new Padding(12);
            BackColor = GridStyle.PageBack;
            lblRegion.Text = "Регион/Область";
            lblCity.Text = "Город/Населённый пункт";
            var section = new GroupBox
            {
                Text = "Адрес", Dock = DockStyle.Top, AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink
            };
            GridStyle.FillFieldSection(section, 175,
                (lblRegion, cmbRegion), (lblCity, cmbCity), (lblStreet, cmbStreet));
            var actions = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom, AutoSize = true, FlowDirection = FlowDirection.RightToLeft
            };
            actions.Controls.AddRange(new Control[] { btnSelect, btnCancel });
            GridStyle.ApplyAccentButton(btnSelect);
            _addressHint.Dock = DockStyle.Fill;
            var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.Controls.Add(section, 0, 0);
            root.Controls.Add(_addressHint, 0, 1);
            root.Controls.Add(actions, 0, 2);
            Controls.Add(root);
            AcceptButton = btnSelect;
            CancelButton = btnCancel;
        }

        private void formKladrPicker_Load(object sender, EventArgs e)
        {
            try
            {
                LoadRegions();
            }
            catch (SqlException error)
            {
                ShowLookupError("регионы", error);
                DialogResult = DialogResult.Cancel;
            }
        }

        private static string BuildContainsFilter(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return "";
            return "Название LIKE '%" + string.Concat(text.Trim().Select(character => character switch
            {
                '\'' => "''", '[' => "[[]", ']' => "[]]", '%' => "[%]", '*' => "[*]", _ => character.ToString()
            })) + "%'";
        }

        private void LoadRegions()
        {
            using var connection = new SqlConnection(DbConfig.ConnectionString);
            var table = new DataTable();
            new SqlDataAdapter("SELECT * FROM КладрРегионы ORDER BY Название", connection).Fill(table);

            _regionsView = new DataView(table);
            BindList(cmbRegion, _regionsView);
        }

        private void cmbRegion_TextUpdate(object sender, EventArgs e)
        {
            if (_regionsView == null) return;
            _regionsView.RowFilter = BuildContainsFilter(cmbRegion.Text);
            if (cmbRegion.Focused) cmbRegion.DroppedDown = true;
        }

        private void cmbRegion_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_bindingLists)
                return;

            _addressHint.Text = "Выберите населённый пункт, затем улицу.";
            _citiesView = _streetsView = null;
            BindList(cmbCity, null);
            BindList(cmbStreet, null);
            if (cmbRegion.SelectedValue is not int regionId)
                return;

            try
            {
                LoadCities(regionId);
            }
            catch (SqlException error)
            {
                ShowLookupError("населённые пункты", error);
            }
        }

        private void LoadCities(int regionId)
        {
            using var connection = new SqlConnection(DbConfig.ConnectionString);
            var table = new DataTable();
            using var command = new SqlCommand("SELECT ID, Название FROM КладрНаселенныеПункты WHERE РегионId = @regionId ORDER BY Название", connection);
            command.Parameters.AddWithValue("@regionId", regionId);
            new SqlDataAdapter(command).Fill(table);

            string? federalCity = FederalCityName(cmbRegion.Text);
            DataRow? city = null;
            if (federalCity is not null)
            {
                city = table.AsEnumerable().FirstOrDefault(row => NormalizeCity(row.Field<string>("Название")!) == federalCity)
                    ?? (federalCity == "Санкт-Петербург"
                        ? table.AsEnumerable().FirstOrDefault(row => NormalizeCity(row.Field<string>("Название")!) == "Ленинград")
                        : null);
                if (city is null)
                {
                    // The city itself is also a region. Never substitute a suburb's streets.
                    city = table.NewRow();
                    city["ID"] = 0;
                    city["Название"] = "г. " + federalCity;
                    table.Rows.InsertAt(city, 0);
                }
                city["Название"] = "г. " + federalCity;
            }
            _citiesView = new DataView(table);
            BindList(cmbCity, _citiesView);
            if (city is not null)
                cmbCity.SelectedValue = city["ID"];
        }

        private void cmbCity_TextUpdate(object sender, EventArgs e)
        {
            if (_citiesView == null) return;
            _citiesView.RowFilter = BuildContainsFilter(cmbCity.Text);
            if (cmbCity.Focused) cmbCity.DroppedDown = true;
        }

        private void cmbCity_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_bindingLists)
                return;

            _streetsView = null;
            BindList(cmbStreet, null);
            if (cmbCity.SelectedValue is not int cityId)
                return;
            if (cityId == 0)
            {
                _addressHint.Text = "Город определён по региону. Его улиц нет в текущем КЛАДР. " +
                    "Для улицы используйте ручной ввод адреса в карточке или дополните справочник. " +
                    "Для пригорода выберите его в списке населённых пунктов.";
                return;
            }

            try
            {
                LoadStreets(cityId);
            }
            catch (SqlException error)
            {
                ShowLookupError("улицы", error);
            }
        }

        private void LoadStreets(int cityId)
        {
            using var connection = new SqlConnection(DbConfig.ConnectionString);
            var table = new DataTable();
            using var command = new SqlCommand("SELECT ID, Название FROM КладрУлицы WHERE НаселенныйПунктId = @cityId ORDER BY Название", connection);
            command.Parameters.AddWithValue("@cityId", cityId);
            new SqlDataAdapter(command).Fill(table);

            _streetsView = new DataView(table);

            BindList(cmbStreet, _streetsView);
            _addressHint.Text = table.Rows.Count == 0
                ? "В КЛАДР нет улиц для выбранного населённого пункта. Можно сохранить адрес без улицы или ввести её вручную в карточке."
                : FederalCityName(cmbRegion.Text) is not null
                    ? "Город выбран автоматически по региону. Если нужен пригород, выберите его в списке населённых пунктов."
                    : "Выберите улицу. Если у адреса нет улицы, поле можно оставить пустым.";
        }

        internal static string? FederalCityName(string region) => NormalizeCity(region).ToLowerInvariant() switch
        {
            "санкт-петербург" => "Санкт-Петербург",
            "москва" => "Москва",
            "севастополь" => "Севастополь",
            _ => null
        };

        private static string NormalizeCity(string name) => Regex.Replace(
            name.Trim(), @"^(?:город\s+|г\.\s*|г\s+)|(?:\s+город|\s+г\.?)$", "", RegexOptions.IgnoreCase).Trim();

        private void BindList(ComboBox combo, DataView? view)
        {
            _bindingLists = true;
            try
            {
                combo.DisplayMember = "Название";
                combo.ValueMember = "ID";
                combo.DataSource = view;
                combo.SelectedIndex = -1;
                combo.Text = "";
                combo.Enabled = view is not null;
            }
            finally
            {
                _bindingLists = false;
            }
        }

        private void ShowLookupError(string part, SqlException error) =>
            MessageBox.Show(this, $"Не удалось загрузить {part}. Код SQL — {error.Number}.",
                "КЛАДР", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        private void cmbStreet_TextUpdate(object sender, EventArgs e)
        {
            if (_streetsView == null) return;
            _streetsView.RowFilter = BuildContainsFilter(cmbStreet.Text);
            if (cmbStreet.Focused) cmbStreet.DroppedDown = true;
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (cmbRegion.SelectedValue is not int || cmbCity.SelectedValue is not int)
            {
                MessageBox.Show(this, "Выберите регион и населённый пункт.", "Оповещение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbStreet.SelectedValue is not int && !string.IsNullOrWhiteSpace(cmbStreet.Text))
            {
                MessageBox.Show(this, "Выберите улицу из списка или очистите поле.", "КЛАДР",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            SelectedRegion = cmbRegion.Text;
            SelectedCity = cmbCity.Text;
            SelectedStreet = cmbStreet.SelectedValue is int ? cmbStreet.Text : "";

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
