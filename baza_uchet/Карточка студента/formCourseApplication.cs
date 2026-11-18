using Microsoft.Data.SqlClient;
using System.Data;

namespace baza_uchet
{
    internal sealed class formCourseApplication : Form
    {
        private readonly int _studentId;
        private readonly int? _applicationId;
        private readonly ComboBox _direction = new() { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
        private readonly ComboBox _basis = new() { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
        private readonly ComboBox _status = new() { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
        private readonly Label _basisHint = new() { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8) };
        private readonly TabControl _tabs = new() { Dock = DockStyle.Fill };
        private readonly TabPage _contractPage = new("Договор");
        private readonly CourseContractFields _contractFields = new();
        private bool _hasStoredContract;

        public formCourseApplication(int studentId, int? applicationId)
        {
            _studentId = studentId;
            _applicationId = applicationId;
            Text = applicationId.HasValue ? "Заявление на подготовительные курсы" : "Новое заявление";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(650, 535);
            MinimumSize = new Size(520, 420);
            Padding = new Padding(12);
            BackColor = GridStyle.PageBack;

            _status.Items.AddRange(new object[] { "Новая", "В обработке", "Подтверждена" });
            _status.SelectedIndex = 0;
            _basis.Items.AddRange(new object[] { "Бюджет", "Внебюджет" });
            _basis.SelectedIndexChanged += (_, _) => ShowContractPage();

            var fields = new TableLayoutPanel
            {
                ColumnCount = 2, Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8)
            };
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145));
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            AddField(fields, "Направление", _direction);
            AddField(fields, "Основание", _basis);
            AddField(fields, "Статус", _status);

            var details = new TabPage("Основное") { BackColor = Color.White };
            _basisHint.ForeColor = GridStyle.HeaderText;
            details.Controls.Add(fields);
            details.Controls.Add(_basisHint);
            _tabs.TabPages.Add(details);
            _contractPage.Controls.Add(_contractFields);
            _basis.SelectedIndex = 1;

