using Microsoft.Data.SqlClient;
using System.Data;

namespace baza_uchet
{
    internal sealed class formPreparatoryCourseEditor : Form
    {
        private readonly int? _courseId;
        private readonly TextBox _name = new() { MaxLength = 200, Dock = DockStyle.Top };
        private readonly ComboBox _subject = new() { Width = 275, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly ListBox _subjects = new() { Dock = DockStyle.Fill };
        private readonly HashSet<int> _originalSubjects = new();

        public formPreparatoryCourseEditor(int? courseId)
        {
            _courseId = courseId;
            Text = courseId.HasValue ? "Подготовительный курс" : "Новый подготовительный курс";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(605, 375);
            MinimumSize = new Size(620, 330);
            Padding = new Padding(12);
            BackColor = GridStyle.PageBack;

            var select = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true };
            var add = new Button { Text = "Добавить предмет", AutoSize = true };
            var remove = new Button { Text = "Убрать", AutoSize = true };
            select.Controls.AddRange(new Control[] { _subject, add, remove });
            add.Click += (_, _) =>
            {
                if (_subject.SelectedItem is CourseLookupItem item && !_subjects.Items.Contains(item))
                    _subjects.Items.Add(item);
            };
            remove.Click += (_, _) =>
            {
                if (_subjects.SelectedIndex >= 0)
                    _subjects.Items.RemoveAt(_subjects.SelectedIndex);
            };

            var save = new Button { Text = "Сохранить", AutoSize = true };
            GridStyle.ApplyAccentButton(save);
            save.Click += SaveCourse;
            AcceptButton = save;
            var cancel = new Button { Text = "Отмена", AutoSize = true, DialogResult = DialogResult.Cancel };
            CancelButton = cancel;
            var actions = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true };
            actions.Controls.AddRange(new Control[] { save, cancel });
            Controls.Add(_subjects);
            Controls.Add(actions);
            Controls.Add(select);
            Controls.Add(_name);
            Controls.Add(new Label { Text = "Название курса", Dock = DockStyle.Top, Height = 20 });
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            try
            {
                using var connection = new SqlConnection(DbConfig.ConnectionString);
                connection.Open();

                if (_courseId is int courseId)
                {
                    using var name = new SqlCommand(
                        "SELECT [Название] FROM dbo.[ПодготовительныеКурсы] WHERE ID = @id", connection);
                    name.Parameters.Add("@id", SqlDbType.Int).Value = courseId;
                    if (name.ExecuteScalar() is not string courseName)
                    {
                        Notice("Курс больше недоступен.");
                        Close();
                        return;
                    }
                    _name.Text = courseName;
                }

                using var query = new SqlCommand(@"
                    SELECT п.ID, п.[Название], CAST(CASE WHEN пк.[ПредметId] IS NULL THEN 0 ELSE 1 END AS bit)
                    FROM dbo.[Предметы] п
                    LEFT JOIN dbo.[ПредметыКурсов] пк ON пк.[ПредметId] = п.ID AND пк.[КурсId] = @id
                    ORDER BY п.[Название], п.ID", connection);
                query.Parameters.Add("@id", SqlDbType.Int).Value = (object?)_courseId ?? DBNull.Value;
                using var reader = query.ExecuteReader();
                while (reader.Read())
                {
                    var subject = new CourseLookupItem(reader.GetInt32(0), reader.GetString(1));
                    _subject.Items.Add(subject);
                    if (reader.GetBoolean(2))
                    {
                        _subjects.Items.Add(subject);
                        _originalSubjects.Add(subject.Id);
                    }
                }

                if (_subject.Items.Count > 0)
                    _subject.SelectedIndex = 0;
                else
                    Notice("Сначала добавьте предметы в справочник «Предметы».");
            }
            catch (SqlException)
            {
                Notice("Не удалось загрузить курс и предметы. Проверьте обновление базы.");
                Close();
            }
        }

        private void SaveCourse(object? sender, EventArgs e)
        {
            string name = _name.Text.Trim();
            var subjects = _subjects.Items.Cast<CourseLookupItem>().Select(subject => subject.Id).ToHashSet();
            if (name.Length == 0 || subjects.Count == 0)
            {
                Notice("Укажите название курса и добавьте хотя бы один предмет.");
                return;
            }

            try
            {
                using var connection = new SqlConnection(DbConfig.ConnectionString);
                connection.Open();
                using var transaction = connection.BeginTransaction();
                using var course = new SqlCommand(_courseId.HasValue ? @"
                    UPDATE dbo.[ПодготовительныеКурсы] SET [Название] = @name
                    OUTPUT INSERTED.ID WHERE ID = @id;" : @"
                    INSERT INTO dbo.[ПодготовительныеКурсы] ([Название]) OUTPUT INSERTED.ID VALUES (@name);",
                    connection, transaction);
                course.Parameters.Add("@name", SqlDbType.NVarChar, 200).Value = name;
                if (_courseId is int existingId)
                    course.Parameters.Add("@id", SqlDbType.Int).Value = existingId;
                if (course.ExecuteScalar() is not int courseId)
                {
                    Notice("Курс больше недоступен.");
                    return;
                }

                using var remove = new SqlCommand(
                    "DELETE FROM dbo.[ПредметыКурсов] WHERE [КурсId] = @course AND [ПредметId] = @subject",
                    connection, transaction);
                using var add = new SqlCommand(
                    "INSERT INTO dbo.[ПредметыКурсов] ([КурсId], [ПредметId]) VALUES (@course, @subject)",
                    connection, transaction);
                remove.Parameters.Add("@course", SqlDbType.Int).Value = courseId;
                add.Parameters.Add("@course", SqlDbType.Int).Value = courseId;
                var removed = remove.Parameters.Add("@subject", SqlDbType.Int);
                var added = add.Parameters.Add("@subject", SqlDbType.Int);
                foreach (int id in _originalSubjects.Except(subjects))
                {
                    removed.Value = id;
                    remove.ExecuteNonQuery();
                }
                foreach (int id in subjects.Except(_originalSubjects))
                {
                    added.Value = id;
                    add.ExecuteNonQuery();
                }

                transaction.Commit();
                DialogResult = DialogResult.OK;
            }
            catch (SqlException exception) when (exception.Number == 547)
            {
                Notice("Предмет больше недоступен или по нему уже есть баллы. Проверьте состав курса.");
            }
            catch (SqlException exception) when (exception.Number is 2601 or 2627)
            {
                Notice("Курс с таким названием уже есть или его состав изменился. Откройте справочник заново.");
            }
            catch (SqlException)
            {
                Notice("Не удалось сохранить курс.");
            }
        }

        private void Notice(string message) =>
            MessageBox.Show(this, message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
