using Microsoft.Data.SqlClient;
using System.Data;

namespace baza_uchet
{
    public partial class formStudentCard
    {
        private readonly DataGridView _courseApplications = new();
        private readonly DataGridView _examScores = new();
        private readonly Button _editCourseApplication = new() { Text = "Открыть", AutoSize = true, Enabled = false };
        private readonly Button _saveExamScores = new() { Text = "Сохранить баллы", AutoSize = true, Enabled = false };
        private readonly Label _examMessage = new() { Dock = DockStyle.Top, AutoSize = true };
        private bool _loadingCourseApplications;
        private int? _examCourseId;

        private void InitializeCourseApplications()
        {
            GridStyle.ApplyGrid(_courseApplications);
            _courseApplications.Dock = DockStyle.Fill;
            _courseApplications.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _courseApplications.Columns.Add(new DataGridViewTextBoxColumn
                { Name = "ID", HeaderText = "Номер", FillWeight = 18 });
            _courseApplications.Columns.Add(new DataGridViewTextBoxColumn
                { HeaderText = "Дата", DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy" }, FillWeight = 25 });
            _courseApplications.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Направление", FillWeight = 100 });
            _courseApplications.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Основание", FillWeight = 30 });
            _courseApplications.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Статус", FillWeight = 35 });
            _courseApplications.CurrentCellChanged += (_, _) =>
            {
                _editCourseApplication.Enabled = SelectedCourseApplicationId.HasValue;
                if (!_loadingCourseApplications)
                    LoadExamScores();
            };
            _courseApplications.CellDoubleClick += (_, e) =>
            {
                if (e.RowIndex >= 0 && _courseApplications.Rows[e.RowIndex].Cells["ID"].Value is int id)
                    OpenCourseApplication(id);
            };

            var add = new Button { Text = "Добавить заявление", AutoSize = true };
            GridStyle.ApplyAccentButton(add);
            add.Click += (_, _) => OpenCourseApplication();
            _editCourseApplication.Click += (_, _) =>
            {
                if (SelectedCourseApplicationId is int applicationId)
                    OpenCourseApplication(applicationId);
            };
            var actions = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true };
            actions.Controls.AddRange(new Control[] { add, _editCourseApplication });

            GridStyle.ApplyGrid(_examScores);
            _examScores.Dock = DockStyle.Fill;
            _examScores.ReadOnly = false;
            _examScores.Columns.Add(new DataGridViewTextBoxColumn { Name = "SubjectId", Visible = false, ReadOnly = true });
            _examScores.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Предмет", ReadOnly = true, FillWeight = 75 });
            _examScores.Columns.Add(new DataGridViewTextBoxColumn
                { Name = "Score", HeaderText = "Балл", FillWeight = 25, SortMode = DataGridViewColumnSortMode.NotSortable });
            _saveExamScores.Click += SaveExamScores;
            var examActions = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true };
            examActions.Controls.Add(_saveExamScores);
            var exam = new GroupBox { Text = "Вступительные испытания", Dock = DockStyle.Fill, Padding = new Padding(8) };
            exam.Controls.Add(_examScores);
            exam.Controls.Add(examActions);
            exam.Controls.Add(_examMessage);

            var panels = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                Size = new Size(760, 420),
                SplitterDistance = 226,
                Panel1MinSize = 105,
                Panel2MinSize = 110
            };
            panels.Panel1.Controls.Add(_courseApplications);
            panels.Panel1.Controls.Add(actions);
            panels.Panel2.Controls.Add(exam);
            tabPage4.Padding = new Padding(10);
            tabPage4.Controls.Add(panels);
            tabControl1.Selected += (_, e) =>
            {
                if (e.TabPage == tabPage4)
                    LoadCourseApplications();
            };
        }

        private int? SelectedCourseApplicationId =>
            _courseApplications.CurrentRow?.Cells["ID"].Value is int id ? id : null;

        private void OpenCourseApplication(int? applicationId = null)
        {
            if (_studentId is not int studentId)
            {
                ApplicationsNotice("Сначала сохраните карточку абитуриента.");
                return;
            }

            using var editor = new formCourseApplication(studentId, applicationId);
            if (editor.ShowDialog(this) == DialogResult.OK)
                LoadCourseApplications(applicationId);
        }

