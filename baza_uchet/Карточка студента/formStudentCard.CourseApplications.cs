using Microsoft.Data.SqlClient;
using System.Data;

namespace baza_uchet
{
    public partial class formStudentCard
    {
        private readonly DataGridView _courseApplications = new();
        private readonly DataGridView _examScores = new();
        private readonly GroupBox _examPanel = new()
        {
            Text = "Вступительные испытания", Dock = DockStyle.Fill, Padding = new Padding(10)
        };
        private readonly Button _editCourseApplication = new() { Text = "Открыть", Enabled = false };
        private readonly Button _printCourseContract = new() { Text = "Договор / печать", Enabled = false };
        private readonly Button _deleteCourseApplication = new() { Text = "Удалить заявление", Enabled = false };
        private readonly Button _saveExamScores = new() { Text = "Сохранить баллы", AutoSize = true, Enabled = false };
        private readonly Label _examMessage = new() { Dock = DockStyle.Top, AutoSize = true };
        private bool _loadingCourseApplications;
        private int? _examDirectionId;

        private void InitializeCourseApplications()
        {
            _courseApplications.Columns.Add(new DataGridViewTextBoxColumn
                { Name = "ID", Visible = false });
            _courseApplications.Columns.Add(new DataGridViewTextBoxColumn
                { Name = "Number", HeaderText = "№ заявления", MinimumWidth = 160, FillWeight = 55 });
            _courseApplications.Columns.Add(new DataGridViewTextBoxColumn
                { HeaderText = "Дата", DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy" }, MinimumWidth = 88, FillWeight = 28 });
            _courseApplications.Columns.Add(new DataGridViewTextBoxColumn { Name = "Direction", HeaderText = "Направление", FillWeight = 100 });
            _courseApplications.Columns.Add(new DataGridViewTextBoxColumn
                { Name = "Basis", HeaderText = "Основание", MinimumWidth = 92, FillWeight = 30 });
            _courseApplications.Columns.Add(new DataGridViewTextBoxColumn
                { Name = "Status", HeaderText = "Статус", MinimumWidth = 115, FillWeight = 38 });
            _courseApplications.Columns.Add(new DataGridViewCheckBoxColumn
                { Name = "Contract", HeaderText = "Заключён договор", MinimumWidth = 108, FillWeight = 32, ReadOnly = true });
            _courseApplications.CellFormatting += FormatRecordCell;
            _courseApplications.CurrentCellChanged += (_, _) =>
            {
                UpdateCourseApplicationActions();
                if (!_loadingCourseApplications)
                    LoadExamScores();
            };
            _courseApplications.CellDoubleClick += (_, e) =>
            {
                if (e.RowIndex >= 0 && _courseApplications.Rows[e.RowIndex].Cells["ID"].Value is int id)
                    OpenCourseApplication(id);
            };

            var add = new Button { Text = "Добавить заявление" };
            add.Click += (_, _) => OpenCourseApplication();
            _editCourseApplication.Click += (_, _) =>
            {
                if (SelectedCourseApplicationId is int applicationId)
                    OpenCourseApplication(applicationId);
            };
            _printCourseContract.Click += (_, _) =>
            {
                if (_studentId is int studentId && SelectedCourseApplicationId is int applicationId)
                    formReportPreview.OpenContract(this, studentId, applicationId);
            };
            _deleteCourseApplication.Click += DeleteCourseApplication;
            GridStyle.ApplyCardGrid(_examScores);
            _examScores.Dock = DockStyle.Fill;
            _examScores.ReadOnly = false;
            _examScores.EditMode = DataGridViewEditMode.EditOnEnter;
            _examScores.Columns.Add(new DataGridViewTextBoxColumn { Name = "SubjectId", Visible = false, ReadOnly = true });
            _examScores.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Предмет", ReadOnly = true, FillWeight = 75 });
            _examScores.Columns.Add(new DataGridViewTextBoxColumn
                { Name = "Score", HeaderText = "Баллы · 0–100", MinimumWidth = 140, FillWeight = 25,
                    SortMode = DataGridViewColumnSortMode.NotSortable, ReadOnly = false });
            var scoreColumn = _examScores.Columns["Score"];
            scoreColumn.HeaderCell.Style.BackColor = Color.FromArgb(252, 228, 167);
            scoreColumn.DefaultCellStyle.BackColor = Color.FromArgb(255, 245, 212);
            scoreColumn.DefaultCellStyle.SelectionBackColor = Color.FromArgb(253, 225, 150);
            scoreColumn.DefaultCellStyle.SelectionForeColor = GridStyle.HeaderText;
            scoreColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            GridStyle.ApplyAccentButton(_saveExamScores, GridStyle.ApplicationAccent);
            _saveExamScores.Click += SaveExamScores;
            var examActions = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true, Padding = new Padding(0, 4, 0, 0) };
            examActions.Controls.Add(_saveExamScores);
            _examPanel.BackColor = GridStyle.ExamBack;
            _examPanel.ForeColor = GridStyle.HeaderText;
            _examMessage.Padding = new Padding(0, 0, 0, 5);
            _examPanel.Controls.Add(_examScores);
            _examPanel.Controls.Add(examActions);
            _examPanel.Controls.Add(_examMessage);

            var panels = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                Size = new Size(760, 420),
                SplitterDistance = 226,
                Panel1MinSize = 105,
                Panel2MinSize = 110
            };
            AddRecordTable(panels.Panel1, _courseApplications, add, _editCourseApplication, _printCourseContract, _deleteCourseApplication);
            panels.Panel2.Controls.Add(_examPanel);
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

        private void UpdateCourseApplicationActions()
        {
            bool selected = !_loadingCourseApplications && SelectedCourseApplicationId.HasValue;
            _editCourseApplication.Enabled = _deleteCourseApplication.Enabled = selected;
            _printCourseContract.Enabled = selected &&
                _courseApplications.CurrentRow?.Cells["Basis"].Value as string == "Внебюджет";
        }

        private void DeleteCourseApplication(object? sender, EventArgs e)
        {
            if (_studentId is not int studentId || SelectedCourseApplicationId is not int applicationId)
                return;

            string? number = _courseApplications.CurrentRow?.Cells["Number"].Value?.ToString();
            string? direction = _courseApplications.CurrentRow?.Cells["Direction"].Value?.ToString();
            var answer = MessageBox.Show(this,
                $"Удалить заявление «{number}»?\nНаправление: {direction}\n\n" +
                "Заявление, его договор и баллы вступительных испытаний будут удалены из базы данных.",
                "Удаление заявления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (answer != DialogResult.Yes) return;

            try
            {
                bool deleted = DeleteStoredCourseApplication(studentId, applicationId);
                LoadCourseApplications();
                if (!deleted)
                    ApplicationsNotice("Заявление уже удалено или недоступно. Список обновлён.");
            }
            catch (SqlException error) when (error.Number == 547)
            {
                ApplicationsNotice("Удаление отменено: на заявление ссылаются другие данные.");
            }
            catch (SqlException)
            {
                ApplicationsNotice("Не удалось удалить заявление. Проверьте подключение к базе и повторите попытку.");
            }
        }

        internal static bool DeleteStoredCourseApplication(int studentId, int applicationId)
        {
            using var connection = new SqlConnection(DbConfig.ConnectionString);
            connection.Open();
            using var transaction = connection.BeginTransaction();
            using var command = new SqlCommand(@"
                SET XACT_ABORT ON;
                SET NOCOUNT ON;
                IF NOT EXISTS (
                    SELECT 1 FROM dbo.[ЗаявкиНаКурсы] WITH (UPDLOCK, HOLDLOCK)
                    WHERE ID = @application AND [СтудентId] = @student
                )
                BEGIN
                    SELECT CAST(0 AS bit);
                    RETURN;
                END;

                DELETE FROM dbo.[ДоговорыНаКурсы] WHERE [ЗаявкаId] = @application AND [СтудентId] = @student;
                DELETE FROM dbo.[БаллыИспытаний] WHERE [ЗаявкаId] = @application;
                DELETE FROM dbo.[ЗаявкиНаКурсы] WHERE ID = @application AND [СтудентId] = @student;
                SELECT CAST(1 AS bit);", connection, transaction);
            command.Parameters.Add("@application", SqlDbType.Int).Value = applicationId;
            command.Parameters.Add("@student", SqlDbType.Int).Value = studentId;
            bool deleted = command.ExecuteScalar() is true;
            transaction.Commit();
            return deleted;
        }

        private static void FormatRecordCell(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (sender is not DataGridView grid || e.ColumnIndex < 0)
                return;

            string column = grid.Columns[e.ColumnIndex].Name;
            (Color Background, Color Text)? colors = column switch
            {
                "Status" => GridStyle.StatusColors(e.Value as string),
                "Basis" when e.Value as string == "Внебюджет" =>
                    (GridStyle.ContractBack, GridStyle.HeaderText),
                _ => null
            };
            if (colors is { } palette && e.CellStyle is { } style)
            {
                style.BackColor = style.SelectionBackColor = palette.Background;
                style.ForeColor = style.SelectionForeColor = palette.Text;
            }
        }

        private void OpenCourseApplication(int? applicationId = null)
        {
            if (_studentId is not int studentId)
            {
                ApplicationsNotice("Сначала сохраните карточку абитуриента.");
                return;
            }

            using var editor = new formCourseApplication(studentId, applicationId);
            if (FormNavigation.ShowDialog(this, editor) == DialogResult.OK)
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
                    SELECT з.ID, COALESCE(з.[НомерРегистрации], з.[Номер]), з.[ДатаСоздания],
                        к.[Название], з.[Внебюджет], з.[Статус],
                        ISNULL(д.[Заключён], CAST(0 AS bit))
                    FROM dbo.[ЗаявкиНаКурсы] з
                    JOIN dbo.[Программы обучения] к ON к.ID = з.[НаправлениеId]
                    LEFT JOIN dbo.[ДоговорыНаКурсы] д ON д.[ЗаявкаId] = з.ID
                    WHERE з.[СтудентId] = @student
                    ORDER BY з.[ДатаСоздания] DESC, з.ID DESC", connection);
                command.Parameters.Add("@student", SqlDbType.Int).Value = studentId;
                connection.Open();
                using var reader = command.ExecuteReader();
                int activeRow = 0;
                while (reader.Read())
                {
                    int id = reader.GetInt32(0);
                    int row = _courseApplications.Rows.Add(id, reader.GetString(1), reader.GetDateTime(2), reader.GetString(3),
                        reader.GetBoolean(4) ? "Внебюджет" : "Бюджет", reader.GetString(5), reader.GetBoolean(6));
                    if (id == preferredApplicationId)
                        activeRow = row;
                }
                if (_courseApplications.Rows.Count > 0)
                    _courseApplications.CurrentCell = _courseApplications.Rows[activeRow].Cells["Number"];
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
                UpdateCourseApplicationActions();
                LoadExamScores();
            }
        }

        private void LoadExamScores()
        {
            _examScores.Rows.Clear();
            _examDirectionId = null;
            _saveExamScores.Enabled = false;
            _examPanel.Text = "Вступительные испытания";
            _examMessage.Text = "Выберите заявление в верхней таблице, чтобы внести баллы.";
            if (SelectedCourseApplicationId is not int applicationId || _studentId is not int studentId)
                return;

            _examPanel.Text = $"Вступительные испытания   ·   {_courseApplications.CurrentRow?.Cells["Number"].Value}";

            try
            {
                using var connection = new SqlConnection(DbConfig.ConnectionString);
                using var command = new SqlCommand(@"
                    SELECT з.[НаправлениеId], п.ID, п.[Название], б.[Балл]
                    FROM dbo.[ЗаявкиНаКурсы] з
                    JOIN dbo.[ПредметыНаправлений] пк ON пк.[НаправлениеId] = з.[НаправлениеId]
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
                    _examDirectionId = reader.GetInt32(0);
                    _examScores.Rows.Add(reader.GetInt32(1), reader.GetString(2),
                        reader.IsDBNull(3) ? null : reader.GetByte(3).ToString());
                }
                _saveExamScores.Enabled = _examDirectionId.HasValue;
                _examMessage.Text = _examDirectionId.HasValue
                    ? "Нажмите на жёлтую ячейку, введите балл от 0 до 100 и нажмите «Сохранить баллы»."
                    : "Добавьте предметы в справочнике «Направления».";
            }
            catch (SqlException)
            {
                _examMessage.Text = "Не удалось загрузить испытания. Проверьте обновление базы.";
            }
        }

        private void SaveExamScores(object? sender, EventArgs e)
        {
            if (_studentId is not int studentId || SelectedCourseApplicationId is not int applicationId ||
                _examDirectionId is not int directionId || !_examScores.EndEdit())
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
                        WHERE ID = @id AND [СтудентId] = @student AND [НаправлениеId] = @direction
                    )
                        THROW 50010, N'Заявление изменилось.', 1;
                    DELETE FROM dbo.[БаллыИспытаний] WHERE [ЗаявкаId] = @id;",
                    connection, transaction);
                clear.Parameters.Add("@id", SqlDbType.Int).Value = applicationId;
                clear.Parameters.Add("@student", SqlDbType.Int).Value = studentId;
                clear.Parameters.Add("@direction", SqlDbType.Int).Value = directionId;
                clear.ExecuteNonQuery();

                using var insert = new SqlCommand(@"
                    INSERT INTO dbo.[БаллыИспытаний] ([ЗаявкаId], [НаправлениеId], [ПредметId], [Балл])
                    VALUES (@id, @direction, @subject, @score);", connection, transaction);
                insert.Parameters.Add("@id", SqlDbType.Int).Value = applicationId;
                insert.Parameters.Add("@direction", SqlDbType.Int).Value = directionId;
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
                ApplicationsNotice("Заявление или состав предметов направления изменились. Откройте заявление заново.");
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
