#if DEMO_VERIFICATION
using System.Drawing.Imaging;
using System.Reflection;
using Microsoft.Data.SqlClient;

namespace baza_uchet
{
    internal static class DemoVerification
    {
        public static int Run()
        {
            ApplicationConfiguration.Initialize();
            string output = Path.Combine(AppContext.BaseDirectory, "verification");
            Directory.CreateDirectory(output);
            var report = new List<string>();
            int? studentId = null;
            int? searchStudentId = null;
            int? searchCitizenshipId = null;
            try
            {
                using var connection = new SqlConnection(DbConfig.ConnectionString);
                connection.Open();
                Check(connection.Database == DbConfig.DemoDatabase, "Verification requires the demonstration database.");
                using var card = new formStudentCard();
                card.Show();
                Application.DoEvents();
                Check(Field<TextBox>(card, "txtCaseNumber").Text.Length == 0, "New card already has a case number.");
                Field<TextBox>(card, "txtSurname").Text = "Проверочный";
                Field<TextBox>(card, "txtFirstName").Text = "Абитуриент";
                Field<TextBox>(card, "txtPatronymic").Text = "Тестовый";
                Field<DateTimePicker>(card, "dtpBirthDate").Value = new DateTime(2008, 1, 15);
                Field<ComboBox>(card, "cmbGender").SelectedIndex = 0;
                Field<ComboBox>(card, "cmbCitizenship").SelectedIndex = 0;
                Field<CheckBox>(card, "chkNoSnils").Checked = true;
                Field<TextBox>(card, "txtPhone").Text = "+70000000000";
                Field<TextBox>(card, "txtBirthPlace").Text = "Демонстрация";
                Field<Button>(card, "btnSaveCard").PerformClick();
                Check(card.HasSavedStudent, "Saving a new student failed.");
                studentId = Field<int?>(card, "_studentId");
                string number = Field<TextBox>(card, "txtCaseNumber").Text;
                Check(number == $"ВШТЭ-{studentId}", "The case number was not generated.");
                Field<Button>(card, "btnSaveCard").PerformClick();
                Check(Field<TextBox>(card, "txtCaseNumber").Text == number, "The case number changed on a repeated save.");
                report.Add("New and repeated card saves retain the generated case number.");

                int directionsBeforeUpgrade;
                using (var legacyProfiles = new SqlCommand(@"
                    IF OBJECT_ID(N'dbo.Профили', N'U') IS NOT NULL
                        THROW 50300, N'The fresh schema still contains the removed dictionary.', 1;
                    CREATE TABLE dbo.[Профили]
                    (
                        ID int IDENTITY PRIMARY KEY,
                        [Название] nvarchar(200) NOT NULL,
                        [НаправлениеId] int NOT NULL REFERENCES dbo.[Программы обучения](ID)
                    );
                    INSERT INTO dbo.[Профили] ([Название], [НаправлениеId])
                        SELECT TOP (1) N'Профиль прежней версии', ID FROM dbo.[Программы обучения] ORDER BY ID;
                    SELECT COUNT(*) FROM dbo.[Программы обучения];", connection))
                    directionsBeforeUpgrade = (int)legacyProfiles.ExecuteScalar()!;
                using (var legacyColumn = new SqlCommand("ALTER TABLE dbo.[Студенты] ADD [ПрофильId] int NULL;", connection))
                    legacyColumn.ExecuteNonQuery();
                int legacyProfileId;
                using (var legacyReferences = new SqlCommand(@"
                    ALTER TABLE dbo.[Студенты] ADD CONSTRAINT [FK_Студент_Профиль]]архив]
                        FOREIGN KEY ([ПрофильId]) REFERENCES dbo.[Профили](ID);
                    UPDATE dbo.[Студенты] SET [ПрофильId] = (SELECT TOP (1) ID FROM dbo.[Профили] ORDER BY ID)
                        WHERE ID = @student;
                    CREATE TABLE dbo.[СвязиПрофиляДляПроверки]
                    (
                        ID int PRIMARY KEY,
                        [ПрофильId] int NOT NULL,
                        [Данные] nvarchar(100) NOT NULL,
                        CONSTRAINT [FK_Связь с профилем] FOREIGN KEY ([ПрофильId]) REFERENCES dbo.[Профили](ID)
                    );
                    INSERT INTO dbo.[СвязиПрофиляДляПроверки] (ID, [ПрофильId], [Данные])
                        SELECT TOP (1) 1, ID, N'Сохранить связанные данные' FROM dbo.[Профили] ORDER BY ID;
                    SELECT TOP (1) ID FROM dbo.[Профили] ORDER BY ID;", connection))
                {
                    legacyReferences.Parameters.AddWithValue("@student", studentId ?? throw new InvalidOperationException("The saved card has no ID."));
                    legacyProfileId = (int)legacyReferences.ExecuteScalar()!;
                }
                Check(DemoDatabase.PrepareFromCommandLine() == 0,
                    "Upgrading a legacy profile with incoming foreign keys failed. " +
                    File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "demo-setup.log")));
                Check(DemoDatabase.PrepareFromCommandLine() == 0, "Repeated profile removal must be safe.");
                using (var upgraded = new SqlCommand(@"
                    SELECT CASE WHEN OBJECT_ID(N'dbo.Профили', N'U') IS NULL THEN 1 ELSE 0 END,
                        (SELECT COUNT(*) FROM dbo.[Программы обучения]),
                        (SELECT COUNT(*) FROM dbo.[Студенты] WHERE ID = @student AND [ПрофильId] = @profile),
                        (SELECT COUNT(*) FROM dbo.[СвязиПрофиляДляПроверки]
                            WHERE ID = 1 AND [ПрофильId] = @profile AND [Данные] = N'Сохранить связанные данные'),
                        (SELECT COUNT(*) FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID(N'dbo.Студенты')
                            AND referenced_object_id = OBJECT_ID(N'dbo.Гражданство'));", connection))
                {
                    upgraded.Parameters.AddWithValue("@student", studentId ?? throw new InvalidOperationException("The saved card has no ID."));
                    upgraded.Parameters.AddWithValue("@profile", legacyProfileId);
                    using var reader = upgraded.ExecuteReader();
                    Check(reader.Read() && reader.GetInt32(0) == 1 && reader.GetInt32(1) == directionsBeforeUpgrade &&
                        reader.GetInt32(2) == 1 && reader.GetInt32(3) == 1 && reader.GetInt32(4) == 1,
                        "Removing the old dictionary must preserve referencing rows, stored values and unrelated foreign keys.");
                }
                using (var cleanup = new SqlCommand(@"
                    DROP TABLE dbo.[СвязиПрофиляДляПроверки];
                    ALTER TABLE dbo.[Студенты] DROP COLUMN [ПрофильId];", connection))
                    cleanup.ExecuteNonQuery();
                File.Delete(Path.Combine(AppContext.BaseDirectory, "demo-setup.log"));
                report.Add("Profile removal verified with two incoming foreign keys, escaped constraint names and repeated execution; referencing rows, stored IDs, directions and unrelated foreign keys are preserved.");

                Field<TabControl>(card, "tabControl1").SelectedTab = Field<TabPage>(card, "tabPage5");
                Capture(card, output, "education.png");
                int applicationId;
                using (var application = new formCourseApplication(studentId!.Value, null))
                {
                    application.Show();
                    Application.DoEvents();
                    Field<ComboBox>(application, "_direction").SelectedIndex = 0;
                    Capture(application, output, "application.png");
                    Check(Field<ComboBox>(application, "_basis").Width <= 190, "The basis field expanded.");
                    Field<TabControl>(application, "_tabs").SelectedTab = Field<TabPage>(application, "_contractPage");
                    var fields = Field<CourseContractFields>(application, "_contractFields");
                    Field<TextBox>(fields, "_number").Text = "Д-01";
                    Field<DateTimePicker>(fields, "_date").Checked = true;
                    Field<TextBox>(fields, "_tuitionAmount").Text = "12 345,67";
                    Field<CheckBox>(fields, "_concluded").Checked = true;
                    Capture(application, output, "contract.png");
                    Check(Field<TextBox>(fields, "_tuitionAmount").Width <= 180, "The tuition field expanded.");
                    Check(Field<DateTimePicker>(fields, "_date").Width <= 135, "The date field expanded.");
                    ((Button)application.AcceptButton!).PerformClick();
                    Check(application.DialogResult == DialogResult.OK, "Saving the application failed.");
                    application.Close();
                }
                using (var query = new SqlCommand(@"
                    SELECT з.ID, д.[Заключён], д.[СуммаОбучения] FROM dbo.[ЗаявкиНаКурсы] з
                    JOIN dbo.[ДоговорыНаКурсы] д ON д.[ЗаявкаId] = з.ID
                    WHERE з.[СтудентId] = @student;", connection))
                {
                    query.Parameters.AddWithValue("@student", studentId);
                    using var reader = query.ExecuteReader();
                    Check(reader.Read(), "The saved application has no contract.");
                    applicationId = reader.GetInt32(0);
                    Check(reader.GetBoolean(1) && reader.GetDecimal(2) == 12345.67m, "Contract values did not round-trip.");
                }
                using (var application = new formCourseApplication(studentId.Value, applicationId))
                {
                    application.Show();
                    Application.DoEvents();
                    var fields = Field<CourseContractFields>(application, "_contractFields");
                    Check(Field<CheckBox>(fields, "_concluded").Checked, "The contract checkbox did not reload.");
                    Field<CheckBox>(fields, "_concluded").Checked = false;
                    ((Button)application.AcceptButton!).PerformClick();
                    Check(application.DialogResult == DialogResult.OK, "Unchecking the contract failed.");
                    application.Close();
                }
                Field<TabControl>(card, "tabControl1").SelectedTab = Field<TabPage>(card, "tabPage4");
                Application.DoEvents();
                var applications = Field<DataGridView>(card, "_courseApplications");
                Check(applications.Rows.Count == 1 && applications.Rows[0].Cells["Contract"].Value is false,
                    "The application list does not reflect the saved checkbox.");
                report.Add("Contract amount and explicit concluded status round-trip through the forms and application list.");
                Capture(card, output, "applications.png");
                VerifyDemoApplicants(connection, studentId.Value, report);
                ReportVerification.Run(connection, studentId.Value, applicationId, output, report);
                VerifyApplicationDeletion(card, connection, studentId.Value, applicationId, output, report);
                using (var country = new SqlCommand(@"
                    INSERT INTO dbo.[Гражданство] ([Название])
                    OUTPUT INSERTED.ID VALUES (N'Гражданство для проверки поиска');", connection))
                    searchCitizenshipId = (int)country.ExecuteScalar()!;
                using (var fixture = new SqlCommand(@"
                    INSERT INTO dbo.[Студенты]
                        ([Фамилия], [Имя], [ДатаРождения], [Пол], [ГражданствоId], [Телефон], [МестоРождения], [НомерДела])
                    OUTPUT INSERTED.ID VALUES
                        (N'Поисковый', N'Павел', '20070516', N'М', @country, N'+7 (921) 123-45-67', N'Демонстрация', N'ПОИСК-7');",
                    connection))
                {
                    fixture.Parameters.AddWithValue("@country", searchCitizenshipId);
                    searchStudentId = (int)fixture.ExecuteScalar()!;
                }
                using (var main = new formMain())
                {
                    main.Show();
                    Application.DoEvents();
                    var grid = Field<DataGridView>(main, "dataGridView1");
                    Check(grid.Columns.Cast<DataGridViewColumn>().Where(column => column.Visible).First().DataPropertyName == "НомерДела",
                        "The case-number column is not first.");
                    Check(!grid.Columns.Cast<DataGridViewColumn>().Any(column => column.DataPropertyName == "Программа обучения"),
                        "The old programme column is still visible.");
                    int allRows = grid.Rows.Count;
                    var text = Field<TextBox>(main, "_searchText");
                    var citizenship = Field<ComboBox>(main, "_citizenshipFilter");
                    var search = Field<Button>(main, "_searchButton");
                    var clear = Field<Button>(main, "_clearButton");
                    text.Text = "абитуриент   проверочный";
                    search.PerformClick();
                    Check(grid.Rows.Count == 1 && grid.Rows[0].Cells["ID"].Value.Equals(studentId),
                        "Name search must support case-insensitive words in any order.");
                    text.Text = "+79211234567";
                    search.PerformClick();
                    Check(grid.Rows.Count == 1 && grid.Rows[0].Cells["ID"].Value.Equals(searchStudentId),
                        "Phone search must ignore stored formatting.");
                    text.Text = "+7 (921) 123-45-67";
                    search.PerformClick();
                    Check(grid.Rows.Count == 1 && grid.Rows[0].Cells["ID"].Value.Equals(searchStudentId),
                        "Formatted phone search failed.");
                    text.Text = number;
                    search.PerformClick();
                    Check(grid.Rows.Count == 1 && grid.Rows[0].Cells["ID"].Value.Equals(studentId),
                        "Case-number search failed.");
                    citizenship.SelectedValue = searchCitizenshipId;
                    search.PerformClick();
                    Check(grid.Rows.Count == 0, "Citizenship and text must be combined.");
                    text.Clear();
                    search.PerformClick();
                    Check(grid.Rows.Count == 1 && grid.Rows[0].Cells["ID"].Value.Equals(searchStudentId),
                        "Citizenship-only search failed.");
                    citizenship.SelectedIndex = 0;
                    foreach (string literal in new[] { "%", "_", "[", "'", "' OR 1=1--" })
                    {
                        text.Text = literal;
                        search.PerformClick();
                        Check(grid.Rows.Count == 0, "Search must treat SQL syntax and wildcards as literal input.");
                    }
                    clear.PerformClick();
                    Check(grid.Rows.Count == allRows && text.Text.Length == 0 && citizenship.SelectedValue is 0,
                        "Clear must reset both filters and restore the list.");
                    report.Add("Verified name, formatted phone, case number, citizenship, combined filters, literal input, and clear.");
                    Capture(main, output, "applicants.png");
                    main.Close();
                }
                report.Add("Applicant columns and compact field dimensions verified.");
                card.Close();
                foreach (Form dictionary in new Form[] { new formDepartments(), new formCitizenships(), new formLanguages(),
                    new formDocuments(), new formAdmissionYears(), new formDirections(),
                    new formCourseLookup(CourseLookup.Subjects), new formCourseLookup(CourseLookup.Estimates) })
                {
                    using (dictionary)
                    {
                        dictionary.Show();
                        Application.DoEvents();
                        Check(dictionary.Controls.Count > 0, "A dictionary failed to initialize.");
                        if (dictionary is formDepartments or formAdmissionYears)
                            Capture(dictionary, output, dictionary.GetType().Name + ".png");
                        dictionary.Close();
                    }
                }
                report.Add("All dictionary windows opened and closed successfully.");
                using (var entry = new formLookupEntry("Изменить запись", "Название", "ВШТЭ"))
                {
                    entry.Show();
                    Capture(entry, output, "dictionary-entry.png");
                    entry.Close();
                }
                using (var family = new formFamilyMember(studentId.Value, null))
                {
                    family.Show();
                    Application.DoEvents();
                    Capture(family, output, "relative.png");
                    family.Close();
                }
                using (var document = new formDocumentDetail(studentId.Value, null, null))
                {
                    document.Show();
                    Application.DoEvents();
                    Capture(document, output, "document.png");
                    document.Close();
                }
                File.WriteAllLines(Path.Combine(output, "result.txt"), report);
                return 0;
            }
            catch (Exception error)
            {
                report.Add(error.ToString());
                File.WriteAllLines(Path.Combine(output, "result.txt"), report);
                return 1;
            }
            finally
            {
                if (studentId.HasValue)
                {
                    using var connection = new SqlConnection(DbConfig.ConnectionString);
                    connection.Open();
                    using var command = new SqlCommand(@"
                        DELETE FROM dbo.[ДоговорыНаКурсы] WHERE [СтудентId] = @id;
                        DELETE б FROM dbo.[БаллыИспытаний] б
                            JOIN dbo.[ЗаявкиНаКурсы] з ON з.ID = б.[ЗаявкаId] WHERE з.[СтудентId] = @id;
                        DELETE FROM dbo.[ЗаявкиНаКурсы] WHERE [СтудентId] = @id;
                        DELETE FROM dbo.[Студенты] WHERE ID IN (@id, @searchStudent);
                        DELETE FROM dbo.[Гражданство] WHERE ID = @searchCountry;", connection);
                    command.Parameters.AddWithValue("@id", studentId.Value);
                    command.Parameters.AddWithValue("@searchStudent", (object?)searchStudentId ?? DBNull.Value);
                    command.Parameters.AddWithValue("@searchCountry", (object?)searchCitizenshipId ?? DBNull.Value);
                    command.ExecuteNonQuery();
                }
            }
        }

        private static void VerifyDemoApplicants(SqlConnection connection, int templateId, List<string> report)
        {
            using var resource = typeof(DemoVerification).Assembly.GetManifestResourceStream("DemoApplicants.sql")
                ?? throw new InvalidOperationException("Missing demonstration applicant script.");
            using var reader = new StreamReader(resource);
            string marker = "DEMO4-VERIFY-" + Guid.NewGuid().ToString("N") + "-";
            string script = reader.ReadToEnd().Replace("BazaUchetDev", DbConfig.DemoDatabase, StringComparison.Ordinal)
                .Replace("N'ВШТЭ-1'", "N'ВШТЭ-" + templateId + "'", StringComparison.Ordinal)
                .Replace("DEMO4-20261124-", marker, StringComparison.Ordinal);
            string notesPrefix = "Учебная запись " + marker;
            object? Scalar(string sql, int? person = null)
            {
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@template", templateId);
                command.Parameters.AddWithValue("@notes", notesPrefix + "%");
                command.Parameters.Add("@person", System.Data.SqlDbType.Int).Value = (object?)person ?? DBNull.Value;
                return command.ExecuteScalar();
            }
            void Run(string text)
            {
                foreach (string batch in System.Text.RegularExpressions.Regex.Split(text, @"(?im)^\s*GO\s*$"))
                    if (!string.IsNullOrWhiteSpace(batch))
                    {
                        using var command = new SqlCommand(batch, connection) { CommandTimeout = 60 };
                        command.ExecuteNonQuery();
                    }
            }
            string snapshotSql = "SELECT * FROM dbo.[Студенты] WHERE ID = @template FOR JSON PATH, WITHOUT_ARRAY_WRAPPER;";
            string before = Convert.ToString(Scalar(snapshotSql))!;
            try
            {
                bool rejected = false;
                try { Run(script.Replace("N'ВШТЭ-" + templateId + "'", "N'НЕСУЩЕСТВУЮЩЕЕ-ДЕЛО'", StringComparison.Ordinal)); }
                catch (SqlException error) when (error.Number == 50400) { rejected = true; }
                Check(rejected && Convert.ToInt32(Scalar("SELECT COUNT(*) FROM dbo.[Студенты] WHERE [Заметки] LIKE @notes;")) == 0,
                    "The demo script must reject an absent template without inserting records.");
                Run(script);
                var first = ReportData.LoadApplications(new()).Where(row =>
                    Convert.ToInt32(Scalar("SELECT COUNT(*) FROM dbo.[Студенты] WHERE ID = @person AND [Заметки] LIKE @notes;", row.StudentId)) == 1).ToList();
                Check(first.Count == 4 && first.Select(row => row.StudentId).Distinct().Count() == 4 &&
                    first.Select(row => row.Number).Distinct().Count() == 4, "The demo script must create four people with one unique application each.");
                Check(first.All(row => row.CaseNumber == "ВШТЭ-" + row.StudentId && row.Status == "Новая"),
                    "Demo applicants must use normal case numbers and application statuses.");
                string registrySql = "SELECT * FROM dbo.[НумерацияЗаявлений] ORDER BY [Год], [Аббревиатура] FOR JSON PATH;";
                string counters = Convert.ToString(Scalar(registrySql))!;
                Run(script);
                Check(Convert.ToInt32(Scalar("SELECT COUNT(*) FROM dbo.[Студенты] WHERE [Заметки] LIKE @notes;")) == 4 &&
                    Convert.ToInt32(Scalar(@"SELECT COUNT(*) FROM dbo.[ЗаявкиНаКурсы] з JOIN dbo.[Студенты] с
                        ON с.ID = з.[СтудентId] WHERE с.[Заметки] LIKE @notes;")) == 4 &&
                    Convert.ToString(Scalar(registrySql)) == counters, "Repeated seed execution must not duplicate people, applications or reserved numbers.");
                using (var transaction = connection.BeginTransaction())
                {
                    string next = (string)typeof(formCourseApplication).GetMethod("ReserveApplicationNumber",
                        BindingFlags.NonPublic | BindingFlags.Static)!.Invoke(null, new object[] { connection, transaction, first[0].DirectionId })!;
                    Check(!first.Any(row => row.Number == next) && next.StartsWith("ВШТЭ-"),
                        "The next application number generated by the programme must remain available.");
                    transaction.Rollback();
                }
                Check(Convert.ToString(Scalar(snapshotSql)) == before, "The source applicant must remain unchanged.");
                report.Add("Four-person seed script verified on SQL Server: template lookup, four unique cases and applications, repeat protection, numbering compatibility and source preservation.");
            }
            finally
            {
                using var cleanup = new SqlCommand(@"
                    DELETE д FROM dbo.[ДоговорыНаКурсы] д JOIN dbo.[Студенты] с ON с.ID = д.[СтудентId] WHERE с.[Заметки] LIKE @notes;
                    DELETE б FROM dbo.[БаллыИспытаний] б JOIN dbo.[ЗаявкиНаКурсы] з ON з.ID = б.[ЗаявкаId]
                        JOIN dbo.[Студенты] с ON с.ID = з.[СтудентId] WHERE с.[Заметки] LIKE @notes;
                    DELETE з FROM dbo.[ЗаявкиНаКурсы] з JOIN dbo.[Студенты] с ON с.ID = з.[СтудентId] WHERE с.[Заметки] LIKE @notes;
                    DELETE FROM dbo.[Студенты] WHERE [Заметки] LIKE @notes;", connection);
                cleanup.Parameters.AddWithValue("@notes", notesPrefix + "%");
                cleanup.ExecuteNonQuery();
            }
        }

        private static void VerifyApplicationDeletion(formStudentCard card, SqlConnection connection, int studentId,
            int applicationId, string output, List<string> report)
        {
            int Scalar(string sql)
            {
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@student", studentId);
                command.Parameters.AddWithValue("@application", applicationId);
                return Convert.ToInt32(command.ExecuteScalar());
            }
            void Reload() => typeof(formStudentCard).GetMethod("LoadCourseApplications",
                BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(card, new object?[] { null });

            var grid = Field<DataGridView>(card, "_courseApplications");
            var delete = Field<Button>(card, "_deleteCourseApplication");
            int directionId = Scalar("SELECT [НаправлениеId] FROM dbo.[ЗаявкиНаКурсы] WHERE ID = @application;");
            Scalar(@"
                INSERT INTO dbo.[БаллыИспытаний] ([ЗаявкаId], [НаправлениеId], [ПредметId], [Балл])
                    SELECT з.ID, з.[НаправлениеId], п.[ПредметId], 75
                    FROM dbo.[ЗаявкиНаКурсы] з
                    JOIN dbo.[ПредметыНаправлений] п ON п.[НаправлениеId] = з.[НаправлениеId]
                    WHERE з.ID = @application;
                UPDATE dbo.[ДоговорыНаКурсы] SET [Заключён] = 1 WHERE [ЗаявкаId] = @application;
                SELECT 1;");
            int scoreCount = Scalar("SELECT COUNT(*) FROM dbo.[БаллыИспытаний] WHERE [ЗаявкаId] = @application;");
            Check(scoreCount > 0, "Application deletion requires a fixture with saved exam marks.");
            bool HasApplicationAndDetails() =>
                Scalar("SELECT COUNT(*) FROM dbo.[ЗаявкиНаКурсы] WHERE ID = @application AND [СтудентId] = @student;") == 1 &&
                Scalar("SELECT COUNT(*) FROM dbo.[ДоговорыНаКурсы] WHERE [ЗаявкаId] = @application AND [Заключён] = 1;") == 1 &&
                Scalar("SELECT COUNT(*) FROM dbo.[БаллыИспытаний] WHERE [ЗаявкаId] = @application;") == scoreCount;
            Check(!formStudentCard.DeleteStoredCourseApplication(int.MaxValue, applicationId) && HasApplicationAndDetails(),
                "An application cannot be deleted through another applicant's card.");
            int otherApplication = Scalar(@"
                INSERT INTO dbo.[ЗаявкиНаКурсы] ([СтудентId], [НаправлениеId], [НомерРегистрации], [Внебюджет])
                    OUTPUT INSERTED.ID
                    SELECT @student, [НаправлениеId], N'ПРОВЕРКА-УДАЛЕНИЯ-ОСТАВИТЬ', 0
                    FROM dbo.[ЗаявкиНаКурсы] WHERE ID = @application;");
            try
            {
                Scalar(@"
                    CREATE TABLE dbo.[СвязиЗаявленияДляПроверки]
                    (
                        [ЗаявкаId] int NOT NULL REFERENCES dbo.[ЗаявкиНаКурсы](ID)
                    );
                    INSERT INTO dbo.[СвязиЗаявленияДляПроверки] VALUES (@application);
                    SELECT 1;");
                try
                {
                    bool blocked = false;
                    try { formStudentCard.DeleteStoredCourseApplication(studentId, applicationId); }
                    catch (SqlException error) when (error.Number == 547) { blocked = true; }
                    Check(blocked && HasApplicationAndDetails(),
                        "A blocked application deletion must roll back its contract and marks.");
                }
                finally { Scalar("DROP TABLE dbo.[СвязиЗаявленияДляПроверки]; SELECT 1;"); }

                Reload();
                Application.DoEvents();
                Check(delete.Enabled, "The selected application must enable deletion.");
                Check(formStudentCard.DeleteStoredCourseApplication(studentId, applicationId), "Application deletion failed.");
                Check(Scalar("SELECT COUNT(*) FROM dbo.[ЗаявкиНаКурсы] WHERE ID = @application;") == 0 &&
                    Scalar("SELECT COUNT(*) FROM dbo.[ДоговорыНаКурсы] WHERE [ЗаявкаId] = @application;") == 0 &&
                    Scalar("SELECT COUNT(*) FROM dbo.[БаллыИспытаний] WHERE [ЗаявкаId] = @application;") == 0,
                    "Deleting an application must physically remove it, its contract and its marks.");
                Check(Scalar("SELECT COUNT(*) FROM dbo.[Студенты] WHERE ID = @student;") == 1 &&
                    ReportData.LoadDirections().Any(direction => direction.Id == directionId),
                    "Deleting an application must preserve its applicant and direction.");
                Check(!formStudentCard.DeleteStoredCourseApplication(studentId, applicationId), "Repeated deletion must be harmless.");
                Check(ReportData.LoadApplications(new()).All(row => row.ApplicationId != applicationId),
                    "A deleted application must disappear from reports.");
                Reload();
                Application.DoEvents();
                Check(grid.Rows.Count == 1 && grid.Rows[0].Cells["ID"].Value is int remaining && remaining == otherApplication,
                    "The applicant's other application must remain in the reloaded card.");
                Check(formStudentCard.DeleteStoredCourseApplication(studentId, otherApplication),
                    "An application without a contract or marks must also be deletable.");
                Reload();
                Application.DoEvents();
                Check(grid.Rows.Count == 0 && !delete.Enabled && !Field<Button>(card, "_editCourseApplication").Enabled &&
                    !Field<Button>(card, "_printCourseContract").Enabled && !Field<Button>(card, "_saveExamScores").Enabled &&
                    Field<DataGridView>(card, "_examScores").Rows.Count == 0,
                    "Deleting the last application must clear exam marks and disable record actions.");
                Capture(card, output, "applications-after-deletion.png");
                report.Add("Application deletion verified: physical removal of the selected application, signed contract and marks; wrong-owner protection, rollback on foreign-key failure, other application preservation, repeated deletion and empty-card refresh.");
            }
            finally { formStudentCard.DeleteStoredCourseApplication(studentId, otherApplication); }
        }

        private static T Field<T>(object instance, string name) =>
            (T)(instance.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)?.GetValue(instance)
                ?? throw new InvalidOperationException($"Field {name} is missing."));

        private static void Capture(Form form, string folder, string filename)
        {
            Application.DoEvents();
            using var bitmap = new Bitmap(form.Width, form.Height);
            form.DrawToBitmap(bitmap, new Rectangle(Point.Empty, bitmap.Size));
            bitmap.Save(Path.Combine(folder, filename), ImageFormat.Png);
        }

        private static void Check(bool success, string message)
        {
            if (!success)
                throw new InvalidOperationException(message);
        }
    }
}
#endif