            var save = new Button { Text = "Сохранить заявление", AutoSize = true };
            GridStyle.ApplyAccentButton(save, GridStyle.ApplicationAccent);
            save.Click += SaveApplication;
            AcceptButton = save;
            var cancel = new Button { Text = "Отмена", AutoSize = true, DialogResult = DialogResult.Cancel };
            CancelButton = cancel;
            var actions = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true, Padding = new Padding(0, 8, 0, 0) };
            actions.Controls.AddRange(new Control[] { save, cancel });
            Controls.Add(_tabs);
            Controls.Add(actions);
            if (!applicationId.HasValue)
            {
                Controls.Add(new Label
                {
                    Text = "Номер заявления присвоится при сохранении.", Dock = DockStyle.Top,
                    AutoSize = true, Padding = new Padding(8, 0, 8, 8)
                });
            }
        }

        private bool IsPaid => _basis.SelectedIndex == 1;

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            try
            {
                using var connection = new SqlConnection(DbConfig.ConnectionString);
                connection.Open();
                if (LoadApplication(connection))
                    return;
            }
            catch (SqlException exception) when (exception.Number is 207 or 208)
            {
                Notice("Выполните обновлённый BazaUchetDev.sql в базе BazaUchetDev.");
            }
            catch (SqlException)
            {
                Notice("Не удалось загрузить заявление.");
            }

            Close();
        }

        private bool LoadApplication(SqlConnection connection)
        {
            int? selectedDirection = null;
            if (_applicationId.HasValue)
            {
                using var application = new SqlCommand(@"
                    SELECT [НаправлениеId], [Статус], [Внебюджет], [Номер] FROM dbo.[ЗаявкиНаКурсы]
                    WHERE ID = @id AND [СтудентId] = @student", connection);
                application.Parameters.Add("@id", SqlDbType.Int).Value = _applicationId.Value;
                application.Parameters.Add("@student", SqlDbType.Int).Value = _studentId;
                using var reader = application.ExecuteReader();
                if (!reader.Read())
                {
                    Notice("Заявление больше недоступно.");
                    return false;
                }
                selectedDirection = reader.GetInt32(0);
                _status.SelectedItem = reader.GetString(1);
                _basis.SelectedIndex = reader.GetBoolean(2) ? 1 : 0;
                Text = $"Заявление {reader.GetString(3)}";
            }

            using (var directions = new SqlCommand(@"
                SELECT н.ID, CONCAT(н.[Название], N' — ', г.[Год])
                FROM dbo.[Программы обучения] н
                JOIN dbo.[Подразделения] п ON п.ID = н.[ПодразделениеId]
                JOIN dbo.[ГодыНабора] г ON г.ID = н.[ГодНабораId]
                WHERE п.[Название] = N'ВШТЭ' OR н.ID = @selected
                ORDER BY г.[Год] DESC, н.[Название], н.ID", connection))
            {
                directions.Parameters.Add("@selected", SqlDbType.Int).Value = (object?)selectedDirection ?? DBNull.Value;
                using var reader = directions.ExecuteReader();
                while (reader.Read())
                {
                    var item = new CourseLookupItem(reader.GetInt32(0), reader.GetString(1));
                    _direction.Items.Add(item);
                    if (item.Id == selectedDirection)
                        _direction.SelectedItem = item;
                }
            }
            if (_direction.Items.Count == 0)
            {
                Notice("Добавьте направление для подразделения «ВШТЭ» в справочник «Направления».");
                return false;
            }

            LoadContract(connection);
            return true;
        }

        private void LoadContract(SqlConnection connection)
        {
            using (var relatives = new SqlCommand(@"
                SELECT ID, CONCAT([Роль], N' — ', RTRIM(CONCAT([Фамилия], N' ', [Имя], N' ', [Отчество])))
                FROM dbo.[СемьяСтудента]
                WHERE [СтудентId] = @student AND (
                    [Роль] IN (N'Мать', N'Отец', N'Опекун')
                    OR ID = (SELECT [РодительId] FROM dbo.[ДоговорыНаКурсы] WHERE [ЗаявкаId] = @application)
                )
                ORDER BY [Роль], [Фамилия], [Имя]", connection))
            {
                relatives.Parameters.Add("@student", SqlDbType.Int).Value = _studentId;
                relatives.Parameters.Add("@application", SqlDbType.Int).Value = (object?)_applicationId ?? DBNull.Value;
                using var reader = relatives.ExecuteReader();
                while (reader.Read())
                    _contractFields.AddRelative(reader.GetInt32(0), reader.GetString(1));
            }

            using (var estimates = new SqlCommand(@"
                SELECT ID, CONCAT([Код], N' — ', [Название]) FROM dbo.[Сметы] ORDER BY [Код], ID", connection))
            using (var reader = estimates.ExecuteReader())
            {
                while (reader.Read())
                    _contractFields.AddEstimate(reader.GetInt32(0), reader.GetString(1));
            }

            if (_applicationId is not int applicationId || !IsPaid)
                return;

            using var contract = new SqlCommand(@"
                SELECT [Номер], [Дата], [СметаId], [ТипЗаказчика], [РодительId], [Наименование],
                    [ИНН], [КПП], [ОГРН], [ЮридическийАдрес], [РасчётныйСчёт], [БИК], [СуммаОбучения]
                FROM dbo.[ДоговорыНаКурсы] WHERE [ЗаявкаId] = @id AND [СтудентId] = @student", connection);
            contract.Parameters.Add("@id", SqlDbType.Int).Value = applicationId;
            contract.Parameters.Add("@student", SqlDbType.Int).Value = _studentId;
            using var data = contract.ExecuteReader();
            if (!data.Read())
                return;

            _hasStoredContract = true;
            _contractFields.LoadValues(new CourseContractFields.Contract(
                ReadText(data, 0), data.IsDBNull(1) ? null : data.GetDateTime(1),
                data.IsDBNull(12) ? null : data.GetDecimal(12),
                data.IsDBNull(2) ? null : data.GetInt32(2), (CourseContractFields.PayerType)data.GetByte(3),
                data.IsDBNull(4) ? null : data.GetInt32(4), ReadText(data, 5), ReadText(data, 6), ReadText(data, 7),
                ReadText(data, 8), ReadText(data, 9), ReadText(data, 10), ReadText(data, 11)));
        }

        private void SaveApplication(object? sender, EventArgs e)
        {
            if (_direction.SelectedItem is not CourseLookupItem direction || _status.SelectedItem is not string status)
            {
                Notice("Выберите одно направление и статус заявления.");
                return;
            }

            if (!IsPaid && _hasStoredContract)
            {
                Notice("У заявления есть договор. Чтобы выбрать бюджет, сначала очистите реквизиты договора и сохраните заявление.");
                return;
            }

            try
            {
                var contract = IsPaid ? _contractFields.ReadValues() : null;
                using var connection = new SqlConnection(DbConfig.ConnectionString);
                connection.Open();
                using var transaction = connection.BeginTransaction();

                using var application = new SqlCommand(_applicationId.HasValue ? @"
                    UPDATE dbo.[ЗаявкиНаКурсы]
                    SET [НаправлениеId] = @direction, [Статус] = @status, [Внебюджет] = @paid
                    OUTPUT INSERTED.ID
                    WHERE ID = @id AND [СтудентId] = @student;" : @"
                    INSERT INTO dbo.[ЗаявкиНаКурсы] ([СтудентId], [НаправлениеId], [Статус], [Внебюджет])
                    OUTPUT INSERTED.ID VALUES (@student, @direction, @status, @paid);", connection, transaction);
                if (_applicationId is int id)
                    application.Parameters.Add("@id", SqlDbType.Int).Value = id;
                application.Parameters.Add("@student", SqlDbType.Int).Value = _studentId;
                application.Parameters.Add("@direction", SqlDbType.Int).Value = direction.Id;
                application.Parameters.Add("@status", SqlDbType.NVarChar, 20).Value = status;
                application.Parameters.Add("@paid", SqlDbType.Bit).Value = IsPaid;
                if (application.ExecuteScalar() is not int applicationId)
                {
                    transaction.Rollback();
                    Notice("Заявление больше недоступно.");
                    return;
                }

                if (contract?.HasDetails == true)
                    SaveContract(connection, transaction, applicationId, contract);
                else if (IsPaid && _hasStoredContract)
                {
                    using var delete = new SqlCommand(
                        "DELETE FROM dbo.[ДоговорыНаКурсы] WHERE [ЗаявкаId] = @id", connection, transaction);
                    delete.Parameters.Add("@id", SqlDbType.Int).Value = applicationId;
                    delete.ExecuteNonQuery();
                }

                transaction.Commit();
                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException exception)
            {
                _tabs.SelectedTab = _contractPage;
                Notice(exception.Message);
            }
            catch (SqlException exception) when (exception.Number == 547)
            {
                Notice("Не удалось изменить заявление. Проверьте сохранённый договор, баллы и выбранные записи справочников.");
            }
            catch (SqlException)
            {
                Notice("Не удалось сохранить заявление.");
            }
        }

        private void SaveContract(SqlConnection connection, SqlTransaction transaction, int id, CourseContractFields.Contract contract)
        {
            using var command = new SqlCommand(@"
                UPDATE dbo.[ДоговорыНаКурсы] SET [Номер] = @number, [Дата] = @date, [СуммаОбучения] = @tuition, [СметаId] = @estimate,
                    [ТипЗаказчика] = @payer, [РодительId] = @relative, [Наименование] = @company, [ИНН] = @inn,
                    [КПП] = @kpp, [ОГРН] = @ogrn, [ЮридическийАдрес] = @address, [РасчётныйСчёт] = @account, [БИК] = @bik
                WHERE [ЗаявкаId] = @id;
                IF @@ROWCOUNT = 0
                    INSERT INTO dbo.[ДоговорыНаКурсы] ([ЗаявкаId], [СтудентId], [Номер], [Дата], [СуммаОбучения], [СметаId],
                        [ТипЗаказчика], [РодительId], [Наименование], [ИНН], [КПП], [ОГРН],
                        [ЮридическийАдрес], [РасчётныйСчёт], [БИК])
                    VALUES (@id, @student, @number, @date, @tuition, @estimate, @payer, @relative,
                        @company, @inn, @kpp, @ogrn, @address, @account, @bik);", connection, transaction);
            command.Parameters.Add("@id", SqlDbType.Int).Value = id;
            command.Parameters.Add("@student", SqlDbType.Int).Value = _studentId;
            command.Parameters.Add("@date", SqlDbType.Date).Value = (object?)contract.Date ?? DBNull.Value;
            var tuition = command.Parameters.Add("@tuition", SqlDbType.Decimal);
            tuition.Precision = 12;
            tuition.Scale = 2;
            tuition.Value = (object?)contract.TuitionAmount ?? DBNull.Value;
            command.Parameters.Add("@estimate", SqlDbType.Int).Value = (object?)contract.EstimateId ?? DBNull.Value;
            command.Parameters.Add("@payer", SqlDbType.TinyInt).Value = (byte)contract.Payer;
            command.Parameters.Add("@relative", SqlDbType.Int).Value = (object?)contract.RelativeId ?? DBNull.Value;
            AddText(command, "@number", 50, contract.Number);
            AddText(command, "@company", 250, contract.CompanyName);
            AddText(command, "@inn", 12, contract.Inn);
            AddText(command, "@kpp", 9, contract.Kpp);
            AddText(command, "@ogrn", 13, contract.Ogrn);
            AddText(command, "@address", 300, contract.LegalAddress);
            AddText(command, "@account", 20, contract.BankAccount);
            AddText(command, "@bik", 9, contract.Bik);
            command.ExecuteNonQuery();
        }

        private void ShowContractPage()
        {
            _basisHint.Text = IsPaid
                ? "Данные об оплате и заказчике указываются на вкладке «Договор»."
                : "Для бюджетного заявления договор не заполняется.";
            _basisHint.BackColor = IsPaid ? GridStyle.ContractBack : Color.FromArgb(237, 240, 243);
            if (IsPaid && !_tabs.TabPages.Contains(_contractPage))
                _tabs.TabPages.Add(_contractPage);
            else if (!IsPaid)
                _tabs.TabPages.Remove(_contractPage);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _contractPage.Parent == null)
                _contractPage.Dispose();
            base.Dispose(disposing);
        }

        private static void AddField(TableLayoutPanel layout, string label, Control control)
        {
            int row = layout.RowCount++;
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left }, 0, row);
            layout.Controls.Add(control, 1, row);
        }

        private static string? ReadText(SqlDataReader reader, int index) => reader.IsDBNull(index) ? null : reader.GetString(index);

        private static void AddText(SqlCommand command, string name, int size, string? value) =>
            command.Parameters.Add(name, SqlDbType.NVarChar, size).Value = (object?)value ?? DBNull.Value;

        private void Notice(string message) =>
            MessageBox.Show(this, message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
