using Microsoft.Data.SqlClient;
using System.Data;

namespace baza_uchet
{
    internal sealed class formDirectionEditor : Form
    {
        private readonly int? _directionId;
        private readonly int _departmentId;
        private readonly int _yearId;
        private readonly bool _requiresSubjects;
        private readonly TextBox _name = new() { MaxLength = 200, Dock = DockStyle.Top };
        private readonly TextBox _abbreviation = new()
        {
            MaxLength = DirectionAbbreviation.MaxLength, Dock = DockStyle.Top,
            CharacterCasing = CharacterCasing.Upper, PlaceholderText = "Автоматически"
        };
        private readonly ComboBox _subject = new() { Width = 275, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly ListBox _subjects = new() { Dock = DockStyle.Fill };
        private readonly HashSet<int> _originalSubjects = new();

        public formDirectionEditor(int? directionId, int departmentId, int yearId, bool requiresSubjects)
        {
            _directionId = directionId;
            _departmentId = departmentId;
            _yearId = yearId;
            _requiresSubjects = requiresSubjects;
            Text = directionId.HasValue ? "Изменить направление" : "Новое направление";
            StartPosition = FormStartPosition.CenterScreen;
            MaximizeBox = false;
            ClientSize = new Size(605, 375);
            MinimumSize = new Size(620, 330);
            Padding = new Padding(12);
            BackColor = GridStyle.PageBack;
            _name.MaximumSize = new Size(420, 0);
            _abbreviation.MaximumSize = new Size(180, 0);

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
            save.Click += SaveDirection;
            AcceptButton = save;
            var cancel = new Button { Text = "Отмена", AutoSize = true, DialogResult = DialogResult.Cancel };
            CancelButton = cancel;
            var actions = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true };
            actions.Controls.AddRange(new Control[] { save, cancel });
            Controls.Add(_subjects);
            Controls.Add(actions);
            Controls.Add(select);
            Controls.Add(_abbreviation);
            Controls.Add(new Label { Text = "Аббревиатура для номера заявления", Dock = DockStyle.Top, Height = 20 });
            Controls.Add(_name);
            Controls.Add(new Label { Text = "Название направления", Dock = DockStyle.Top, Height = 20 });
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            try
            {
                using var connection = new SqlConnection(DbConfig.ConnectionString);
                connection.Open();

                if (_directionId is int directionId)
                {
                    using var name = new SqlCommand(
                        "SELECT [Название], [Аббревиатура] FROM dbo.[Программы обучения] WHERE ID = @id", connection);
                    name.Parameters.Add("@id", SqlDbType.Int).Value = directionId;
                    using var record = name.ExecuteReader();
                    if (!record.Read())
                    {
                        Notice("Направление больше недоступно.");
                        Close();
                        return;
                    }
                    _name.Text = record.GetString(0);
                    _abbreviation.Text = record.IsDBNull(1) ? "" : record.GetString(1);
                    _abbreviation.PlaceholderText = DirectionAbbreviation.Suggest(_name.Text, directionId);
                }

                using var query = new SqlCommand(@"
                    SELECT п.ID, п.[Название], CAST(CASE WHEN нп.[ПредметId] IS NULL THEN 0 ELSE 1 END AS bit)
                    FROM dbo.[Предметы] п
                    LEFT JOIN dbo.[ПредметыНаправлений] нп ON нп.[ПредметId] = п.ID AND нп.[НаправлениеId] = @id
                    ORDER BY п.[Название], п.ID", connection);
                query.Parameters.Add("@id", SqlDbType.Int).Value = (object?)_directionId ?? DBNull.Value;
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
            }
            catch (SqlException)
            {
                Notice("Не удалось загрузить направление и предметы. Проверьте обновление базы.");
                Close();
            }
        }

        private void SaveDirection(object? sender, EventArgs e)
        {
            string name = _name.Text.Trim();
            string abbreviation = _abbreviation.Text.Trim().ToUpperInvariant();
            var subjects = _subjects.Items.Cast<CourseLookupItem>().Select(subject => subject.Id).ToHashSet();
            if (name.Length == 0)
            {
                Notice("Укажите название направления.");
                return;
            }
            if (_requiresSubjects && subjects.Count == 0)
            {
                Notice("Добавьте хотя бы один предмет для направления ВШТЭ.");
                return;
            }
            if (abbreviation.Length > 0 && !DirectionAbbreviation.IsValid(abbreviation))
            {
                Notice("Используйте в аббревиатуре до 16 русских или латинских букв и цифр.");
                return;
            }

            try
            {
                using var connection = new SqlConnection(DbConfig.ConnectionString);
                connection.Open();
                using var transaction = connection.BeginTransaction();
                using var duplicate = new SqlCommand(@"
                    SELECT TOP (1) 1
                    FROM dbo.[Программы обучения] н WITH (UPDLOCK, HOLDLOCK)
                    LEFT JOIN dbo.[Программы обучения] тек ON тек.ID = @id
                    WHERE н.[Название] = @name
                        AND н.[ПодразделениеId] = COALESCE(тек.[ПодразделениеId], @department)
                        AND н.[ГодНабораId] = COALESCE(тек.[ГодНабораId], @year)
                        AND (@id IS NULL OR (н.ID <> @id AND тек.[Название] <> @name));",
                    connection, transaction);
                duplicate.Parameters.Add("@id", SqlDbType.Int).Value = (object?)_directionId ?? DBNull.Value;
                duplicate.Parameters.Add("@name", SqlDbType.NVarChar, 200).Value = name;
                duplicate.Parameters.Add("@department", SqlDbType.Int).Value = _departmentId;
                duplicate.Parameters.Add("@year", SqlDbType.Int).Value = _yearId;
                if (duplicate.ExecuteScalar() is int)
                {
                    transaction.Rollback();
                    Notice("Направление с таким названием уже есть в этом подразделении и году набора.");
                    return;
                }

                using var direction = new SqlCommand(_directionId.HasValue ? @"
                    UPDATE dbo.[Программы обучения] SET [Название] = @name, [Аббревиатура] = @code
                    OUTPUT INSERTED.ID WHERE ID = @id;" : @"
                    INSERT INTO dbo.[Программы обучения] ([Название], [ПодразделениеId], [ГодНабораId], [Аббревиатура])
                    OUTPUT INSERTED.ID VALUES (@name, @department, @year, @code);",
                    connection, transaction);
                direction.Parameters.Add("@name", SqlDbType.NVarChar, 200).Value = name;
                direction.Parameters.Add("@code", SqlDbType.NVarChar, DirectionAbbreviation.MaxLength).Value =
                    abbreviation.Length == 0 ? DBNull.Value : abbreviation;
                if (_directionId is int existingId)
                    direction.Parameters.Add("@id", SqlDbType.Int).Value = existingId;
                else
                {
                    direction.Parameters.Add("@department", SqlDbType.Int).Value = _departmentId;
                    direction.Parameters.Add("@year", SqlDbType.Int).Value = _yearId;
                }
                if (direction.ExecuteScalar() is not int directionId)
                {
                    transaction.Rollback();
                    Notice("Направление больше недоступно.");
                    return;
                }

                using var remove = new SqlCommand(
                    "DELETE FROM dbo.[ПредметыНаправлений] WHERE [НаправлениеId] = @direction AND [ПредметId] = @subject",
                    connection, transaction);
                using var add = new SqlCommand(
                    "INSERT INTO dbo.[ПредметыНаправлений] ([НаправлениеId], [ПредметId]) VALUES (@direction, @subject)",
                    connection, transaction);
                remove.Parameters.Add("@direction", SqlDbType.Int).Value = directionId;
                add.Parameters.Add("@direction", SqlDbType.Int).Value = directionId;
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
                Notice("Проверьте подразделение, год и предметы. Предмет с сохранёнными баллами убрать нельзя.");
            }
            catch (SqlException exception) when (exception.Number is 2601 or 2627)
            {
                Notice("Состав предметов изменился. Откройте направление заново.");
            }
            catch (SqlException)
            {
                Notice("Не удалось сохранить направление.");
            }
        }

        private void Notice(string message) =>
            MessageBox.Show(this, message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
