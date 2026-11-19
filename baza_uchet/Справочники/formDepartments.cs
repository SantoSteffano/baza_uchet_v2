using Microsoft.Data.SqlClient;
using System.Data;

namespace baza_uchet
{
    public partial class formDepartments : Form
    {
        public formDepartments()
        {
            InitializeComponent();
            BackColor = GridStyle.PageBack;
            GridStyle.ApplyHeaderBanner(lblHeader);
            GridStyle.ApplyGrid(dgvDepartments);
            GridStyle.ApplyAccentButton(btnAddDepartment);
            LookupEditing.Arrange(this, lblHeader, dgvDepartments, btnAddDepartment, btnDeleteDepartment, btnBackDepartment,
                () => LookupEditing.EditName(this, dgvDepartments, "Подразделения", LoadDepartments));
        }

        private void formDepartments_Load(object sender, EventArgs e)
        {
            LoadDepartments();
        }

        private void LoadDepartments()
        {
            using var connection = new SqlConnection(DbConfig.ConnectionString);
            var adapter = new SqlDataAdapter("SELECT * FROM Подразделения", connection);
            var table = new DataTable();
            adapter.Fill(table);
            dgvDepartments.DataSource = table;

            GridStyle.ShrinkIdColumn(dgvDepartments);
        }

        private void btnAddDepartment_Click(object sender, EventArgs e)
        {
            if (LookupEditing.SaveName(this, "Подразделения"))
                LoadDepartments();
        }

        private void btnDeleteDepartment_Click(object sender, EventArgs e)
        {
            if (dgvDepartments.CurrentRow == null)
                return;

            int id = (int)dgvDepartments.CurrentRow.Cells["ID"].Value;

            var confirm = MessageBox.Show(this, "Удалить выбранное подразделение?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes)
                return;

            try
            {
                using var connection = new SqlConnection(DbConfig.ConnectionString);
                connection.Open();
                var command = new SqlCommand("DELETE FROM Подразделения WHERE ID = @id", connection);
                command.Parameters.AddWithValue("@id", id);
                command.ExecuteNonQuery();

                LoadDepartments();
            }
            catch (SqlException)
            {
                MessageBox.Show(this, "Нельзя удалить — есть направления, привязанные к этому подразделению.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnBackDepartment_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
