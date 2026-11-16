using Microsoft.Data.SqlClient;
using System.Data;

namespace baza_uchet
{
    public partial class formDocuments : Form
    {
        public formDocuments()
        {
            InitializeComponent();
            BackColor = GridStyle.PageBack;
            GridStyle.ApplyHeaderBanner(lblHeader);
            GridStyle.ApplyGrid(dgvDocuments);
            GridStyle.ApplyAccentButton(btnAddDocument);
        }

        private void formDocuments_Load(object sender, EventArgs e)
        {
            LoadGroups();
        }

        private void LoadGroups()
        {
            var table = new DataTable();
            table.Columns.Add("ID", typeof(int));
            table.Columns.Add("Название", typeof(string));
            table.Rows.Add(0, "Все");

            using var connection = new SqlConnection(DbConfig.ConnectionString);
            var adapter = new SqlDataAdapter("SELECT ID, Название FROM ТипДокументов", connection);
            var groups = new DataTable();
            adapter.Fill(groups);
            foreach (DataRow row in groups.Rows)
            {
                table.Rows.Add(row["ID"], row["Название"]);
            }

            cmbGroupFilter.DisplayMember = "Название";
            cmbGroupFilter.ValueMember = "ID";
            cmbGroupFilter.DataSource = table;
            cmbGroupFilter.SelectedIndex = 0;
        }

        private void cmbGroupFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDocuments();
        }

        private void LoadDocuments()
        {
            if (cmbGroupFilter.SelectedValue is not int groupId)
                return;

            using var connection = new SqlConnection(DbConfig.ConnectionString);
            string sql = groupId == 0
                ? "SELECT * FROM ВидыДокументов"
                : "SELECT * FROM ВидыДокументов WHERE ТипДокументаId = @groupId";

            var command = new SqlCommand(sql, connection);
            if (groupId != 0)
                command.Parameters.AddWithValue("@groupId", groupId);

            var adapter = new SqlDataAdapter(command);
            var table = new DataTable();
            adapter.Fill(table);
            dgvDocuments.DataSource = table;

            if (dgvDocuments.Columns["ТипДокументаId"] != null)
                dgvDocuments.Columns["ТипДокументаId"].Visible = false;

            GridStyle.ShrinkIdColumn(dgvDocuments);
        }

        private void btnAddDocument_Click(object sender, EventArgs e)
        {
            if (cmbGroupFilter.SelectedValue is not int groupId)
                return;

            if (groupId == 0)
            {
                MessageBox.Show(this, "Сначала выберите конкретную категорию — не «Все».", "Оповещение", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string name = Microsoft.VisualBasic.Interaction.InputBox(
                "Название вида документа:", "Добавление вида документа", "");

            if (string.IsNullOrWhiteSpace(name))
                return;

            using var connection = new SqlConnection(DbConfig.ConnectionString);
            connection.Open();
            var command = new SqlCommand("INSERT INTO ВидыДокументов (Название, ТипДокументаId) VALUES (@name, @groupId)", connection);
            command.Parameters.AddWithValue("@name", name);
            command.Parameters.AddWithValue("@groupId", groupId);
            command.ExecuteNonQuery();

            LoadDocuments();
        }

        private void btnDeleteDocument_Click(object sender, EventArgs e)
        {
            if (dgvDocuments.CurrentRow == null)
                return;

            int id = (int)dgvDocuments.CurrentRow.Cells["ID"].Value;

            var confirm = MessageBox.Show(this, "Удалить выбранный вид документа?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes)
                return;

            try
            {
                using var connection = new SqlConnection(DbConfig.ConnectionString);
                connection.Open();
                var command = new SqlCommand("DELETE FROM ВидыДокументов WHERE ID = @id", connection);
                command.Parameters.AddWithValue("@id", id);
                command.ExecuteNonQuery();

                LoadDocuments();
            }
            catch (SqlException)
            {
                MessageBox.Show(this, "Нельзя удалить — этот вид документа уже используется.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnBackDocument_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
