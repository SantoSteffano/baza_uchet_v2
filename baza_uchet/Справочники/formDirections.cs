using Microsoft.Data.SqlClient;
using System.Data;

namespace baza_uchet
{
    public partial class formDirections : Form
    {
        public formDirections()
        {
            InitializeComponent();
            BackColor = GridStyle.PageBack;
            GridStyle.ApplyHeaderBanner(lblHeader);
            GridStyle.ApplyGrid(dgvDirections);
            GridStyle.ApplyAccentButton(btnAddDirection);
        }

        private void formDirections_Load(object sender, EventArgs e)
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
                @"SELECT п.ID, п.Название, ISNULL(под.Название, '') AS Подразделение
                  FROM [Программы обучения] п
                  LEFT JOIN Подразделения под ON п.ПодразделениеId = под.ID
                  WHERE п.ГодНабораId = @yearId" +
                (departmentId == 0 ? "" : " AND п.ПодразделениеId = @departmentId") +
                " ORDER BY п.Название", connection);
            command.Parameters.AddWithValue("@yearId", yearId);
            if (departmentId != 0)
                command.Parameters.AddWithValue("@departmentId", departmentId);

            var adapter = new SqlDataAdapter(command);
            var table = new DataTable();
            adapter.Fill(table);
            dgvDirections.DataSource = table;

            GridStyle.ShrinkIdColumn(dgvDirections);
        }

        private void btnAddDirection_Click(object sender, EventArgs e)
        {
            if (cmbYearFilter.SelectedValue is not int yearId)
                return;

            if (cmbDepartmentFilter.SelectedValue is not int departmentId || departmentId == 0)
            {
                MessageBox.Show(this, "Сначала выберите конкретное подразделение — не «Все».", "Оповещение", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string name = Microsoft.VisualBasic.Interaction.InputBox(
                "Название направления:", "Добавление направления", "");

            if (string.IsNullOrWhiteSpace(name))
                return;

            using var connection = new SqlConnection(DbConfig.ConnectionString);
            connection.Open();
            var command = new SqlCommand("INSERT INTO [Программы обучения] (Название, ПодразделениеId, ГодНабораId) VALUES (@name, @departmentId, @yearId)", connection);
            command.Parameters.AddWithValue("@name", name);
            command.Parameters.AddWithValue("@departmentId", departmentId);
            command.Parameters.AddWithValue("@yearId", yearId);
            command.ExecuteNonQuery();

            LoadDirections();
        }

        private void btnDeleteDirection_Click(object sender, EventArgs e)
        {
            if (dgvDirections.CurrentRow == null)
                return;

            int id = (int)dgvDirections.CurrentRow.Cells["ID"].Value;

            var confirm = MessageBox.Show(this, "Удалить выбранное направление?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes)
                return;

            try
            {
                using var connection = new SqlConnection(DbConfig.ConnectionString);
                connection.Open();
                var command = new SqlCommand("DELETE FROM [Программы обучения] WHERE ID = @id", connection);
                command.Parameters.AddWithValue("@id", id);
                command.ExecuteNonQuery();

                LoadDirections();
            }
            catch (SqlException)
            {
                MessageBox.Show(this, "Нельзя удалить — есть студенты или профили, привязанные к этому направлению.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnBackDirection_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