        private void LoadCourseApplications(int? preferredApplicationId = null)
        {
            _loadingCourseApplications = true;
            _courseApplications.Rows.Clear();
            try
            {
                if (_studentId is not int studentId)
                    return;

                using var connection = new SqlConnection(DbConfig.ConnectionString);
                using var command = new SqlCommand(@"
                    SELECT з.ID, з.[ДатаСоздания], к.[Название], з.[Внебюджет], з.[Статус]
                    FROM dbo.[ЗаявкиНаКурсы] з
                    JOIN dbo.[ПодготовительныеКурсы] к ON к.ID = з.[КурсId]
                    WHERE з.[СтудентId] = @student
                    ORDER BY з.ID DESC", connection);
                command.Parameters.Add("@student", SqlDbType.Int).Value = studentId;
                connection.Open();
                using var reader = command.ExecuteReader();
                int activeRow = 0;
                while (reader.Read())
                {
                    int id = reader.GetInt32(0);
                    int row = _courseApplications.Rows.Add(id, reader.GetDateTime(1), reader.GetString(2),
                        reader.GetBoolean(3) ? "Внебюджет" : "Бюджет", reader.GetString(4));
                    if (id == preferredApplicationId)
                        activeRow = row;
                }
                if (_courseApplications.Rows.Count > 0)
                    _courseApplications.CurrentCell = _courseApplications.Rows[activeRow].Cells[0];
            }
            catch (SqlException exception) when (exception.Number is 207 or 208)
            {
                ApplicationsNotice("Выполните обновлённый BazaUchetDev.sql в базе BazaUchetDev.");
            }
            catch (SqlException)
            {
                ApplicationsNotice("Не удалось загрузить заявления.");
            }
            finally
            {
                _loadingCourseApplications = false;
                LoadExamScores();
            }
        }

        private void LoadExamScores()
        {
            _examScores.Rows.Clear();
            _examCourseId = null;
            _saveExamScores.Enabled = false;
            _examMessage.Text = "Выберите заявление.";
            if (SelectedCourseApplicationId is not int applicationId || _studentId is not int studentId)
                return;

            try
            {
                using var connection = new SqlConnection(DbConfig.ConnectionString);
                using var command = new SqlCommand(@"
                    SELECT з.[КурсId], п.ID, п.[Название], б.[Балл]
                    FROM dbo.[ЗаявкиНаКурсы] з
                    JOIN dbo.[ПредметыКурсов] пк ON пк.[КурсId] = з.[КурсId]
                    JOIN dbo.[Предметы] п ON п.ID = пк.[ПредметId]
                    LEFT JOIN dbo.[БаллыИспытаний] б ON б.[ЗаявкаId] = з.ID AND б.[ПредметId] = п.ID
                    WHERE з.ID = @id AND з.[СтудентId] = @student
                    ORDER BY п.[Название], п.ID", connection);
                command.Parameters.Add("@id", SqlDbType.Int).Value = applicationId;
                command.Parameters.Add("@student", SqlDbType.Int).Value = studentId;
                connection.Open();
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    _examCourseId = reader.GetInt32(0);
                    _examScores.Rows.Add(reader.GetInt32(1), reader.GetString(2),
                        reader.IsDBNull(3) ? null : reader.GetByte(3).ToString());
                }
                _saveExamScores.Enabled = _examCourseId.HasValue;
                _examMessage.Text = _examCourseId.HasValue
                    ? "Введите балл от 0 до 100 или оставьте ячейку пустой."
                    : "Добавьте предметы в справочнике подготовительных курсов.";
            }
            catch (SqlException)
            {
                _examMessage.Text = "Не удалось загрузить испытания. Проверьте обновление базы.";
            }
        }

        private void SaveExamScores(object? sender, EventArgs e)
        {
            if (_studentId is not int studentId || SelectedCourseApplicationId is not int applicationId ||
                _examCourseId is not int courseId || !_examScores.EndEdit())
                return;

            var scores = new List<(int Subject, byte Score)>();
            foreach (DataGridViewRow row in _examScores.Rows)
            {
                string? text = row.Cells["Score"].Value?.ToString();
                if (string.IsNullOrWhiteSpace(text))
                    continue;
                if (!byte.TryParse(text, out byte score) || score > 100)
                {
                    ApplicationsNotice("Балл должен быть целым числом от 0 до 100.");
                    _examScores.CurrentCell = row.Cells["Score"];
                    return;
                }
                scores.Add(((int)row.Cells["SubjectId"].Value, score));
            }

            try
            {
                using var connection = new SqlConnection(DbConfig.ConnectionString);
                connection.Open();
                using var transaction = connection.BeginTransaction();
                using var clear = new SqlCommand(@"
                    IF NOT EXISTS (
                        SELECT 1 FROM dbo.[ЗаявкиНаКурсы] WITH (UPDLOCK, HOLDLOCK)
                        WHERE ID = @id AND [СтудентId] = @student AND [КурсId] = @course
                    )
                        THROW 50010, N'Заявление изменилось.', 1;
                    DELETE FROM dbo.[БаллыИспытаний] WHERE [ЗаявкаId] = @id;",
                    connection, transaction);
                clear.Parameters.Add("@id", SqlDbType.Int).Value = applicationId;
                clear.Parameters.Add("@student", SqlDbType.Int).Value = studentId;
                clear.Parameters.Add("@course", SqlDbType.Int).Value = courseId;
                clear.ExecuteNonQuery();

                using var insert = new SqlCommand(@"
                    INSERT INTO dbo.[БаллыИспытаний] ([ЗаявкаId], [КурсId], [ПредметId], [Балл])
                    VALUES (@id, @course, @subject, @score);", connection, transaction);
                insert.Parameters.Add("@id", SqlDbType.Int).Value = applicationId;
                insert.Parameters.Add("@course", SqlDbType.Int).Value = courseId;
                var subjectParam = insert.Parameters.Add("@subject", SqlDbType.Int);
                var scoreParam = insert.Parameters.Add("@score", SqlDbType.TinyInt);
                foreach (var (subject, score) in scores)
                {
                    subjectParam.Value = subject;
                    scoreParam.Value = score;
                    insert.ExecuteNonQuery();
                }
                transaction.Commit();
                LoadExamScores();
                _examMessage.Text = "Баллы сохранены.";
            }
            catch (SqlException exception) when (exception.Number is 547 or 50010)
            {
                ApplicationsNotice("Заявление или состав курса изменились. Откройте заявление заново.");
            }
            catch (SqlException)
            {
                ApplicationsNotice("Не удалось сохранить баллы.");
            }
        }

        private void ApplicationsNotice(string message) =>
            MessageBox.Show(this, message, "Заявления", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
