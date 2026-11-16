using Microsoft.Data.SqlClient;
using System.Data;

namespace baza_uchet
{
    public partial class formCompetitionDetail : Form
    {
        private readonly int? _competitionId;

        public formCompetitionDetail(int? competitionId)
        {
            InitializeComponent();
            _competitionId = competitionId;
        }

        private void formCompetitionDetail_Load(object sender, EventArgs e)
        {
            LoadYears();
            LoadDirections();

            if (_competitionId.HasValue)
            {
                LoadCompetition();
            }
        }

        private void LoadYears()
        {
            using var connection = new SqlConnection(DbConfig.ConnectionString);
            var table = new DataTable();
            new SqlDataAdapter("SELECT * FROM ГодыНабора ORDER BY Год DESC", connection).Fill(table);

            cmbYear.DisplayMember = "Год";
            cmbYear.ValueMember = "ID";
            cmbYear.DataSource = table;
            cmbYear.SelectedIndex = -1;
        }

        private void LoadDirections()
        {
            using var connection = new SqlConnection(DbConfig.ConnectionString);
            var table = new DataTable();
            new SqlDataAdapter("SELECT * FROM [Программы обучения] ORDER BY Название", connection).Fill(table);

            cmbDirection.DisplayMember = "Название";
            cmbDirection.ValueMember = "ID";
            cmbDirection.DataSource = table;
            cmbDirection.SelectedIndex = -1;
        }

        private void cmbDirection_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDirection.SelectedValue is not int directionId)
            {
                cmbProfile.Enabled = false;
                cmbProfile.DataSource = null;
                return;
            }

            LoadProfiles(directionId);
            cmbProfile.Enabled = true;
        }

        private void LoadProfiles(int directionId)
        {
            var table = new DataTable();
            table.Columns.Add("ID", typeof(int));
            table.Columns.Add("Название", typeof(string));
            table.Rows.Add(0, "Без профиля");

            using var connection = new SqlConnection(DbConfig.ConnectionString);
            var command = new SqlCommand("SELECT ID, Название FROM Профили WHERE НаправлениеId = @directionId ORDER BY Название", connection);
            command.Parameters.AddWithValue("@directionId", directionId);
            var profiles = new DataTable();
            new SqlDataAdapter(command).Fill(profiles);
            foreach (DataRow row in profiles.Rows)
            {
                table.Rows.Add(row["ID"], row["Название"]);
            }

            cmbProfile.DisplayMember = "Название";
            cmbProfile.ValueMember = "ID";
            cmbProfile.DataSource = table;
            cmbProfile.SelectedIndex = 0;
        }

        private void LoadCompetition()
        {
            using var connection = new SqlConnection(DbConfig.ConnectionString);
            var command = new SqlCommand("SELECT * FROM Конкурсы WHERE ID = @id", connection);
            command.Parameters.AddWithValue("@id", _competitionId!.Value);

            connection.Open();
            using var reader = command.ExecuteReader();
            if (!reader.Read()) return;

            cmbYear.SelectedValue = (int)reader["ГодНабораId"];
            cmbDirection.SelectedValue = (int)reader["НаправлениеId"];

            if (reader["ПрофильId"] != DBNull.Value)
                cmbProfile.SelectedValue = (int)reader["ПрофильId"];

            cmbForm.SelectedItem = reader["ФормаОбучения"].ToString();
            cmbBasis.SelectedItem = reader["Основание"].ToString();
        }

        private bool ValidateRequiredFields()
        {
            var missing = new List<string>();

            if (cmbYear.SelectedValue is not int) missing.Add("Год набора");
            if (cmbDirection.SelectedValue is not int) missing.Add("Направление");
            if (cmbForm.SelectedItem == null) missing.Add("Форма обучения");
            if (cmbBasis.SelectedItem == null) missing.Add("Основание");

            if (missing.Count > 0)
            {
                MessageBox.Show(this,
                    "Не заполнены обязательные поля:\n" + string.Join("\n", missing),
                    "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateRequiredFields()) return;

            int yearId = (int)cmbYear.SelectedValue!;
            int directionId = (int)cmbDirection.SelectedValue!;
            object profileId = cmbProfile.SelectedValue is int pid && pid != 0 ? pid : DBNull.Value;

            using var connection = new SqlConnection(DbConfig.ConnectionString);
            connection.Open();

            SqlCommand command;

            if (_competitionId.HasValue)
            {
                command = new SqlCommand(@"
                    UPDATE Конкурсы SET
                        ГодНабораId = @yearId,
                        НаправлениеId = @directionId,
                        ПрофильId = @profileId,
                        ФормаОбучения = @form,
                        Основание = @basis
                    WHERE ID = @id", connection);
                command.Parameters.AddWithValue("@id", _competitionId.Value);
            }
            else
            {
                command = new SqlCommand(@"
                    INSERT INTO Конкурсы (ГодНабораId, НаправлениеId, ПрофильId, ФормаОбучения, Основание)
                    VALUES (@yearId, @directionId, @profileId, @form, @basis)", connection);
            }

            command.Parameters.AddWithValue("@yearId", yearId);
            command.Parameters.AddWithValue("@directionId", directionId);
            command.Parameters.AddWithValue("@profileId", profileId);
            command.Parameters.AddWithValue("@form", cmbForm.SelectedItem!.ToString());
            command.Parameters.AddWithValue("@basis", cmbBasis.SelectedItem!.ToString());

            command.ExecuteNonQuery();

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
