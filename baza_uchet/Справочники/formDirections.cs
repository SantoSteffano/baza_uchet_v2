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
            dgvDirections.CurrentCellChanged += (_, _) =>
                btnEditDirection.Enabled = dgvDirections.CurrentRow != null;
            dgvDirections.CellDoubleClick += (_, e) =>
            {
                if (e.RowIndex >= 0)
                    EditDirection();
            };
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
            var adapter = new SqlDataAdapter("SELECT ID, Название FROM Подразделения ORDER BY Название, ID", connection);
            var departments = new DataTable();
            adapter.Fill(departments);
            int defaultIndex = 0;
            foreach (DataRow row in departments.Rows)
            {
                if (defaultIndex == 0 && IsVshte(row.Field<string>("Название")))
                    defaultIndex = table.Rows.Count;
                table.Rows.Add(row["ID"], row["Название"]);
            }

            cmbDepartmentFilter.DisplayMember = "Название";
            cmbDepartmentFilter.ValueMember = "ID";
            cmbDepartmentFilter.DataSource = table;
            cmbDepartmentFilter.SelectedIndex = defaultIndex;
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
            {
                MessageBox.Show(this, "Сначала добавьте или выберите год набора.", Text);
                return;
            }

            if (cmbDepartmentFilter.SelectedValue is not int departmentId || departmentId == 0)
            {
                MessageBox.Show(this, "Сначала выберите конкретное подразделение — не «Все».", "Оповещение", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var editor = new formDirectionEditor(null, departmentId, yearId, IsVshte(cmbDepartmentFilter.Text));
            if (FormNavigation.ShowDialog(this, editor) == DialogResult.OK)
                LoadDirections();
        }

        private void btnEditDirection_Click(object sender, EventArgs e) => EditDirection();

        private void EditDirection()
        {
            if (dgvDirections.CurrentRow is not { } row || row.Cells["ID"].Value is not int id)
                return;

            using var editor = new formDirectionEditor(id, 0, 0, IsVshte(row.Cells["Подразделение"].Value as string));
            if (FormNavigation.ShowDialog(this, editor) == DialogResult.OK)
                LoadDirections();
        }

        private static bool IsVshte(string? name) =>
            string.Equals(name?.Trim(), "ВШТЭ", StringComparison.OrdinalIgnoreCase);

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
            catch (SqlException error) when (error.Number == 547)
            {
                MessageBox.Show(this, "Направление используется в заявлениях, карточках или профилях.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException)
            {
                MessageBox.Show(this, "Не удалось удалить направление.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnBackDirection_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
