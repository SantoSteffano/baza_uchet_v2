using Microsoft.Data.SqlClient;
using System.Data;

namespace baza_uchet
{
    public partial class formCitizenships : Form
    {
        public formCitizenships()
        {
            InitializeComponent();
            BackColor = GridStyle.PageBack;
            GridStyle.ApplyHeaderBanner(lblHeader);
            GridStyle.ApplyGrid(dgvCitizenships);
            GridStyle.ApplyAccentButton(btnAddCitizenship);
        }

        private void formCitizenships_Load(object sender, EventArgs e)
        {
            LoadCitizenships();
        }

        private void LoadCitizenships()
        {
            using var connection = new SqlConnection(DbConfig.ConnectionString);
            var adapter = new SqlDataAdapter("SELECT * FROM Гражданство", connection);
            var table = new DataTable();
            adapter.Fill(table);
            dgvCitizenships.DataSource = table;

            GridStyle.ShrinkIdColumn(dgvCitizenships);
        }

        private void btnAddCitizenship_Click(object sender, EventArgs e)
        {
            string name = Microsoft.VisualBasic.Interaction.InputBox(
                "Название страны:", "Добавление гражданства", "");

            if (string.IsNullOrWhiteSpace(name))
                return;

            using var connection = new SqlConnection(DbConfig.ConnectionString);
            connection.Open();
            var command = new SqlCommand("INSERT INTO Гражданство (Название) VALUES (@name)", connection);
            command.Parameters.AddWithValue("@name", name);
            command.ExecuteNonQuery();

            LoadCitizenships();
        }

        private void btnDeleteCitizenship_Click(object sender, EventArgs e)
        {
            if (dgvCitizenships.CurrentRow == null)
                return;

            int id = (int)dgvCitizenships.CurrentRow.Cells["ID"].Value;

            var confirm = MessageBox.Show(this, "Удалить выбранное гражданство?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes)
                return;

            try
            {
                using var connection = new SqlConnection(DbConfig.ConnectionString);
                connection.Open();
                var command = new SqlCommand("DELETE FROM Гражданство WHERE ID = @id", connection);
                command.Parameters.AddWithValue("@id", id);
                command.ExecuteNonQuery();

                LoadCitizenships();
            }
            catch (SqlException)
            {
                MessageBox.Show(this, "Нельзя удалить — это гражданство уже используется.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnBackCitizenship_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
