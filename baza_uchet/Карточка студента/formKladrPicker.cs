using Microsoft.Data.SqlClient;
using System.Data;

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

        public formKladrPicker()
        {
            InitializeComponent();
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
            return "Название LIKE '%" + text.Trim().Replace("'", "''") + "%'";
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

            _citiesView = new DataView(table);

            BindList(cmbCity, _citiesView);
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
        }

        private void BindList(ComboBox combo, DataView? view)
        {
            _bindingLists = true;
            try
            {
                combo.DisplayMember = "Название";
                combo.ValueMember = "ID";
                combo.DataSource = view;
                combo.SelectedIndex = -1;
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
