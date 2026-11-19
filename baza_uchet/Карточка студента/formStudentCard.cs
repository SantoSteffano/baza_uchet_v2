using Microsoft.Data.SqlClient;
using System.Data;

namespace baza_uchet
{
    public partial class formStudentCard : Form
    {
        private int? _studentId;
        private int? _educationDocumentId;
        private bool _loadFailed;
        private readonly DataGridView _documents = new();
        private readonly DataGridView _family = new();
        internal bool HasSavedStudent { get; private set; }

        public formStudentCard(int? studentId = null)
        {
            InitializeComponent();
            _studentId = studentId;
            BackColor = GridStyle.PageBack;
            foreach (TabPage page in tabControl1.TabPages)
                page.BackColor = GridStyle.PageBack;
            GridStyle.ApplyAccentButton(btnSaveCard);
            GridStyle.ApplyHeaderBanner(lblStudentName);
            grpAddress.BackColor = GridStyle.HeaderBack;
            grpAddressFact.BackColor = Color.White;
            InitializeEducationLayout();
            InitializeDocumentsAndFamily();
            InitializeCourseApplications();
        }

        private void InitializeEducationLayout()
        {
            tabPage5.Text = "Учёба";
            tabPage5.BackColor = GridStyle.PageBack;
            tabPage5.AutoScroll = true;
            tabPage5.Padding = new Padding(12);
            lblInstitution.Text = "Название";
            lblInstitutionType.Text = "Тип заведения";
            grpEducation.Text = "Учебное заведение";
            var document = new GroupBox { Text = "Документ об образовании" };
            GridStyle.FillFieldSection(grpEducation, 133,
                (lblInstitution, txtInstitution), (lblInstitutionType, cmbInstitutionType), (lblCountry, cmbCountry),
                (lblLanguage, cmbLanguage), (lblEducationType, cmbEducationType));
            GridStyle.FillFieldSection(document, 117,
                (lblEduDocType, cmbEduDocType), (lblSeries, txtSeries), (lblNumber, txtNumber), (lblIssueDate, dtpIssueDate));

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Top, AutoSize = true, ColumnCount = 2, RowCount = 1,
                MinimumSize = new Size(660, 0)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46));
            foreach (GroupBox section in new[] { grpEducation, document })
            {
                section.Dock = DockStyle.Fill;
                section.AutoSize = true;
                section.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            }
            layout.Controls.Add(grpEducation, 0, 0);
            layout.Controls.Add(document, 1, 0);
            tabPage5.Controls.Add(layout);
        }

        private void InitializeDocumentsAndFamily()
        {
            tabPage6.Padding = tabPage3.Padding = new Padding(10);
            _documents.Columns.AddRange(
                new DataGridViewTextBoxColumn { DataPropertyName = "Группа", HeaderText = "Категория", MinimumWidth = 108, FillWeight = 24 },
                new DataGridViewTextBoxColumn { DataPropertyName = "Вид документа", HeaderText = "Вид документа", MinimumWidth = 135, FillWeight = 54 },
                new DataGridViewTextBoxColumn { DataPropertyName = "Серия и номер", HeaderText = "Серия и номер", MinimumWidth = 115, FillWeight = 33 },
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "Дата", HeaderText = "Дата выдачи", MinimumWidth = 105, FillWeight = 23,
                    DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy" }
                },
                new DataGridViewTextBoxColumn
                {
                    Name = "Status", DataPropertyName = "Статус", HeaderText = "Статус", MinimumWidth = 115, FillWeight = 25
                });
            _documents.CellFormatting += FormatRecordCell;
            var addDocument = new Button { Text = "Добавить документ" };
            var openDocument = new Button { Text = "Открыть", Enabled = false };
            var deleteDocument = new Button { Text = "Удалить", Enabled = false };
            addDocument.Click += btnAddDocument_Click;
            openDocument.Click += (_, _) => OpenSelectedDocument();
            deleteDocument.Click += btnDeleteDocument_Click;
            _documents.CellDoubleClick += (_, e) =>
            {
                if (e.RowIndex >= 0)
                    OpenSelectedDocument();
            };
            _documents.CurrentCellChanged += (_, _) => openDocument.Enabled = deleteDocument.Enabled = SelectedDocument.HasValue;
            _documents.DataBindingComplete += (_, _) => openDocument.Enabled = deleteDocument.Enabled = SelectedDocument.HasValue;
            AddRecordTable(tabPage6, _documents, addDocument, openDocument, deleteDocument);

            _family.Columns.AddRange(
                new DataGridViewTextBoxColumn { DataPropertyName = "Роль", HeaderText = "Кем приходится", MinimumWidth = 135, FillWeight = 23 },
                new DataGridViewTextBoxColumn { DataPropertyName = "ФИО", HeaderText = "ФИО", MinimumWidth = 155, FillWeight = 55 },
                new DataGridViewTextBoxColumn { DataPropertyName = "Телефон", HeaderText = "Телефон", MinimumWidth = 130, FillWeight = 25 });
            var addRelative = new Button { Text = "Добавить родственника" };
            var openRelative = new Button { Text = "Открыть", Enabled = false };
            var deleteRelative = new Button { Text = "Удалить", Enabled = false };
            addRelative.Click += btnAddFamily_Click;
            openRelative.Click += (_, _) => OpenSelectedRelative();
            deleteRelative.Click += btnDeleteFamily_Click;
            _family.CellDoubleClick += (_, e) =>
            {
                if (e.RowIndex >= 0)
                    OpenSelectedRelative();
            };
            _family.CurrentCellChanged += (_, _) => openRelative.Enabled = deleteRelative.Enabled = SelectedFamilyMemberId.HasValue;
            _family.DataBindingComplete += (_, _) => openRelative.Enabled = deleteRelative.Enabled = SelectedFamilyMemberId.HasValue;
            AddRecordTable(tabPage3, _family, addRelative, openRelative, deleteRelative);
            tabPage3.Controls.Add(GridStyle.CreateHint(
                "Если родитель или опекун будет заказчиком по договору, сначала добавьте его здесь."));
        }

        private int? SelectedFamilyMemberId =>
            (_family.CurrentRow?.DataBoundItem as DataRowView)?.Row.Field<int>("ID");

        private (int GroupId, int DocumentId)? SelectedDocument =>
            _documents.CurrentRow?.DataBoundItem is DataRowView document
                ? (document.Row.Field<int>("ГруппаId"), document.Row.Field<int>("ДокументId"))
                : null;

        private void OpenSelectedDocument()
        {
            if (SelectedDocument is { } document)
                OpenDocumentDetail(document.GroupId, document.DocumentId);
        }

        private void OpenSelectedRelative()
        {
            if (SelectedFamilyMemberId is int id)
                OpenFamilyMember(id);
        }

        private static void AddRecordTable(Control container, DataGridView grid, params Button[] buttons)
        {
            GridStyle.ApplyCardGrid(grid);
            grid.Dock = DockStyle.Fill;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.TabIndex = 1;

            var actions = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(0, 3, 0, 5) };
            foreach (Button button in buttons)
            {
                button.AutoSize = true;
                button.MinimumSize = new Size(80, 30);
            }
            GridStyle.ApplyAccentButton(buttons[0], GridStyle.ApplicationAccent);
            actions.Controls.AddRange(buttons);
            container.Controls.Add(grid);
            container.Controls.Add(actions);
        }

        private void chkAddressSame_CheckedChanged(object sender, EventArgs e)
        {
            grpAddressFact.Visible = !chkAddressSame.Checked;
        }

        private void chkKladr_CheckedChanged(object sender, EventArgs e)
        {
            bool viaKladr = chkKladr.Checked;
            txtRegion.ReadOnly = viaKladr;
            txtCity.ReadOnly = viaKladr;
            txtStreet.ReadOnly = viaKladr;
            btnPickAddress.Enabled = viaKladr;
        }

        private void btnPickAddress_Click(object sender, EventArgs e)
        {
            using var dialog = new formKladrPicker();
            if (FormNavigation.ShowDialog(this, dialog) != DialogResult.OK) return;

            txtRegion.Text = dialog.SelectedRegion;
            txtCity.Text = dialog.SelectedCity;
            txtStreet.Text = dialog.SelectedStreet;
        }

        private void chkKladrFact_CheckedChanged(object sender, EventArgs e)
        {
            bool viaKladr = chkKladrFact.Checked;
            txtRegionFact.ReadOnly = viaKladr;
            txtCityFact.ReadOnly = viaKladr;
            txtStreetFact.ReadOnly = viaKladr;
            btnPickAddressFact.Enabled = viaKladr;
        }

        private void btnPickAddressFact_Click(object sender, EventArgs e)
        {
            using var dialog = new formKladrPicker();
            if (FormNavigation.ShowDialog(this, dialog) != DialogResult.OK) return;

            txtRegionFact.Text = dialog.SelectedRegion;
            txtCityFact.Text = dialog.SelectedCity;
            txtStreetFact.Text = dialog.SelectedStreet;
        }

        private void NameOnlyTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;
            if (char.IsLetter(e.KeyChar) || e.KeyChar == ' ' || e.KeyChar == '-') return;
            e.Handled = true;
        }

        private void formStudentCard_Load(object sender, EventArgs e)
        {
            string stage = "подключение к базе";
            try
            {
                using var connection = new SqlConnection(DbConfig.ConnectionString);
                connection.Open();
                stage = "загрузка справочников";
                LoadLookups(connection);

                if (_studentId is not int studentId)
                    return;

                stage = "загрузка анкеты";
                LoadStudent(studentId, connection);
                stage = "загрузка сведений об образовании";
                LoadEducationDocument(studentId, connection);
                stage = "загрузка документов";
                LoadDocuments(connection);
                stage = "загрузка сведений о семье";
                LoadFamily(connection);
            }
            catch (SqlException error)
            {
                _loadFailed = true;
                string message = error.Number == -2 ? "Истекло время ожидания SQL Server." : "Ошибка SQL Server.";
                MessageBox.Show(this, $"{message}\nЭтап — {stage}. Код SQL — {error.Number}.",
                    "Не удалось открыть карточку", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void LoadFamily(SqlConnection? sharedConnection = null)
        {
            using var ownConnection = sharedConnection is null ? new SqlConnection(DbConfig.ConnectionString) : null;
            using var command = new SqlCommand(@"
                SELECT ID, Роль,
                    LTRIM(CONCAT(Фамилия, ' ', Имя, ' ', Отчество)) AS ФИО,
                    Телефон
                FROM СемьяСтудента
                WHERE СтудентId = @id
                ORDER BY
                    CASE Роль WHEN N'Мать' THEN 0 WHEN N'Отец' THEN 1 ELSE 2 END,
                    ФИО", sharedConnection ?? ownConnection);
            command.Parameters.AddWithValue("@id", _studentId!.Value);

            var table = new DataTable();
            using var adapter = new SqlDataAdapter(command);
            adapter.Fill(table);

            _family.DataSource = table;
        }

        private void btnAddFamily_Click(object? sender, EventArgs e)
        {
            if (!_studentId.HasValue)
            {
                MessageBox.Show(this, "Сначала сохраните карточку студента.", "Оповещение", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            OpenFamilyMember(null);
        }

        private void OpenFamilyMember(int? familyMemberId)
        {
            using var form = new formFamilyMember(_studentId!.Value, familyMemberId);
            if (FormNavigation.ShowDialog(this, form) == DialogResult.OK)
            {
                LoadFamily();
            }
        }

        private void btnDeleteFamily_Click(object? sender, EventArgs e)
        {
            if (SelectedFamilyMemberId is not int familyMemberId) return;

            var confirm = MessageBox.Show(this, "Удалить выбранного родственника?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                using var connection = new SqlConnection(DbConfig.ConnectionString);
                using var command = new SqlCommand("DELETE FROM СемьяСтудента WHERE ID = @id", connection);
                command.Parameters.Add("@id", SqlDbType.Int).Value = familyMemberId;
                connection.Open();
                command.ExecuteNonQuery();
                LoadFamily();
            }
            catch (SqlException exception) when (exception.Number == 547)
            {
                MessageBox.Show(this, "Родственник указан в договоре. Сначала измените заказчика.",
                    "Семья", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadDocuments(SqlConnection? sharedConnection = null)
        {
            using var ownConnection = sharedConnection is null ? new SqlConnection(DbConfig.ConnectionString) : null;
            using var command = new SqlCommand(@"
                SELECT 1 AS ГруппаId, N'Личность' AS Группа, дл.ID AS ДокументId, вд.Название AS [Вид документа],
                    CONCAT(дл.Серия, ' ', дл.Номер) AS [Серия и номер], дл.ДатаВыдачи AS Дата,
                    CASE дл.Статус WHEN 1 THEN N'Не проверен' WHEN 2 THEN N'В обработке' ELSE N'Проверен' END AS Статус
                FROM ДокументыЛичности дл
                JOIN ВидыДокументов вд ON дл.ВидДокументаId = вд.ID
                WHERE дл.СтудентId = @id

                UNION ALL

                SELECT 2, N'Образование', до.ID, вд.Название,
                    CONCAT(до.Серия, ' ', до.Номер), до.ДатаВыдачи,
                    CASE до.Статус WHEN 1 THEN N'Не проверен' WHEN 2 THEN N'В обработке' ELSE N'Проверен' END
                FROM ДокументыОбОбразовании до
                JOIN ВидыДокументов вд ON до.ВидДокументаId = вд.ID
                WHERE до.СтудентId = @id

                UNION ALL

                SELECT 3, N'Абитуриент', да.ID, вд.Название,
                    CONCAT(да.Серия, ' ', да.Номер), да.ДатаВыдачи,
                    CASE да.Статус WHEN 1 THEN N'Не проверен' WHEN 2 THEN N'В обработке' ELSE N'Проверен' END
                FROM ДокументыАбитуриента да
                JOIN ВидыДокументов вд ON да.ВидДокументаId = вд.ID
                WHERE да.СтудентId = @id

                ORDER BY 1", sharedConnection ?? ownConnection);
            command.Parameters.AddWithValue("@id", _studentId!.Value);

            var table = new DataTable();
            using var adapter = new SqlDataAdapter(command);
            adapter.Fill(table);

            _documents.DataSource = table;
        }

        private void btnAddDocument_Click(object? sender, EventArgs e)
        {
            if (!_studentId.HasValue)
            {
                MessageBox.Show(this, "Сначала сохраните карточку студента.", "Оповещение", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            OpenDocumentDetail(null, null);
        }

        private void OpenDocumentDetail(int? groupId, int? documentId)
        {
            using var form = new formDocumentDetail(_studentId!.Value, groupId, documentId);
            if (FormNavigation.ShowDialog(this, form) == DialogResult.OK)
            {
                LoadDocuments();
            }
        }

        private void btnDeleteDocument_Click(object? sender, EventArgs e)
        {
            if (SelectedDocument is not (int groupId, int documentId)) return;

            var confirm = MessageBox.Show(this, "Удалить выбранный документ?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            string tableName = groupId switch
            {
                1 => "ДокументыЛичности",
                2 => "ДокументыОбОбразовании",
                _ => "ДокументыАбитуриента"
            };

            using var connection = new SqlConnection(DbConfig.ConnectionString);
            connection.Open();
            var command = new SqlCommand($"DELETE FROM {tableName} WHERE ID = @id", connection);
            command.Parameters.AddWithValue("@id", documentId);
            command.ExecuteNonQuery();

            if (groupId == 2) _educationDocumentId = null;

            LoadDocuments();
            if (groupId == 2) LoadEducationDocument(_studentId!.Value);
        }

        private void LoadLookups(SqlConnection connection)
        {
            using var adapter = new SqlDataAdapter(@"
                SELECT ID, Название FROM Гражданство;
                SELECT ID, Название FROM ТипыУчебныхЗаведений;
                SELECT ID, Название FROM ЯзыкиИзучения;
                SELECT ID, Название FROM ВидыОбразования;
                SELECT ID, Название FROM ВидыДокументов WHERE ТипДокументаId = 2;", connection);
            var lookups = new DataSet();
            adapter.Fill(lookups);

            BindLookup(cmbCitizenship, lookups.Tables[0]);
            BindLookup(cmbCountry, lookups.Tables[0].Copy());
            BindLookup(cmbInstitutionType, lookups.Tables[1]);
            BindLookup(cmbLanguage, lookups.Tables[2]);
            BindLookup(cmbEducationType, lookups.Tables[3]);
            BindLookup(cmbEduDocType, lookups.Tables[4]);
        }

        private static void BindLookup(ComboBox combo, DataTable table)
        {
            combo.DisplayMember = "Название";
            combo.ValueMember = "ID";
            combo.DataSource = table;
            combo.SelectedIndex = -1;
        }

        private void LoadEducationDocument(int studentId, SqlConnection? sharedConnection = null)
        {
            using var ownConnection = sharedConnection is null ? new SqlConnection(DbConfig.ConnectionString) : null;
            using var command = new SqlCommand(
                "SELECT TOP 1 * FROM ДокументыОбОбразовании WHERE СтудентId = @id ORDER BY ID",
                sharedConnection ?? ownConnection);
            command.Parameters.AddWithValue("@id", studentId);

            ownConnection?.Open();
            using var reader = command.ExecuteReader();
            if (!reader.Read())
            {
                _educationDocumentId = null;
                return;
            }

            _educationDocumentId = (int)reader["ID"];

            txtInstitution.Text = reader["Учреждение"].ToString();

            if (reader["ТипУчебногоЗаведенияId"] != DBNull.Value)
                cmbInstitutionType.SelectedValue = (int)reader["ТипУчебногоЗаведенияId"];

            if (reader["СтранаId"] != DBNull.Value)
                cmbCountry.SelectedValue = (int)reader["СтранаId"];

            if (reader["ЯзыкId"] != DBNull.Value)
                cmbLanguage.SelectedValue = (int)reader["ЯзыкId"];

            if (reader["ВидОбразованияId"] != DBNull.Value)
                cmbEducationType.SelectedValue = (int)reader["ВидОбразованияId"];

            if (reader["ВидДокументаId"] != DBNull.Value)
                cmbEduDocType.SelectedValue = (int)reader["ВидДокументаId"];

            txtSeries.Text = reader["Серия"].ToString();
            txtNumber.Text = reader["Номер"].ToString();

            if (reader["ДатаВыдачи"] != DBNull.Value)
                dtpIssueDate.Value = (DateTime)reader["ДатаВыдачи"];
        }

        private int? SaveEducationDocument(int studentId, SqlConnection connection, SqlTransaction transaction)
        {
            SqlCommand command;

            if (_educationDocumentId.HasValue)
            {
                command = new SqlCommand(@"
                    UPDATE ДокументыОбОбразовании SET
                        Учреждение = @institution,
                        ТипУчебногоЗаведенияId = @institutionTypeId,
                        СтранаId = @countryId,
                        ЯзыкId = @languageId,
                        ВидОбразованияId = @educationTypeId,
                        ВидДокументаId = @docTypeId,
                        Серия = @series,
                        Номер = @number,
                        ДатаВыдачи = @issueDate,
                        Статус = 3
                    WHERE ID = @id", connection, transaction);
                command.Parameters.AddWithValue("@id", _educationDocumentId.Value);
            }
            else
            {
                command = new SqlCommand(@"
                    INSERT INTO ДокументыОбОбразовании
                        (СтудентId, Учреждение, ТипУчебногоЗаведенияId, СтранаId, ЯзыкId, ВидОбразованияId, ВидДокументаId, Серия, Номер, ДатаВыдачи, Статус)
                    OUTPUT INSERTED.ID
                    VALUES
                        (@studentId, @institution, @institutionTypeId, @countryId, @languageId, @educationTypeId, @docTypeId, @series, @number, @issueDate, 3)", connection, transaction);
                command.Parameters.AddWithValue("@studentId", studentId);
            }

            command.Parameters.AddWithValue("@institution", string.IsNullOrWhiteSpace(txtInstitution.Text) ? (object)DBNull.Value : txtInstitution.Text.Trim());
            command.Parameters.AddWithValue("@institutionTypeId", (object?)cmbInstitutionType.SelectedValue ?? DBNull.Value);
            command.Parameters.AddWithValue("@countryId", (object?)cmbCountry.SelectedValue ?? DBNull.Value);
            command.Parameters.AddWithValue("@languageId", (object?)cmbLanguage.SelectedValue ?? DBNull.Value);
            command.Parameters.AddWithValue("@educationTypeId", (object?)cmbEducationType.SelectedValue ?? DBNull.Value);
            command.Parameters.AddWithValue("@docTypeId", (object?)cmbEduDocType.SelectedValue ?? DBNull.Value);
            command.Parameters.AddWithValue("@series", string.IsNullOrWhiteSpace(txtSeries.Text) ? (object)DBNull.Value : txtSeries.Text.Trim());
            command.Parameters.AddWithValue("@number", string.IsNullOrWhiteSpace(txtNumber.Text) ? (object)DBNull.Value : txtNumber.Text.Trim());
            command.Parameters.AddWithValue("@issueDate", dtpIssueDate.Value.Date);

            using (command)
            {
                if (_educationDocumentId.HasValue)
                {
                    command.ExecuteNonQuery();
                    return _educationDocumentId;
                }
                return (int)command.ExecuteScalar()!;
            }
        }

        private void LoadStudent(int studentId, SqlConnection? sharedConnection = null)
        {
            using var ownConnection = sharedConnection is null ? new SqlConnection(DbConfig.ConnectionString) : null;
            using var command = new SqlCommand("SELECT * FROM Студенты WHERE ID = @id", sharedConnection ?? ownConnection);
            command.Parameters.AddWithValue("@id", studentId);

            ownConnection?.Open();
            using var reader = command.ExecuteReader();
            if (!reader.Read()) return;

            lblStudentName.Text = reader["Полное_имя"].ToString();
            txtSurname.Text = reader["Фамилия"].ToString();
            txtFirstName.Text = reader["Имя"].ToString();
            txtPatronymic.Text = reader["Отчество"].ToString();

            if (reader["ДатаРождения"] != DBNull.Value)
                dtpBirthDate.Value = (DateTime)reader["ДатаРождения"];

            if (reader["Пол"] != DBNull.Value)
                cmbGender.SelectedItem = reader["Пол"].ToString();

            if (reader["Снилс"] != DBNull.Value)
            {
                chkNoSnils.Checked = false;
                mskSnils.Text = reader["Снилс"].ToString();
            }
            else
            {
                chkNoSnils.Checked = true;
            }

            txtEmail.Text = reader["Email"].ToString();
            chkEmailConfirmed.Checked = (bool)reader["EmailПодтвержден"];

            if (reader["ГражданствоId"] != DBNull.Value)
                cmbCitizenship.SelectedValue = (int)reader["ГражданствоId"];

            txtCaseNumber.Text = reader["НомерДела"].ToString();
            txtPhone.Text = reader["Телефон"].ToString();
            txtBirthPlace.Text = reader["МестоРождения"].ToString();
            txtNotes.Text = reader["Заметки"].ToString();
            chkForeigner.Checked = (bool)reader["Иностранец"];

            txtRegion.Text = reader["Регион"].ToString();
            txtCity.Text = reader["Город"].ToString();
            txtStreet.Text = reader["Улица"].ToString();
            txtHouse.Text = reader["Дом"].ToString();
            txtLit.Text = reader["Литера"].ToString();
            txtApartment.Text = reader["Квартира"].ToString();
            chkKladr.Checked = (bool)reader["ВводАдресаЧерезКладр"];

            txtRegionFact.Text = reader["РегионФакт"].ToString();
            txtCityFact.Text = reader["ГородФакт"].ToString();
            txtStreetFact.Text = reader["УлицаФакт"].ToString();
            txtHouseFact.Text = reader["ДомФакт"].ToString();
            txtLitFact.Text = reader["ЛитераФакт"].ToString();
            txtApartmentFact.Text = reader["КвартираФакт"].ToString();
            chkKladrFact.Checked = (bool)reader["ВводАдресаЧерезКладрФакт"];

            chkAddressSame.Checked = (bool)reader["СовпадаетСПропиской"];
            grpAddressFact.Visible = !chkAddressSame.Checked;
        }

        private bool ValidateRequiredFields()
        {
            var missing = new List<string>();

            if (string.IsNullOrWhiteSpace(txtSurname.Text)) missing.Add("Фамилия");
            if (string.IsNullOrWhiteSpace(txtFirstName.Text)) missing.Add("Имя");
            if (string.IsNullOrWhiteSpace(txtPatronymic.Text)) missing.Add("Отчество");
            if (cmbGender.SelectedItem == null) missing.Add("Пол");
            if (!chkNoSnils.Checked && !mskSnils.MaskCompleted) missing.Add("СНИЛС");
            if (string.IsNullOrWhiteSpace(txtPhone.Text) || txtPhone.Text == "+") missing.Add("Телефон");
            if (string.IsNullOrWhiteSpace(txtBirthPlace.Text)) missing.Add("Место рождения");
            if (cmbCitizenship.SelectedValue == null) missing.Add("Гражданство");

            if (missing.Count > 0)
            {
                MessageBox.Show(this,
                    "Не заполнены обязательные поля:\n" + string.Join("\n", missing),
                    "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnSaveCard_Click(object sender, EventArgs e)
        {
            try
            {
                SaveCard();
            }
            catch (SqlException error)
            {
                string message = HasSavedStudent
                    ? "Не удалось завершить операцию с карточкой. Проверьте соединение."
                    : "Не удалось сохранить карточку. Проверьте соединение и выбранные справочники.";
                MessageBox.Show(this, $"{message}\nКод SQL — {error.Number}.",
                    "Карточка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void SaveCard()
        {
            if (!ValidateRequiredFields()) return;

            using var connection = new SqlConnection(DbConfig.ConnectionString);
            connection.Open();
            using var transaction = connection.BeginTransaction();

            SqlCommand command;

            if (_studentId.HasValue)
            {
                command = new SqlCommand(@"
                    UPDATE Студенты SET
                        Фамилия = @surname,
                        Имя = @firstName,
                        Отчество = @patronymic,
                        ДатаРождения = @birthDate,
                        Пол = @gender,
                        Снилс = @snils,
                        Email = @email,
                        EmailПодтвержден = @emailConfirmed,
                        ГражданствоId = @citizenshipId,
                        Телефон = @phone,
                        МестоРождения = @birthPlace,
                        Заметки = @notes,
                        Иностранец = @foreigner,
                        Регион = @region,
                        Город = @city,
                        Улица = @street,
                        Дом = @house,
                        Литера = @lit,
                        Квартира = @apartment,
                        ВводАдресаЧерезКладр = @viaKladr,
                        СовпадаетСПропиской = @addressSame,
                        РегионФакт = @regionFact,
                        ГородФакт = @cityFact,
                        УлицаФакт = @streetFact,
                        ДомФакт = @houseFact,
                        ЛитераФакт = @litFact,
                        КвартираФакт = @apartmentFact,
                        ВводАдресаЧерезКладрФакт = @viaKladrFact
                    WHERE ID = @id", connection, transaction);
                command.Parameters.AddWithValue("@id", _studentId.Value);
            }
            else
            {
                command = new SqlCommand(@"
                    INSERT INTO Студенты
                        (Фамилия, Имя, Отчество, ДатаРождения, Пол, Снилс, Email, EmailПодтвержден, ГражданствоId, Телефон, МестоРождения, Заметки, Иностранец,
                         Регион, Город, Улица, Дом, Литера, Квартира, ВводАдресаЧерезКладр, СовпадаетСПропиской,
                         РегионФакт, ГородФакт, УлицаФакт, ДомФакт, ЛитераФакт, КвартираФакт, ВводАдресаЧерезКладрФакт)
                    OUTPUT INSERTED.ID
                    VALUES
                        (@surname, @firstName, @patronymic, @birthDate, @gender, @snils, @email, @emailConfirmed, @citizenshipId, @phone, @birthPlace, @notes, @foreigner,
                         @region, @city, @street, @house, @lit, @apartment, @viaKladr, @addressSame,
                         @regionFact, @cityFact, @streetFact, @houseFact, @litFact, @apartmentFact, @viaKladrFact)", connection, transaction);
            }

            command.Parameters.AddWithValue("@surname", txtSurname.Text.Trim());
            command.Parameters.AddWithValue("@firstName", txtFirstName.Text.Trim());
            command.Parameters.AddWithValue("@patronymic", txtPatronymic.Text.Trim());
            command.Parameters.AddWithValue("@birthDate", dtpBirthDate.Value.Date);
            command.Parameters.AddWithValue("@gender", (object)cmbGender.SelectedItem ?? DBNull.Value);
            command.Parameters.AddWithValue("@snils", chkNoSnils.Checked ? (object)DBNull.Value : mskSnils.Text);
            command.Parameters.AddWithValue("@email", string.IsNullOrWhiteSpace(txtEmail.Text) ? (object)DBNull.Value : txtEmail.Text.Trim());
            command.Parameters.AddWithValue("@emailConfirmed", chkEmailConfirmed.Checked);
            command.Parameters.AddWithValue("@citizenshipId", (object)cmbCitizenship.SelectedValue ?? DBNull.Value);
            command.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());
            command.Parameters.AddWithValue("@birthPlace", txtBirthPlace.Text.Trim());
            command.Parameters.AddWithValue("@notes", string.IsNullOrWhiteSpace(txtNotes.Text) ? (object)DBNull.Value : txtNotes.Text.Trim());
            command.Parameters.AddWithValue("@foreigner", chkForeigner.Checked);
            command.Parameters.AddWithValue("@region", string.IsNullOrWhiteSpace(txtRegion.Text) ? (object)DBNull.Value : txtRegion.Text.Trim());
            command.Parameters.AddWithValue("@city", string.IsNullOrWhiteSpace(txtCity.Text) ? (object)DBNull.Value : txtCity.Text.Trim());
            command.Parameters.AddWithValue("@street", string.IsNullOrWhiteSpace(txtStreet.Text) ? (object)DBNull.Value : txtStreet.Text.Trim());
            command.Parameters.AddWithValue("@house", string.IsNullOrWhiteSpace(txtHouse.Text) ? (object)DBNull.Value : txtHouse.Text.Trim());
            command.Parameters.AddWithValue("@lit", string.IsNullOrWhiteSpace(txtLit.Text) ? (object)DBNull.Value : txtLit.Text.Trim());
            command.Parameters.AddWithValue("@apartment", string.IsNullOrWhiteSpace(txtApartment.Text) ? (object)DBNull.Value : txtApartment.Text.Trim());
            command.Parameters.AddWithValue("@viaKladr", chkKladr.Checked);
            command.Parameters.AddWithValue("@addressSame", chkAddressSame.Checked);
            command.Parameters.AddWithValue("@regionFact", string.IsNullOrWhiteSpace(txtRegionFact.Text) ? (object)DBNull.Value : txtRegionFact.Text.Trim());
            command.Parameters.AddWithValue("@cityFact", string.IsNullOrWhiteSpace(txtCityFact.Text) ? (object)DBNull.Value : txtCityFact.Text.Trim());
            command.Parameters.AddWithValue("@streetFact", string.IsNullOrWhiteSpace(txtStreetFact.Text) ? (object)DBNull.Value : txtStreetFact.Text.Trim());
            command.Parameters.AddWithValue("@houseFact", string.IsNullOrWhiteSpace(txtHouseFact.Text) ? (object)DBNull.Value : txtHouseFact.Text.Trim());
            command.Parameters.AddWithValue("@litFact", string.IsNullOrWhiteSpace(txtLitFact.Text) ? (object)DBNull.Value : txtLitFact.Text.Trim());
            command.Parameters.AddWithValue("@apartmentFact", string.IsNullOrWhiteSpace(txtApartmentFact.Text) ? (object)DBNull.Value : txtApartmentFact.Text.Trim());
            command.Parameters.AddWithValue("@viaKladrFact", chkKladrFact.Checked);

            int studentId;
            using (command)
            {
                if (_studentId is int existingId)
                {
                    if (command.ExecuteNonQuery() != 1)
                    {
                        transaction.Rollback();
                        MessageBox.Show(this, "Карточка больше недоступна.", Text);
                        return;
                    }
                    studentId = existingId;
                }
                else
                {
                    studentId = (int)command.ExecuteScalar()!;
                }
            }

            using var number = new SqlCommand(@"
                UPDATE dbo.[Студенты]
                SET [НомерДела] = N'ВШТЭ-' + CONVERT(nvarchar(10), ID)
                WHERE ID = @id AND NULLIF(LTRIM(RTRIM([НомерДела])), N'') IS NULL;", connection, transaction);
            number.Parameters.Add("@id", SqlDbType.Int).Value = studentId;
            number.ExecuteNonQuery();

            int? educationId = _educationDocumentId;
            if (!string.IsNullOrWhiteSpace(txtInstitution.Text))
                educationId = SaveEducationDocument(studentId, connection, transaction);

            transaction.Commit();
            _studentId = studentId;
            _educationDocumentId = educationId;
            HasSavedStudent = true;
            LoadStudent(studentId, connection);
            LoadDocuments(connection);
        }

        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;
            if (char.IsDigit(e.KeyChar)) return;
            e.Handled = true;
        }

        private void txtPhone_Enter(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtPhone.Text))
            {
                txtPhone.Text = "+";
                txtPhone.SelectionStart = txtPhone.Text.Length;
            }
        }

        private void txtPhone_Leave(object sender, EventArgs e)
        {
            if (txtPhone.Text == "+")
            {
                txtPhone.Text = string.Empty;
            }
        }

        private void chkNoSnils_CheckedChanged(object sender, EventArgs e)
        {
            mskSnils.Enabled = !chkNoSnils.Checked;
            if (chkNoSnils.Checked)
            {
                mskSnils.Text = string.Empty;
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (e.Cancel || e.CloseReason != CloseReason.UserClosing || _studentId.HasValue || _loadFailed)
                return;

            e.Cancel = MessageBox.Show(this, "Карточка ещё не сохранена. Выйти без сохранения?",
                "Закрытие карточки", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes;
        }

        private void btnBackCard_Click(object sender, EventArgs e) => Close();
    }
}
