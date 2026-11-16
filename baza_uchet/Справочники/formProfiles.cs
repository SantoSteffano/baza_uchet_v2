using Microsoft.Data.SqlClient;
using System.Data;

namespace baza_uchet
{
    public partial class formProfiles : Form
    {
        public formProfiles()
        {
            InitializeComponent();
            BackColor = GridStyle.PageBack;
            GridStyle.ApplyHeaderBanner(lblHeader);
            GridStyle.ApplyGrid(dgvProfiles);
            GridStyle.ApplyAccentButton(btnAddProfile);
        }

        private void formProfiles_Load(object sender, EventArgs e)
        {
            LoadYears();
            LoadDepartments();
        }

        private void LoadYears()
        {
            using var connection = new SqlConnection(DbConfig.ConnectionString);
            var table = new DataTable();
            new SqlDataAdapter("SELECT ID, Год, Активен FROM ГодыНабора ORDER BY Год DESC", connection).Fill(table);

            cmbYearFilter.DisplayMember = "Год";
            cmbYearFilter.ValueMember = "ID";
            cmbYearFilter.DataSource = table;

            int defaultIndex = 0;
            for (int i = 0; i < table.Rows.Count; i++)
            {
                if ((bool)table.Rows[i]["Активен"]) { defaultIndex = i; break; }
            }
            if (table.Rows.Count > 0)
                cmbYearFilter.SelectedIndex = defaultIndex;
        }

        private void LoadDepartments()
        {
            var table = new DataTable();
            table.Columns.Add("ID", typeof(int));
            table.Columns.Add("Название", typeof(string));
            table.Rows.Add(0, "Все");

            using var connection = new SqlConnection(DbConfig.ConnectionString);
            var adapter = new SqlDataAdapter("SELECT ID, Название FROM Подразделения", connection);
            var departments = new DataTable();
            adapter.Fill(departments);
            foreach (DataRow row in departments.Rows)
            {
                table.Rows.Add(row["ID"], row["Название"]);
            }

            cmbDepartmentFilter.DisplayMember = "Название";
            cmbDepartmentFilter.ValueMember = "ID";
            cmbDepartmentFilter.DataSource = table;
            cmbDepartmentFilter.SelectedIndex = 0;
        }

        private void cmbYearFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDirections();
        }

        private void cmbDepartmentFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDirections();
        }

        private void LoadDirections()
        {
            if (cmbYearFilter.SelectedValue is not int yearId)
                return;
            if (cmbDepartmentFilter.SelectedValue is not int departmentId)
                return;

            using var connection = new SqlConnection(DbConfig.ConnectionString);
            var command = new SqlCommand(
                "SELECT ID, Название FROM [Программы обучения] WHERE ГодНабораId = @yearId" +
                (departmentId == 0 ? "" : " AND ПодразделениеId = @departmentId") +
                " ORDER BY Название", connection);
            command.Parameters.AddWithValue("@yearId", yearId);
            if (departmentId != 0)
                command.Parameters.AddWithValue("@departmentId", departmentId);

            var directions = new DataTable();
            new SqlDataAdapter(command).Fill(directions);

            cmbDirectionFilter.DisplayMember = "Название";
            cmbDirectionFilter.ValueMember = "ID";
            cmbDirectionFilter.DataSource = directions;
            cmbDirectionFilter.SelectedIndex = -1;
        }

        private void cmbDirectionFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadProfiles();
        }

        private void LoadProfiles()
        {
            if (cmbDirectionFilter.SelectedValue is not int directionId)
            {
                dgvProfiles.DataSource = null;
                return;
            }

            using var connection = new SqlConnection(DbConfig.ConnectionString);
            var command = new SqlCommand("SELECT * FROM Профили WHERE НаправлениеId = @directionId", connection);
            command.Parameters.AddWithValue("@directionId", directionId);

            var adapter = new SqlDataAdapter(command);
            var table = new DataTable();
            adapter.Fill(table);
            dgvProfiles.DataSource = table;

            if (dgvProfiles.Columns["НаправлениеId"] != null)
                dgvProfiles.Columns["НаправлениеId"].Visible = false;

            GridStyle.ShrinkIdColumn(dgvProfiles);
        }

        private void btnAddProfile_Click(object sender, EventArgs e)
        {
            if (cmbDirectionFilter.SelectedValue is not int directionId)
            {
                MessageBox.Show(this, "Сначала выберите конкретное направление.", "Оповещение", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string name = Microsoft.VisualBasic.Interaction.InputBox(
                "Название профиля:", "Добавление профиля", "");

            if (string.IsNullOrWhiteSpace(name))
                return;

            using var connection = new SqlConnection(DbConfig.ConnectionString);
            connection.Open();
            var command = new SqlCommand("INSERT INTO Профили (Название, НаправлениеId) VALUES (@name, @directionId)", connection);
            command.Parameters.AddWithValue("@name", name);
            command.Parameters.AddWithValue("@directionId", directionId);
            command.ExecuteNonQuery();

            LoadProfiles();
        }

        private void btnDeleteProfile_Click(object sender, EventArgs e)
        {
            if (dgvProfiles.CurrentRow == null)
                return;

            int id = (int)dgvProfiles.CurrentRow.Cells["ID"].Value;

            var confirm = MessageBox.Show(this, "Удалить выбранный профиль?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes)
                return;

            try
            {
                using var connection = new SqlConnection(DbConfig.ConnectionString);
                connection.Open();
                var command = new SqlCommand("DELETE FROM Профили WHERE ID = @id", connection);
                command.Parameters.AddWithValue("@id", id);
                command.ExecuteNonQuery();

                LoadProfiles();
            }
            catch (SqlException)
            {
                MessageBox.Show(this, "Нельзя удалить — этот профиль уже используется в конкурсах.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnBackProfile_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
