using Microsoft.Data.SqlClient;
using System.Data;

namespace baza_uchet
{
    public partial class formLanguages : Form
    {
        public formLanguages()
        {
            InitializeComponent();
            BackColor = GridStyle.PageBack;
            GridStyle.ApplyHeaderBanner(lblHeader);
            GridStyle.ApplyGrid(dgvLanguages);
            GridStyle.ApplyAccentButton(btnAddLanguage);
        }

        private void formLanguages_Load(object sender, EventArgs e)
        {
            LoadLanguages();
        }

        private void LoadLanguages()
        {
            using var connection = new SqlConnection(DbConfig.ConnectionString);
            var adapter = new SqlDataAdapter("SELECT * FROM ЯзыкиИзучения", connection);
            var table = new DataTable();
            adapter.Fill(table);
            dgvLanguages.DataSource = table;

            GridStyle.ShrinkIdColumn(dgvLanguages);
        }

        private void btnAddLanguage_Click(object sender, EventArgs e)
        {
            string name = Microsoft.VisualBasic.Interaction.InputBox(
                "Название языка:", "Добавление языка", "");

            if (string.IsNullOrWhiteSpace(name))
                return;

            using var connection = new SqlConnection(DbConfig.ConnectionString);
            connection.Open();
            var command = new SqlCommand("INSERT INTO ЯзыкиИзучения (Название) VALUES (@name)", connection);
            command.Parameters.AddWithValue("@name", name);
            command.ExecuteNonQuery();

            LoadLanguages();
        }

        private void btnDeleteLanguage_Click(object sender, EventArgs e)
        {
            if (dgvLanguages.CurrentRow == null)
                return;

            int id = (int)dgvLanguages.CurrentRow.Cells["ID"].Value;

            var confirm = MessageBox.Show(this, "Удалить выбранный язык?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes)
                return;

            try
            {
                using var connection = new SqlConnection(DbConfig.ConnectionString);
                connection.Open();
                var command = new SqlCommand("DELETE FROM ЯзыкиИзучения WHERE ID = @id", connection);
                command.Parameters.AddWithValue("@id", id);
                command.ExecuteNonQuery();

                LoadLanguages();
            }
            catch (SqlException)
            {
                MessageBox.Show(this, "Нельзя удалить — этот язык уже используется.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnBackLanguage_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
