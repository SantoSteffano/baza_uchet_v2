using Microsoft.Data.SqlClient;
using System.Data;

namespace baza_uchet
{
    internal sealed class formPreparatoryCourses : Form
    {
        private readonly DataGridView _courses = new();
        private readonly Button _addCourse = new() { Text = "Добавить", AutoSize = true };
        private readonly Button _deleteCourse = new() { Text = "Удалить", AutoSize = true };

        public formPreparatoryCourses()
        {
            Text = "Подготовительные курсы";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(680, 420);
            MinimumSize = new Size(430, 280);
            AutoScaleMode = AutoScaleMode.Font;
            Padding = new Padding(12);
            BackColor = GridStyle.PageBack;

            GridStyle.ApplyGrid(_courses);
            _courses.Dock = DockStyle.Fill;
            _courses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _courses.CurrentCellChanged += (_, _) => _deleteCourse.Enabled = _courses.CurrentRow != null;

            _addCourse.Click += AddCourse;
            _deleteCourse.Click += DeleteCourse;
            _deleteCourse.Enabled = false;
            GridStyle.ApplyAccentButton(_addCourse);

            var close = new Button { Text = "Закрыть", AutoSize = true, DialogResult = DialogResult.Cancel };
            CancelButton = close;

            var actions = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                AutoSize = true,
                Padding = new Padding(0, 8, 0, 0)
            };
            actions.Controls.AddRange(new Control[] { _addCourse, _deleteCourse, close });
            Controls.Add(_courses);
            Controls.Add(actions);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (!LoadCourses())
                Close();
        }

        private bool LoadCourses()
        {
            try
            {
                using var connection = new SqlConnection(DbConfig.ConnectionString);
                using var adapter = new SqlDataAdapter(
                    "SELECT ID, [Название] FROM dbo.[ПодготовительныеКурсы] ORDER BY [Название], ID",
                    connection);
                var table = new DataTable();
                adapter.Fill(table);
                _courses.DataSource = table;
                _courses.Columns["ID"].Visible = false;
                return true;
            }
            catch (SqlException exception) when (exception.Number == 208)
            {
                MessageBox.Show(this, "Выполните обновлённый BazaUchetDev.sql в базе BazaUchetDev.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException)
            {
                MessageBox.Show(this, "Не удалось загрузить справочник курсов.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return false;
        }

        private void AddCourse(object? sender, EventArgs e)
        {
            string name = Microsoft.VisualBasic.Interaction.InputBox(
                "Название курса:", "Добавление курса", "").Trim();
            if (name.Length == 0)
                return;

            if (name.Length > 200)
            {
                MessageBox.Show(this, "Название должно содержать не более 200 символов.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var connection = new SqlConnection(DbConfig.ConnectionString);
                using var command = new SqlCommand(
                    "INSERT INTO dbo.[ПодготовительныеКурсы] ([Название]) VALUES (@name)", connection);
                command.Parameters.Add("@name", SqlDbType.NVarChar, 200).Value = name;
                connection.Open();
                command.ExecuteNonQuery();
                LoadCourses();
            }
            catch (SqlException exception) when (exception.Number is 2601 or 2627)
            {
                MessageBox.Show(this, "Курс с таким названием уже есть в справочнике.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException)
            {
                MessageBox.Show(this, "Не удалось добавить курс.", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteCourse(object? sender, EventArgs e)
        {
            if (_courses.CurrentRow?.Cells["ID"].Value is not int courseId)
                return;

            string? name = _courses.CurrentRow.Cells["Название"].Value?.ToString();
            if (MessageBox.Show(this, $"Удалить курс «{name}»?", Text,
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;

            try
            {
                using var connection = new SqlConnection(DbConfig.ConnectionString);
                using var command = new SqlCommand(
                    "DELETE FROM dbo.[ПодготовительныеКурсы] WHERE ID = @id", connection);
                command.Parameters.Add("@id", SqlDbType.Int).Value = courseId;
                connection.Open();
                command.ExecuteNonQuery();
                LoadCourses();
            }
            catch (SqlException exception) when (exception.Number == 547)
            {
                MessageBox.Show(this, "Курс нельзя удалить: он указан в одной или нескольких заявках.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException)
            {
                MessageBox.Show(this, "Не удалось удалить курс.", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
