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

        public formKladrPicker()
        {
            InitializeComponent();
        }

        private void formKladrPicker_Load(object sender, EventArgs e)
        {
            LoadRegions();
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

            cmbRegion.DisplayMember = "Название";
            cmbRegion.ValueMember = "ID";
            cmbRegion.DataSource = _regionsView;
            cmbRegion.SelectedIndex = -1;
        }

        private void cmbRegion_TextUpdate(object sender, EventArgs e)
        {
            if (_regionsView == null) return;
            _regionsView.RowFilter = BuildContainsFilter(cmbRegion.Text);
            if (cmbRegion.Focused) cmbRegion.DroppedDown = true;
        }

        private void cmbRegion_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbRegion.SelectedValue is not int regionId)
            {
                cmbCity.Enabled = false;
                cmbCity.DataSource = null;
                cmbStreet.Enabled = false;
                cmbStreet.DataSource = null;
                return;
            }

            LoadCities(regionId);
            cmbCity.Enabled = true;
        }

        private void LoadCities(int regionId)
        {
            using var connection = new SqlConnection(DbConfig.ConnectionString);
            var table = new DataTable();
            var command = new SqlCommand("SELECT * FROM КладрНаселенныеПункты WHERE РегионId = @regionId ORDER BY Название", connection);
            command.Parameters.AddWithValue("@regionId", regionId);
            new SqlDataAdapter(command).Fill(table);

            _citiesView = new DataView(table);

            cmbCity.DisplayMember = "Название";
            cmbCity.ValueMember = "ID";
            cmbCity.DataSource = _citiesView;
            cmbCity.SelectedIndex = -1;
        }

        private void cmbCity_TextUpdate(object sender, EventArgs e)
        {
            if (_citiesView == null) return;
            _citiesView.RowFilter = BuildContainsFilter(cmbCity.Text);
            if (cmbCity.Focused) cmbCity.DroppedDown = true;
        }

        private void cmbCity_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCity.SelectedValue is not int cityId)
            {
                cmbStreet.Enabled = false;
                cmbStreet.DataSource = null;
                return;
            }

            LoadStreets(cityId);
            cmbStreet.Enabled = true;
        }

        private void LoadStreets(int cityId)
        {
            using var connection = new SqlConnection(DbConfig.ConnectionString);
            var table = new DataTable();
            var command = new SqlCommand("SELECT * FROM КладрУлицы WHERE НаселенныйПунктId = @cityId ORDER BY Название", connection);
            command.Parameters.AddWithValue("@cityId", cityId);
            new SqlDataAdapter(command).Fill(table);

            _streetsView = new DataView(table);

            cmbStreet.DisplayMember = "Название";
            cmbStreet.ValueMember = "ID";
            cmbStreet.DataSource = _streetsView;
            cmbStreet.SelectedIndex = -1;
        }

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
