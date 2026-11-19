using Microsoft.Data.SqlClient;
using System.Data;

namespace baza_uchet
{
    internal static class LookupEditing
    {
        public static bool SaveName(Form owner, string table, int? id = null, string value = "",
            string? parentColumn = null, int? parentId = null)
        {
            using var editor = new formLookupEntry(id.HasValue ? "Изменить запись" : "Добавить запись", "Название", value);
            if (FormNavigation.ShowDialog(owner, editor) != DialogResult.OK)
                return false;
            try
            {
                using var connection = new SqlConnection(DbConfig.ConnectionString);
                connection.Open();
                string sql = id.HasValue
                    ? $"UPDATE dbo.[{table}] SET [Название] = @name WHERE ID = @id"
                    : parentColumn is null
                        ? $"INSERT INTO dbo.[{table}] ([Название]) VALUES (@name)"
                        : $"INSERT INTO dbo.[{table}] ([Название], [{parentColumn}]) VALUES (@name, @parent)";
                using var command = new SqlCommand(sql, connection);
                command.Parameters.Add("@name", SqlDbType.NVarChar, 200).Value = editor.EntryName;
                if (id.HasValue)
                    command.Parameters.Add("@id", SqlDbType.Int).Value = id.Value;
                if (parentColumn is not null && !id.HasValue)
                    command.Parameters.Add("@parent", SqlDbType.Int).Value = (object?)parentId ?? DBNull.Value;
                if (command.ExecuteNonQuery() == 0)
                {
                    MessageBox.Show(owner, "Запись больше недоступна. Обновите справочник.", owner.Text);
                    return false;
                }
                return true;
            }
            catch (SqlException error)
            {
                string message = error.Number is 2601 or 2627 ? "Такая запись уже существует." : "Не удалось сохранить запись.";
                MessageBox.Show(owner, message, owner.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }

        public static void EditName(Form owner, DataGridView grid, string table, Action reload)
        {
            if (grid.CurrentRow?.Cells["ID"].Value is not int id)
                return;
            string name = grid.CurrentRow.Cells["Название"].Value?.ToString() ?? "";
            if (SaveName(owner, table, id, name))
                reload();
        }

        public static void Arrange(Form form, Label heading, DataGridView grid,
            Button add, Button delete, Button close, Action edit, params Control[] filters)
        {
            var open = new Button { Text = "Изменить", AutoSize = true, Enabled = false };
            open.Click += (_, _) => edit();
            grid.CellDoubleClick += (_, e) =>
            {
                if (e.RowIndex >= 0)
                    edit();
            };
            grid.SelectionChanged += (_, _) => open.Enabled = delete.Enabled = grid.CurrentRow != null;
            grid.DataBindingComplete += (_, _) => open.Enabled = delete.Enabled = grid.CurrentRow != null;
            var filterPanel = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(0, 8, 0, 8) };
            foreach (Control filter in filters)
            {
                filter.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                filter.Margin = new Padding(0, 4, 12, 4);
                if (filter is Label label)
                {
                    label.AutoSize = true;
                    label.Padding = new Padding(0, 3, 0, 0);
                }
                if (filter is ComboBox)
                    filter.Width = 240;
                filterPanel.Controls.Add(filter);
            }
            var actions = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(0, 5, 0, 8) };
            foreach (Button button in new[] { add, open, delete, close })
            {
                button.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                button.AutoSize = true;
                button.MinimumSize = new Size(85, 30);
                button.Size = new Size(95, 30);
                button.Margin = new Padding(0, 0, 8, 0);
                actions.Controls.Add(button);
            }
            GridStyle.ApplyAccentButton(add);
            GridStyle.ApplyGrid(grid);
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.Dock = DockStyle.Fill;
            grid.DataBindingComplete += (_, _) =>
            {
                if (grid.Columns["ID"] is { } id)
                    id.Visible = false;
            };
            heading.Dock = DockStyle.Top;
            heading.Height = 42;
            form.Padding = new Padding(12);
            form.MinimumSize = new Size(640, 380);
            form.Controls.Add(grid);
            form.Controls.Add(actions);
            if (filters.Length > 0)
                form.Controls.Add(filterPanel);
            form.Controls.Add(heading);
        }
    }
}
