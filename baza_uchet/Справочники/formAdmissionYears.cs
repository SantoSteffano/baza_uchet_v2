using Microsoft.Data.SqlClient;
using System.Data;

namespace baza_uchet
{
    public partial class formAdmissionYears : Form
    {
        public formAdmissionYears()
        {
            InitializeComponent();
            BackColor = GridStyle.PageBack;
            GridStyle.ApplyHeaderBanner(lblHeader);
            GridStyle.ApplyGrid(dgvYears);
            GridStyle.ApplyAccentButton(btnAddYear);
        }

        private void formAdmissionYears_Load(object sender, EventArgs e)
        {
            LoadYears();
        }

        private void LoadYears()
        {
            using var connection = new SqlConnection(DbConfig.ConnectionString);
            var adapter = new SqlDataAdapter("SELECT * FROM ГодыНабора ORDER BY Год DESC", connection);
            var table = new DataTable();
            adapter.Fill(table);
            dgvYears.DataSource = table;

            GridStyle.ShrinkIdColumn(dgvYears);
        }

        private void btnAddYear_Click(object sender, EventArgs e)
        {
            string input = Microsoft.VisualBasic.Interaction.InputBox(
                "Год набора:", "Добавление года набора", DateTime.Now.Year.ToString());

            if (string.IsNullOrWhiteSpace(input))
                return;

            if (!int.TryParse(input, out int year))
            {
                MessageBox.Show(this, "Год должен быть числом.", "Оповещение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var connection = new SqlConnection(DbConfig.ConnectionString);
            connection.Open();
            var command = new SqlCommand("INSERT INTO ГодыНабора (Год, Активен) VALUES (@year, 1)", connection);
            command.Parameters.AddWithValue("@year", year);
            command.ExecuteNonQuery();

            LoadYears();
        }

        private void dgvYears_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int id = (int)dgvYears.Rows[e.RowIndex].Cells["ID"].Value;
            bool active = (bool)dgvYears.Rows[e.RowIndex].Cells["Активен"].Value;

            using var connection = new SqlConnection(DbConfig.ConnectionString);
            connection.Open();
            var command = new SqlCommand("UPDATE ГодыНабора SET Активен = @active WHERE ID = @id", connection);
            command.Parameters.AddWithValue("@active", !active);
            command.Parameters.AddWithValue("@id", id);
            command.ExecuteNonQuery();

            LoadYears();
        }

        private void btnDeleteYear_Click(object sender, EventArgs e)
        {
            if (dgvYears.CurrentRow == null)
                return;

            int id = (int)dgvYears.CurrentRow.Cells["ID"].Value;

            var confirm = MessageBox.Show(this, "Удалить выбранный год набора?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes)
                return;

            try
            {
                using var connection = new SqlConnection(DbConfig.ConnectionString);
                connection.Open();
                var command = new SqlCommand("DELETE FROM ГодыНабора WHERE ID = @id", connection);
                command.Parameters.AddWithValue("@id", id);
                command.ExecuteNonQuery();

                LoadYears();
            }
            catch (SqlException)
            {
                MessageBox.Show(this, "Нельзя удалить — есть конкурсы, привязанные к этому году.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnBackYear_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
