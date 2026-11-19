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
            LookupEditing.Arrange(this, lblHeader, dgvYears, btnAddYear, btnDeleteYear, btnBackYear,
                () => EditYear(true), lblHint);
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

        private void btnAddYear_Click(object sender, EventArgs e) => EditYear(false);

        private void EditYear(bool editing)
        {
            DataGridViewRow? row = editing ? dgvYears.CurrentRow : null;
            if (editing && row is null)
                return;
            int? id = row?.Cells["ID"].Value as int?;
            string initial = row?.Cells["Год"].Value?.ToString() ?? DateTime.Today.Year.ToString();
            bool active = row?.Cells["Активен"].Value as bool? ?? true;
            using var editor = new formLookupEntry(editing ? "Изменить год набора" : "Добавить год набора",
                "Год", initial, 4, active: active);
            if (FormNavigation.ShowDialog(this, editor) != DialogResult.OK)
                return;
            if (!int.TryParse(editor.EntryName, out int year) || year is < 1900 or > 9999)
            {
                MessageBox.Show(this, "Укажите год от 1900 до 9999.", Text);
                return;
            }
            try
            {
                using var connection = new SqlConnection(DbConfig.ConnectionString);
                connection.Open();
                using var transaction = connection.BeginTransaction();
                if (editing)
                {
                    using var used = new SqlCommand(@"
                        SELECT TOP (1) 1 FROM dbo.[Программы обучения] н
                        JOIN dbo.[ЗаявкиНаКурсы] з ON з.[НаправлениеId] = н.ID
                        JOIN dbo.[ГодыНабора] г WITH (UPDLOCK, HOLDLOCK) ON г.ID = н.[ГодНабораId]
                        WHERE г.ID = @id AND г.[Год] <> @year;", connection, transaction);
                    used.Parameters.Add("@id", SqlDbType.Int).Value = id!.Value;
                    used.Parameters.Add("@year", SqlDbType.Int).Value = year;
                    if (used.ExecuteScalar() is int)
                    {
                        transaction.Rollback();
                        MessageBox.Show(this, "У года набора уже есть заявления. Можно изменить признак активности.", Text);
                        return;
                    }
                }
                using var command = new SqlCommand(editing ? @"
                    UPDATE dbo.[ГодыНабора] SET [Год] = @year, [Активен] = @active WHERE ID = @id;" : @"
                    INSERT INTO dbo.[ГодыНабора] ([Год], [Активен]) VALUES (@year, @active);", connection, transaction);
                command.Parameters.Add("@year", SqlDbType.Int).Value = year;
                command.Parameters.Add("@active", SqlDbType.Bit).Value = editor.Active;
                if (id.HasValue)
                    command.Parameters.Add("@id", SqlDbType.Int).Value = id.Value;
                command.ExecuteNonQuery();
                transaction.Commit();
                LoadYears();
            }
            catch (SqlException)
            {
                MessageBox.Show(this, "Не удалось сохранить год набора.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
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
                MessageBox.Show(this, "Год набора используется в направлениях.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnBackYear_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
