using Microsoft.Data.SqlClient;
using System.Data;

namespace baza_uchet
{
    internal enum CourseLookup { Subjects, Estimates }

    internal sealed record CourseLookupItem(int Id, string Name)
    {
        public override string ToString() => Name;
    }

    internal sealed class formCourseLookup : Form
    {
        private readonly bool _estimates;
        private readonly string _table;
        private readonly DataGridView _rows = new();
        private readonly Button _delete = new() { Text = "Удалить", AutoSize = true, Enabled = false };
        private readonly Button _edit = new() { Text = "Изменить", AutoSize = true, Enabled = false };

        public formCourseLookup(CourseLookup lookup)
        {
            _estimates = lookup == CourseLookup.Estimates;
            _table = _estimates ? "dbo.[Сметы]" : "dbo.[Предметы]";
            Text = _estimates ? "Сметы" : "Предметы";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(620, 400);
            Padding = new Padding(12);
            BackColor = GridStyle.PageBack;

            GridStyle.ApplyGrid(_rows);
            _rows.Dock = DockStyle.Fill;
            _rows.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _rows.CurrentCellChanged += (_, _) => _edit.Enabled = _delete.Enabled = _rows.CurrentRow != null;
            _rows.DataBindingComplete += (_, _) => _edit.Enabled = _delete.Enabled = _rows.CurrentRow != null;
            _rows.CellDoubleClick += (_, e) =>
            {
                if (e.RowIndex >= 0)
                    EditRow();
            };

            var add = new Button { Text = "Добавить", AutoSize = true };
            GridStyle.ApplyAccentButton(add);
            add.Click += AddRow;
            _edit.Click += (_, _) => EditRow();
            _delete.Click += DeleteRow;
            var close = new Button { Text = "Закрыть", AutoSize = true, DialogResult = DialogResult.Cancel };
            CancelButton = close;

            var actions = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(0, 5, 0, 8) };
            actions.Controls.AddRange(new Control[] { add, _edit, _delete, close });
            Controls.Add(_rows);
            Controls.Add(actions);
            MinimumSize = new Size(540, 350);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (!TryDatabase(Reload))
                Close();
        }

        private void Reload(SqlConnection connection)
        {
            string columns = _estimates ? "ID, [Код], [Название]" : "ID, [Название]";
            string order = _estimates ? "[Код], [Название]" : "[Название]";
            using var adapter = new SqlDataAdapter($"SELECT {columns} FROM {_table} ORDER BY {order}", connection);
            var rows = new DataTable();
            adapter.Fill(rows);
            _rows.DataSource = rows;
            _rows.Columns["ID"].Visible = false;
        }

        private void AddRow(object? sender, EventArgs e)
            => SaveRow(null);

        private void EditRow()
        {
            if (_rows.CurrentRow?.Cells["ID"].Value is int id)
                SaveRow(id);
        }

        private void SaveRow(int? id)
        {
            DataGridViewRow? row = id.HasValue ? _rows.CurrentRow : null;
            using var editor = new formLookupEntry(id.HasValue ? "Изменить запись" : "Добавить запись",
                "Название", row?.Cells["Название"].Value?.ToString() ?? "", codeLabel: _estimates ? "Код сметы" : null,
                code: _estimates ? row?.Cells["Код"].Value?.ToString() ?? "" : "");
            if (FormNavigation.ShowDialog(this, editor) != DialogResult.OK)
                return;

            TryDatabase(connection =>
            {
                string fields = _estimates ? "([Код], [Название]) VALUES (@code, @name)" : "([Название]) VALUES (@name)";
                string update = _estimates ? "[Название] = @name, [Код] = @code" : "[Название] = @name";
                using var insert = new SqlCommand(id.HasValue
                    ? $"UPDATE {_table} SET {update} WHERE ID = @id"
                    : $"INSERT INTO {_table} {fields}", connection);
                insert.Parameters.Add("@name", SqlDbType.NVarChar, 200).Value = editor.EntryName;
                if (id.HasValue)
                    insert.Parameters.Add("@id", SqlDbType.Int).Value = id.Value;
                if (_estimates)
                    insert.Parameters.Add("@code", SqlDbType.NVarChar, 20).Value = editor.EntryCode;
                insert.ExecuteNonQuery();
                Reload(connection);
            });
        }

        private void DeleteRow(object? sender, EventArgs e)
        {
            if (_rows.CurrentRow?.Cells["ID"].Value is not int id)
                return;

            string? name = _rows.CurrentRow.Cells["Название"].Value?.ToString();
            if (MessageBox.Show(this, $"Удалить «{name}»?", Text, MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;

            TryDatabase(connection =>
            {
                using var delete = new SqlCommand($"DELETE FROM {_table} WHERE ID = @id", connection);
                delete.Parameters.Add("@id", SqlDbType.Int).Value = id;
                delete.ExecuteNonQuery();
                Reload(connection);
            });
        }

        private bool TryDatabase(Action<SqlConnection> action)
        {
            try
            {
                using var connection = new SqlConnection(DbConfig.ConnectionString);
                connection.Open();
                action(connection);
                return true;
            }
            catch (SqlException exception) when (exception.Number == 208)
            {
                Notice("Выполните обновлённый BazaUchetDev.sql в базе BazaUchetDev.");
            }
            catch (SqlException exception) when (exception.Number == 547)
            {
                Notice(_estimates ? "Смета используется в договоре." : "Предмет используется в направлении.");
            }
            catch (SqlException exception) when (exception.Number is 2601 or 2627)
            {
                Notice(_estimates ? "Такой код сметы уже есть." : "Предмет с таким названием уже есть.");
            }
            catch (SqlException)
            {
                Notice("Не удалось выполнить операцию со справочником.");
            }

            return false;
        }

        private void Notice(string message) =>
            MessageBox.Show(this, message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
