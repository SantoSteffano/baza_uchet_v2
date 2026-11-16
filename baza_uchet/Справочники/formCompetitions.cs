using Microsoft.Data.SqlClient;
using System.Data;

namespace baza_uchet
{
    public partial class formCompetitions : Form
    {
        public formCompetitions()
        {
            InitializeComponent();
            BackColor = GridStyle.PageBack;
            GridStyle.ApplyHeaderBanner(lblHeader);
            GridStyle.ApplyGrid(dgvCompetitions);
            GridStyle.ApplyAccentButton(btnAddCompetition);
        }

        private void formCompetitions_Load(object sender, EventArgs e)
        {
            LoadCompetitions();
        }

        private void LoadCompetitions()
        {
            using var connection = new SqlConnection(DbConfig.ConnectionString);
            var adapter = new SqlDataAdapter(@"
                SELECT к.ID, гн.Год AS [Год набора], п.Название AS Направление,
                    ISNULL(пр.Название, '') AS Профиль, к.ФормаОбучения AS [Форма обучения], к.Основание
                FROM Конкурсы к
                JOIN ГодыНабора гн ON к.ГодНабораId = гн.ID
                JOIN [Программы обучения] п ON к.НаправлениеId = п.ID
                LEFT JOIN Профили пр ON к.ПрофильId = пр.ID
                ORDER BY гн.Год DESC, п.Название", connection);
            var table = new DataTable();
            adapter.Fill(table);
            dgvCompetitions.DataSource = table;

            GridStyle.ShrinkIdColumn(dgvCompetitions);
        }

        private void btnAddCompetition_Click(object sender, EventArgs e)
        {
            OpenCompetitionDetail(null);
        }

        private void dgvCompetitions_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int id = (int)dgvCompetitions.Rows[e.RowIndex].Cells["ID"].Value;
            OpenCompetitionDetail(id);
        }

        private void OpenCompetitionDetail(int? competitionId)
        {
            using var form = new formCompetitionDetail(competitionId);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                LoadCompetitions();
            }
        }

        private void btnDeleteCompetition_Click(object sender, EventArgs e)
        {
            if (dgvCompetitions.CurrentRow == null)
                return;

            int id = (int)dgvCompetitions.CurrentRow.Cells["ID"].Value;

            var confirm = MessageBox.Show(this, "Удалить выбранный конкурс?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes)
                return;

            try
            {
                using var connection = new SqlConnection(DbConfig.ConnectionString);
                connection.Open();
                var command = new SqlCommand("DELETE FROM Конкурсы WHERE ID = @id", connection);
                command.Parameters.AddWithValue("@id", id);
                command.ExecuteNonQuery();

                LoadCompetitions();
            }
            catch (SqlException)
            {
                MessageBox.Show(this, "Нельзя удалить — есть заявления, привязанные к этому конкурсу.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnBackCompetition_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
