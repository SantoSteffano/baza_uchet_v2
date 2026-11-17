using Microsoft.Data.SqlClient;
using System.Data;

namespace baza_uchet
{
    internal sealed class formCourseApplication : Form
    {
        private readonly int _studentId;
        private readonly int? _applicationId;
        private readonly CheckedListBox _courses = new() { Dock = DockStyle.Fill, CheckOnClick = true };
        private readonly ComboBox _status = new() { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };

        public formCourseApplication(int studentId, int? applicationId)
        {
            _studentId = studentId;
            _applicationId = applicationId;

            Text = applicationId is int id ? $"Заявка на курсы № {id}" : "Новая заявка на курсы";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(460, 360);
            MinimumSize = new Size(340, 290);
            AutoScaleMode = AutoScaleMode.Font;
            Padding = new Padding(12);
            BackColor = GridStyle.PageBack;

            _status.Items.AddRange(new object[] { "Новая", "В обработке", "Подтверждена" });
            _status.SelectedIndex = 0;

            var save = new Button { Text = "Сохранить", AutoSize = true };
            GridStyle.ApplyAccentButton(save);
            save.Click += SaveApplication;
            AcceptButton = save;

            var cancel = new Button { Text = "Отмена", AutoSize = true, DialogResult = DialogResult.Cancel };
            CancelButton = cancel;
            var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
            actions.Controls.AddRange(new Control[] { save, cancel });

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5 };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.Controls.Add(new Label { Text = "Подготовительные курсы", AutoSize = true }, 0, 0);
            layout.Controls.Add(_courses, 0, 1);
            layout.Controls.Add(new Label { Text = "Статус", AutoSize = true }, 0, 2);
            layout.Controls.Add(_status, 0, 3);
            layout.Controls.Add(actions, 0, 4);
            Controls.Add(layout);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            try
            {
                if (LoadApplication())
                    return;
            }
            catch (SqlException exception) when (exception.Number == 208)
            {
                ShowNotice("Выполните обновлённый BazaUchetDev.sql в базе BazaUchetDev.");
            }
            catch (SqlException)
            {
                ShowNotice("Не удалось загрузить заявку и список курсов.");
            }

            Close();
        }

        private bool LoadApplication()
        {
            using var connection = new SqlConnection(DbConfig.ConnectionString);
            connection.Open();

            if (_applicationId is int applicationId)
            {
                using var status = new SqlCommand(@"
                    SELECT [Статус] FROM dbo.[ЗаявкиНаКурсы]
                    WHERE ID = @applicationId AND [СтудентId] = @studentId", connection);
                status.Parameters.Add("@applicationId", SqlDbType.Int).Value = applicationId;
                status.Parameters.Add("@studentId", SqlDbType.Int).Value = _studentId;
                if (status.ExecuteScalar() is not string currentStatus)
                {
                    ShowNotice("Заявка больше недоступна.");
                    return false;
                }
                _status.SelectedItem = currentStatus;
            }

            using var courses = new SqlCommand(@"
                SELECT к.ID, к.[Название], CAST(CASE WHEN с.[КурсId] IS NULL THEN 0 ELSE 1 END AS bit)
                FROM dbo.[ПодготовительныеКурсы] к
                LEFT JOIN dbo.[КурсыЗаявки] с ON с.[КурсId] = к.ID AND с.[ЗаявкаId] = @applicationId
                ORDER BY к.[Название], к.ID", connection);
            courses.Parameters.Add("@applicationId", SqlDbType.Int).Value = (object?)_applicationId ?? DBNull.Value;
            using var reader = courses.ExecuteReader();
            while (reader.Read())
                _courses.Items.Add(new Course(reader.GetInt32(0), reader.GetString(1)), reader.GetBoolean(2));

            if (_courses.Items.Count > 0)
                return true;

            ShowNotice("Добавьте хотя бы один курс в справочник «Подготовительные курсы».");
            return false;
        }

        private void SaveApplication(object? sender, EventArgs e)
        {
            int[] courseIds = _courses.CheckedItems.Cast<Course>().Select(course => course.Id).ToArray();
            if (courseIds.Length == 0)
            {
                ShowNotice("Выберите хотя бы один курс.");
                return;
            }

            if (_status.SelectedItem is not string status)
            {
                ShowNotice("Выберите статус заявки.");
                return;
            }

            try
            {
                using var connection = new SqlConnection(DbConfig.ConnectionString);
                connection.Open();
                using var transaction = connection.BeginTransaction();

                using var application = new SqlCommand(_applicationId.HasValue ? @"
                    UPDATE dbo.[ЗаявкиНаКурсы] SET [Статус] = @status
                    WHERE ID = @applicationId AND [СтудентId] = @studentId;
                    IF @@ROWCOUNT = 0
                        THROW 50004, N'Заявка больше недоступна.', 1;
                    DELETE FROM dbo.[КурсыЗаявки] WHERE [ЗаявкаId] = @applicationId;
                    SELECT @applicationId;" : @"
                    INSERT INTO dbo.[ЗаявкиНаКурсы] ([СтудентId], [Статус])
                    OUTPUT INSERTED.ID
                    VALUES (@studentId, @status);", connection, transaction);
                if (_applicationId is int existingId)
                    application.Parameters.Add("@applicationId", SqlDbType.Int).Value = existingId;
                application.Parameters.Add("@studentId", SqlDbType.Int).Value = _studentId;
                application.Parameters.Add("@status", SqlDbType.NVarChar, 20).Value = status;
                int applicationId = (int)application.ExecuteScalar()!;

                using var link = new SqlCommand(@"
                    INSERT INTO dbo.[КурсыЗаявки] ([ЗаявкаId], [КурсId])
                    VALUES (@applicationId, @courseId);", connection, transaction);
                link.Parameters.Add("@applicationId", SqlDbType.Int).Value = applicationId;
                var courseParam = link.Parameters.Add("@courseId", SqlDbType.Int);
                foreach (int courseId in courseIds)
                {
                    courseParam.Value = courseId;
                    link.ExecuteNonQuery();
                }

                transaction.Commit();
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SqlException exception) when (exception.Number == 50004)
            {
                ShowNotice("Заявка больше недоступна.");
            }
            catch (SqlException exception) when (exception.Number == 547)
            {
                ShowNotice("Карточка или выбранные курсы изменились. Закройте заявку и откройте её заново.");
            }
            catch (SqlException)
            {
                ShowNotice("Не удалось сохранить заявку.");
            }
        }

        private void ShowNotice(string message) =>
            MessageBox.Show(this, message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);

        private sealed record Course(int Id, string Name)
        {
            public override string ToString() => Name;
        }
    }
}
