#if DEMO_VERIFICATION
using System.Data;
using System.Drawing.Imaging;
using System.Reflection;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace baza_uchet
{
    internal static class DemoSeedVerification
    {
        public static void Run(string output, List<string> log)
        {
            string original = DbConfig.ConnectionString;
            string database = "BazaUchetSeedVerification_" + Guid.NewGuid().ToString("N");
            var builder = new SqlConnectionStringBuilder(original) { InitialCatalog = "master" };
            using var master = new SqlConnection(builder.ConnectionString);
            master.Open();
            using (var create = new SqlCommand($"CREATE DATABASE [{database}] COLLATE Cyrillic_General_100_CI_AS", master))
                create.ExecuteNonQuery();
            try
            {
                builder.InitialCatalog = database;
                using var connection = new SqlConnection(builder.ConnectionString);
                connection.Open();
                void RunSql(string sql)
                {
                    foreach (string batch in Regex.Split(sql, @"(?im)^\s*GO\s*$"))
                        if (!string.IsNullOrWhiteSpace(batch))
                        {
                            using var command = new SqlCommand(batch, connection) { CommandTimeout = 60 };
                            command.ExecuteNonQuery();
                        }
                }
                object? Scalar(string sql)
                {
                    using var command = new SqlCommand(sql, connection);
                    return command.ExecuteScalar();
                }
                string ReadResource(string name)
                {
                    using var stream = typeof(DemoSeedVerification).Assembly.GetManifestResourceStream(name)
                        ?? throw new InvalidOperationException("Missing verification resource " + name);
                    using var reader = new StreamReader(stream);
                    return reader.ReadToEnd().Replace("BazaUchetDev", database, StringComparison.Ordinal);
                }
                string Protected() => (string)Scalar(@"SELECT с.ID, с.[Фамилия], с.[Имя], с.[Отчество], с.[ДатаРождения], с.[Телефон], с.Email,
                    (SELECT б.* FROM dbo.[БаллыИспытаний] б JOIN dbo.[ЗаявкиНаКурсы] з ON з.ID = б.[ЗаявкаId]
                        WHERE з.[СтудентId] = с.ID ORDER BY б.[ПредметId] FOR JSON PATH) AS Marks
                    FROM dbo.[Студенты] с WHERE с.[НомерДела] IN (N'ВШТЭ-1', N'ВШТЭ-2', N'ВШТЭ-3') ORDER BY с.ID FOR JSON PATH")!;
                string Snapshot() => string.Join("\n", new[] { "Студенты", "СемьяСтудента", "ДокументыЛичности", "ДокументыОбОбразовании", "ЗаявкиНаКурсы", "ДоговорыНаКурсы", "БаллыИспытаний", "НумерацияЗаявлений" }
                    .Select(table => (string)Scalar($"SELECT * FROM dbo.[{table}] ORDER BY " +
                        (table == "БаллыИспытаний" ? "[ЗаявкаId], [ПредметId]" : table == "НумерацияЗаявлений" ? "[Год], [Аббревиатура]" : "1") + " FOR JSON PATH")!));

                RunSql(ReadResource("BazaUchetDev.sql"));
                RunSql(FixtureSql);
                string before = Protected();
                string seed = ReadResource("FinalizeDemo.sql");
                RunSql(ReadResource("BazaUchetDev.sql") + "\nGO\n" + seed);
                Check(Protected() == before, "The first three applicants' names, birth dates, contacts and entered marks changed.");
                Check((int)Scalar("SELECT COUNT(*) FROM dbo.[Студенты]")! == 5 &&
                    (int)Scalar("SELECT COUNT(*) FROM dbo.[ЗаявкиНаКурсы]")! == 5 &&
                    (int)Scalar("SELECT COUNT(*) FROM dbo.[ДокументыЛичности]")! == 5 &&
                    (int)Scalar("SELECT COUNT(*) FROM dbo.[ДокументыОбОбразовании]")! == 5 &&
                    (int)Scalar("SELECT COUNT(*) FROM dbo.[СемьяСтудента]")! == 3 &&
                    (int)Scalar("SELECT COUNT(*) FROM dbo.[ДоговорыНаКурсы]")! == 4,
                    "The finalized fixture has duplicate or missing cards, applications, documents, relatives or contracts.");
                string first = Snapshot();
                RunSql(ReadResource("BazaUchetDev.sql") + "\nGO\n" + seed);
                Check(Snapshot() == first, "Repeated finalization changed data or consumed new registration numbers.");
                RunSql("UPDATE dbo.[Студенты] SET [Заметки] = N'Обычная карточка' WHERE [НомерДела] = N'ВШТЭ-1'");
                string refused = Snapshot();
                bool rejected = false;
                try { RunSql(seed); } catch (SqlException error) when (error.Number == 50501) { rejected = true; }
                Check(rejected && Snapshot() == refused, "Non-demonstration cards must be rejected without modifying other data.");
                RunSql("UPDATE dbo.[Студенты] SET [Заметки] = N'Учебная запись №1. Демонстрационные документы и реквизиты вымышлены.' WHERE [НомерДела] = N'ВШТЭ-1'");
                Check(Snapshot() == first, "The negative-fixture cleanup failed.");
                RunSql("UPDATE dbo.[КладрУлицы] SET [Название] = N'Нет нужной улицы' WHERE [Название] = N'пр-кт Науки'");
                bool addressRejected = false;
                try { RunSql(seed); } catch (SqlException error) when (error.Number == 50506) { addressRejected = true; }
                Check(addressRejected && Snapshot() == first, "Missing address data must roll back the entire finalization.");
                RunSql("UPDATE dbo.[КладрУлицы] SET [Название] = N'пр-кт Науки' WHERE [Название] = N'Нет нужной улицы'");

                typeof(DbConfig).GetProperty(nameof(DbConfig.ConnectionString))!.SetValue(null, builder.ConnectionString);
                var rows = ReportData.LoadApplications(new());
                Check(rows.Count == 5 && rows.Count(row => !row.Paid) == 1 && rows.Single(row => !row.Paid).CaseNumber == "ВШТЭ-2",
                    "There must be exactly one budget applicant.");
                var economics = rows.Where(row => row.CaseNumber is "ВШТЭ-1" or "ВШТЭ-5").ToList();
                var rank = ReportData.Rank(economics);
                Check(economics.Select(row => row.DirectionId).Distinct().Count() == 1 &&
                    rank[0].Applicant.CaseNumber == "ВШТЭ-5" && rank[0].Place == 1 && rank[0].Applicant.Total == 268 &&
                    rank[1].Applicant.CaseNumber == "ВШТЭ-1" && rank[1].Place == 2 && rank[1].Applicant.Total == 256,
                    "The two economics applicants must produce a meaningful per-direction rating.");
                foreach (var (number, payer) in new[] { (1, 1), (3, 0), (4, 2), (5, 1) })
                {
                    var row = rows.Single(row => row.CaseNumber == "ВШТЭ-" + number);
                    DataRow contract = ReportData.LoadContract(row.StudentId, row.ApplicationId).Rows[0];
                    Check((byte)contract["ТипЗаказчика"] == payer && (bool)contract["Заключён"] && (decimal)contract["СуммаОбучения"] > 0,
                        "Contract payer, signature or tuition amount is incorrect.");
                    Check((DateTime)contract["Дата"] >= row.Date.Date, "A contract predates its application.");
                    var report = new ReportDocument(ApplicantReports.Contract(row.StudentId, row.ApplicationId));
                    using var image = report.RenderPage(0);
                    image.Save(Path.Combine(output, "finalized-contract-" + number + ".png"), ImageFormat.Png);
                }
                Check((int)Scalar(@"SELECT COUNT(*) FROM dbo.[ДокументыЛичности] д JOIN dbo.[Студенты] с ON с.ID = д.[СтудентId]
                    WHERE с.[НомерДела] IN (N'ВШТЭ-3', N'ВШТЭ-5') AND д.[ВидДокументаId] =
                        (SELECT ID FROM dbo.[ВидыДокументов] WHERE [Название] = N'Паспорт иностранного гражданина')")! == 2,
                    "Foreign applicants must have an appropriate identity document kind.");
                foreach (int number in new[] { 4, 5 })
                {
                    var row = rows.Single(row => row.CaseNumber == "ВШТЭ-" + number);
                    using (var card = new formStudentCard(row.StudentId))
                    {
                        card.Show();
                    Application.DoEvents();
                        Field<TabControl>(card, "tabControl1").SelectedTab = Field<TabPage>(card, "tabPage4");
                        Capture(card, output, "finalized-card-" + number + ".png");
                        card.Close();
                    }
                    using var application = new formCourseApplication(row.StudentId, row.ApplicationId);
                    application.Show();
                    Application.DoEvents();
                    Field<TabControl>(application, "_tabs").SelectedTab = Field<TabPage>(application, "_contractPage");
                    var fields = Field<CourseContractFields>(application, "_contractFields");
                    Check((int)fields.ReadValues().Payer == (number == 4 ? 2 : 1), "The completed contract did not reload into the editor for case " + number + ": payer=" + fields.ReadValues().Payer);
                    Capture(application, output, "finalized-editor-" + number + ".png");
                    ((Button)application.AcceptButton!).PerformClick();
                    Check(application.DialogResult == DialogResult.OK, "The finalized application could not be saved through the program.");
                    application.Close();
                }
                VerifyRenumbering(connection, rows[0].StudentId, log);
                log.Add("Finalization verified on an isolated SQL Server database with de-identified source relationships: five cases, one budget, all payer types, legal entity, foreign documents, KLADR membership, shared-direction ranking, preservation of first-three identities and marks, exact repeatability, rollback on non-demo cards and missing streets, contract printing and UI reopening/saving of cases 4 and 5.");
            }
            finally
            {
                typeof(DbConfig).GetProperty(nameof(DbConfig.ConnectionString))!.SetValue(null, original);
                SqlConnection.ClearAllPools();
                using var drop = new SqlCommand($"ALTER DATABASE [{database}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{database}];", master);
                drop.ExecuteNonQuery();
            }
        }

        private static void VerifyRenumbering(SqlConnection connection, int student, List<string> log)
        {
            int applicationId;
            using (var create = new formCourseApplication(student, null))
            {
                create.Show();
                    Application.DoEvents();
                Field<ComboBox>(create, "_direction").SelectedIndex = 0;
                Field<ComboBox>(create, "_basis").SelectedIndex = 0;
                ((Button)create.AcceptButton!).PerformClick();
                Check(create.DialogResult == DialogResult.OK, "Creating a numbering fixture failed.");
            }
            using (var query = new SqlCommand("SELECT MAX(ID) FROM dbo.[ЗаявкиНаКурсы] WHERE [СтудентId] = @id", connection))
            {
                query.Parameters.AddWithValue("@id", student);
                applicationId = (int)query.ExecuteScalar()!;
            }
            try
            {
                ApplicantReportRow Read() => ReportData.LoadApplications(new()).Single(row => row.ApplicationId == applicationId);
                var original = Read();
                using (var edit = new formCourseApplication(student, applicationId))
                {
                    edit.Show();
                    Application.DoEvents();
                    var directions = Field<ComboBox>(edit, "_direction");
                    directions.SelectedIndex = (directions.SelectedIndex + 1) % directions.Items.Count;
                    ((Button)edit.AcceptButton!).PerformClick();
                    Check(edit.DialogResult == DialogResult.OK, "Changing the application direction failed.");
                }
                var changed = Read();
                Check(original.DirectionId != changed.DirectionId && original.Number != changed.Number,
                    "A changed direction must generate a new application number.");
                using var code = new SqlCommand("SELECT [Аббревиатура] FROM dbo.[Программы обучения] WHERE ID = @id", connection);
                code.Parameters.AddWithValue("@id", changed.DirectionId);
                string prefix = "ВШТЭ-" + changed.Year + "-" + (string)code.ExecuteScalar()! + "-";
                Check(changed.Number.StartsWith(prefix, StringComparison.Ordinal), "The new number uses another direction's abbreviation.");
                using (var same = new formCourseApplication(student, applicationId))
                {
                    same.Show();
                    Application.DoEvents();
                    ((Button)same.AcceptButton!).PerformClick();
                    Check(same.DialogResult == DialogResult.OK, "Saving an unchanged direction failed.");
                }
                Check(Read().Number == changed.Number, "An unchanged direction must keep its existing application number.");
                log.Add("Application renumbering verified through create/edit/save: changed direction gets its own abbreviation; unchanged direction retains the number.");
            }
            finally { formStudentCard.DeleteStoredCourseApplication(student, applicationId); }
        }

        private static T Field<T>(object instance, string name) =>
            (T)instance.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(instance)!;
        private static void Check(bool success, string message)
        {
            if (!success) throw new InvalidOperationException(message);
        }
        private static void Capture(Form form, string output, string filename)
        {
            Application.DoEvents();
            using var image = new Bitmap(form.Width, form.Height);
            form.DrawToBitmap(image, new Rectangle(Point.Empty, image.Size));
            image.Save(Path.Combine(output, filename), ImageFormat.Png);
        }

        private const string FixtureSql = """
            -- A de-identified fixture reproduces the exported relationships and input errors.
            DELETE FROM dbo.[ПредметыНаправлений]; DELETE FROM dbo.[Программы обучения]; DELETE FROM dbo.[Предметы];
            DELETE FROM dbo.[Сметы]; DELETE FROM dbo.[Подразделения]; DELETE FROM dbo.[ГодыНабора];
            DELETE FROM dbo.[ВидыДокументов]; DELETE FROM dbo.[ТипДокументов]; DELETE FROM dbo.[Гражданство];
            DELETE FROM dbo.[ЯзыкиИзучения]; DELETE FROM dbo.[ТипыУчебныхЗаведений]; DELETE FROM dbo.[ВидыОбразования];
            SET IDENTITY_INSERT dbo.[Подразделения] ON;
            INSERT dbo.[Подразделения] ([ID], [Название]) VALUES (1, N'ВШТЭ');
            SET IDENTITY_INSERT dbo.[Подразделения] OFF;
            SET IDENTITY_INSERT dbo.[ГодыНабора] ON;
            INSERT dbo.[ГодыНабора] ([ID], [Год], [Активен]) VALUES (1, 2026, 1);
            SET IDENTITY_INSERT dbo.[ГодыНабора] OFF;
            SET IDENTITY_INSERT dbo.[Гражданство] ON;
            INSERT dbo.[Гражданство] ([ID], [Название]) VALUES (1, N'Российская Федерация');
            INSERT dbo.[Гражданство] ([ID], [Название]) VALUES (2, N'Беларусь');
            INSERT dbo.[Гражданство] ([ID], [Название]) VALUES (3, N'Казахстан');
            INSERT dbo.[Гражданство] ([ID], [Название]) VALUES (4, N'Узбекистан');
            INSERT dbo.[Гражданство] ([ID], [Название]) VALUES (5, N'Кыргызстан');
            INSERT dbo.[Гражданство] ([ID], [Название]) VALUES (6, N'Таджикистан');
            INSERT dbo.[Гражданство] ([ID], [Название]) VALUES (7, N'Туркменистан');
            INSERT dbo.[Гражданство] ([ID], [Название]) VALUES (8, N'Армения');
            INSERT dbo.[Гражданство] ([ID], [Название]) VALUES (9, N'Азербайджан');
            INSERT dbo.[Гражданство] ([ID], [Название]) VALUES (10, N'Грузия');
            INSERT dbo.[Гражданство] ([ID], [Название]) VALUES (11, N'Молдова');
            INSERT dbo.[Гражданство] ([ID], [Название]) VALUES (12, N'Украина');
            INSERT dbo.[Гражданство] ([ID], [Название]) VALUES (13, N'Китай');
            INSERT dbo.[Гражданство] ([ID], [Название]) VALUES (14, N'Индия');
            INSERT dbo.[Гражданство] ([ID], [Название]) VALUES (15, N'Вьетнам');
            INSERT dbo.[Гражданство] ([ID], [Название]) VALUES (16, N'Монголия');
            INSERT dbo.[Гражданство] ([ID], [Название]) VALUES (17, N'Турция');
            INSERT dbo.[Гражданство] ([ID], [Название]) VALUES (18, N'Иран');
            INSERT dbo.[Гражданство] ([ID], [Название]) VALUES (19, N'Германия');
            INSERT dbo.[Гражданство] ([ID], [Название]) VALUES (20, N'Сербия');
            SET IDENTITY_INSERT dbo.[Гражданство] OFF;
            SET IDENTITY_INSERT dbo.[ЯзыкиИзучения] ON;
            INSERT dbo.[ЯзыкиИзучения] ([ID], [Название]) VALUES (1, N'Английский');
            SET IDENTITY_INSERT dbo.[ЯзыкиИзучения] OFF;
            SET IDENTITY_INSERT dbo.[ТипыУчебныхЗаведений] ON;
            INSERT dbo.[ТипыУчебныхЗаведений] ([ID], [Название]) VALUES (1, N'Школа');
            INSERT dbo.[ТипыУчебныхЗаведений] ([ID], [Название]) VALUES (2, N'Колледж');
            SET IDENTITY_INSERT dbo.[ТипыУчебныхЗаведений] OFF;
            SET IDENTITY_INSERT dbo.[ВидыОбразования] ON;
            INSERT dbo.[ВидыОбразования] ([ID], [Название]) VALUES (1, N'Среднее общее');
            INSERT dbo.[ВидыОбразования] ([ID], [Название]) VALUES (2, N'Среднее профессиональное');
            SET IDENTITY_INSERT dbo.[ВидыОбразования] OFF;
            INSERT dbo.[ТипДокументов] ([ID], [Название]) VALUES (1, N'Документы, удостоверяющие личность');
            INSERT dbo.[ТипДокументов] ([ID], [Название]) VALUES (2, N'Документы об образовании');
            INSERT dbo.[ТипДокументов] ([ID], [Название]) VALUES (3, N'Документы абитуриента');
            SET IDENTITY_INSERT dbo.[ВидыДокументов] ON;
            INSERT dbo.[ВидыДокументов] ([ID], [Название], [ТипДокументаId]) VALUES (1, N'Паспорт', 1);
            INSERT dbo.[ВидыДокументов] ([ID], [Название], [ТипДокументаId]) VALUES (2, N'Аттестат', 2);
            INSERT dbo.[ВидыДокументов] ([ID], [Название], [ТипДокументаId]) VALUES (3, N'Диплом', 2);
            SET IDENTITY_INSERT dbo.[ВидыДокументов] OFF;
            SET IDENTITY_INSERT dbo.[Предметы] ON;
            INSERT dbo.[Предметы] ([ID], [Название]) VALUES (17, N'Английский язык');
            INSERT dbo.[Предметы] ([ID], [Название]) VALUES (16, N'Информатика');
            INSERT dbo.[Предметы] ([ID], [Название]) VALUES (14, N'История');
            INSERT dbo.[Предметы] ([ID], [Название]) VALUES (11, N'Литература');
            INSERT dbo.[Предметы] ([ID], [Название]) VALUES (10, N'Математика');
            INSERT dbo.[Предметы] ([ID], [Название]) VALUES (15, N'Обществознание');
            INSERT dbo.[Предметы] ([ID], [Название]) VALUES (9, N'Русский язык');
            INSERT dbo.[Предметы] ([ID], [Название]) VALUES (12, N'Физика');
            INSERT dbo.[Предметы] ([ID], [Название]) VALUES (13, N'Химия');
            SET IDENTITY_INSERT dbo.[Предметы] OFF;
            SET IDENTITY_INSERT dbo.[Программы обучения] ON;
            INSERT dbo.[Программы обучения] ([ID], [Название], [ПодразделениеId], [ГодНабораId], [Аббревиатура]) VALUES (10, N'01.03.02 Прикладная математика и информатика', 1, 1, NULL);
            INSERT dbo.[Программы обучения] ([ID], [Название], [ПодразделениеId], [ГодНабораId], [Аббревиатура]) VALUES (11, N'09.03.02 Информационные системы и технологии', 1, 1, NULL);
            INSERT dbo.[Программы обучения] ([ID], [Название], [ПодразделениеId], [ГодНабораId], [Аббревиатура]) VALUES (12, N'09.03.03 Прикладная информатика', 1, 1, NULL);
            INSERT dbo.[Программы обучения] ([ID], [Название], [ПодразделениеId], [ГодНабораId], [Аббревиатура]) VALUES (13, N'13.03.01 Теплоэнергетика и теплотехника', 1, 1, NULL);
            INSERT dbo.[Программы обучения] ([ID], [Название], [ПодразделениеId], [ГодНабораId], [Аббревиатура]) VALUES (14, N'13.03.02 Электроэнергетика и электротехника', 1, 1, NULL);
            INSERT dbo.[Программы обучения] ([ID], [Название], [ПодразделениеId], [ГодНабораId], [Аббревиатура]) VALUES (15, N'38.03.01 Экономика', 1, 1, NULL);
            INSERT dbo.[Программы обучения] ([ID], [Название], [ПодразделениеId], [ГодНабораId], [Аббревиатура]) VALUES (16, N'54.03.01 Дизайн', 1, 1, NULL);
            SET IDENTITY_INSERT dbo.[Программы обучения] OFF;
            INSERT dbo.[ПредметыНаправлений] ([НаправлениеId], [ПредметId]) VALUES (10, 9);
            INSERT dbo.[ПредметыНаправлений] ([НаправлениеId], [ПредметId]) VALUES (10, 10);
            INSERT dbo.[ПредметыНаправлений] ([НаправлениеId], [ПредметId]) VALUES (10, 16);
            INSERT dbo.[ПредметыНаправлений] ([НаправлениеId], [ПредметId]) VALUES (11, 10);
            INSERT dbo.[ПредметыНаправлений] ([НаправлениеId], [ПредметId]) VALUES (11, 12);
            INSERT dbo.[ПредметыНаправлений] ([НаправлениеId], [ПредметId]) VALUES (11, 16);
            INSERT dbo.[ПредметыНаправлений] ([НаправлениеId], [ПредметId]) VALUES (12, 10);
            INSERT dbo.[ПредметыНаправлений] ([НаправлениеId], [ПредметId]) VALUES (12, 12);
            INSERT dbo.[ПредметыНаправлений] ([НаправлениеId], [ПредметId]) VALUES (12, 16);
            INSERT dbo.[ПредметыНаправлений] ([НаправлениеId], [ПредметId]) VALUES (13, 9);
            INSERT dbo.[ПредметыНаправлений] ([НаправлениеId], [ПредметId]) VALUES (13, 10);
            INSERT dbo.[ПредметыНаправлений] ([НаправлениеId], [ПредметId]) VALUES (13, 12);
            INSERT dbo.[ПредметыНаправлений] ([НаправлениеId], [ПредметId]) VALUES (14, 10);
            INSERT dbo.[ПредметыНаправлений] ([НаправлениеId], [ПредметId]) VALUES (14, 12);
            INSERT dbo.[ПредметыНаправлений] ([НаправлениеId], [ПредметId]) VALUES (15, 9);
            INSERT dbo.[ПредметыНаправлений] ([НаправлениеId], [ПредметId]) VALUES (15, 10);
            INSERT dbo.[ПредметыНаправлений] ([НаправлениеId], [ПредметId]) VALUES (15, 15);
            INSERT dbo.[ПредметыНаправлений] ([НаправлениеId], [ПредметId]) VALUES (16, 9);
            INSERT dbo.[ПредметыНаправлений] ([НаправлениеId], [ПредметId]) VALUES (16, 10);
            INSERT dbo.[ПредметыНаправлений] ([НаправлениеId], [ПредметId]) VALUES (16, 11);
            INSERT dbo.[ПредметыНаправлений] ([НаправлениеId], [ПредметId]) VALUES (16, 14);
            SET IDENTITY_INSERT dbo.[Студенты] ON;
            INSERT dbo.[Студенты] ([ID], [ProgramId], [Фамилия], [Имя], [Отчество], [ДатаРождения], [Пол], [Снилс], [Email], [EmailПодтвержден], [ГражданствоId], [НомерДела], [Телефон], [МестоРождения], [Заметки], [Иностранец], [Регион], [Город], [Улица], [Дом], [Литера], [Квартира], [ВводАдресаЧерезКладр], [СовпадаетСПропиской], [РегионФакт], [ГородФакт], [УлицаФакт], [ДомФакт], [ЛитераФакт], [КвартираФакт], [ВводАдресаЧерезКладрФакт]) VALUES (101, NULL, N'Тестовый', N'Абитуриент1', N'Учебный', CAST(N'2000-01-15' AS date), N'М', N'111-111-111 00', N'demo.student1@example.test', 1, 1, N'ВШТЭ-1', N'+70000000001', N'Учебный город', N'Учебная запись №1', 0, N'Курская область', NULL, N'Союзная', N'1', N'А', N'1', 1, 1, NULL, NULL, NULL, NULL, NULL, NULL, 1);
            INSERT dbo.[Студенты] ([ID], [ProgramId], [Фамилия], [Имя], [Отчество], [ДатаРождения], [Пол], [Снилс], [Email], [EmailПодтвержден], [ГражданствоId], [НомерДела], [Телефон], [МестоРождения], [Заметки], [Иностранец], [Регион], [Город], [Улица], [Дом], [Литера], [Квартира], [ВводАдресаЧерезКладр], [СовпадаетСПропиской], [РегионФакт], [ГородФакт], [УлицаФакт], [ДомФакт], [ЛитераФакт], [КвартираФакт], [ВводАдресаЧерезКладрФакт]) VALUES (102, NULL, N'Тестовый', N'Абитуриент2', N'Учебный', CAST(N'2008-05-14' AS Date), N'М', N'111-111-111 00', N'demo.student2@example.test', 1, 1, N'ВШТЭ-2', N'+70000000002', N'Учебный город', N'Учебная запись №2', 0, N'Мурманская обл', N'г Мурманск', N'проезд Брянский', N'1', NULL, N'1', 1, 1, NULL, NULL, NULL, NULL, NULL, NULL, 1);
            INSERT dbo.[Студенты] ([ID], [ProgramId], [Фамилия], [Имя], [Отчество], [ДатаРождения], [Пол], [Снилс], [Email], [EmailПодтвержден], [ГражданствоId], [НомерДела], [Телефон], [МестоРождения], [Заметки], [Иностранец], [Регион], [Город], [Улица], [Дом], [Литера], [Квартира], [ВводАдресаЧерезКладр], [СовпадаетСПропиской], [РегионФакт], [ГородФакт], [УлицаФакт], [ДомФакт], [ЛитераФакт], [КвартираФакт], [ВводАдресаЧерезКладрФакт]) VALUES (103, NULL, N'Тестовый', N'Абитуриент3', N'Учебный', CAST(N'2008-02-21' AS Date), N'Ж', NULL, N'demo.student3@example.test', 1, 3, N'ВШТЭ-3', N'+70000000003', N'Учебный город', N'Учебная запись №3', 1, N'Акмолинская обл', N'Астана', N'Победы', N'1', NULL, N'1', 0, 0, N'Санкт-Петербург г', N'г Пушкин', N'ул Совхозная', N'34', N'А', N'78', 1);
            INSERT dbo.[Студенты] ([ID], [ProgramId], [Фамилия], [Имя], [Отчество], [ДатаРождения], [Пол], [Снилс], [Email], [EmailПодтвержден], [ГражданствоId], [НомерДела], [Телефон], [МестоРождения], [Заметки], [Иностранец], [Регион], [Город], [Улица], [Дом], [Литера], [Квартира], [ВводАдресаЧерезКладр], [СовпадаетСПропиской], [РегионФакт], [ГородФакт], [УлицаФакт], [ДомФакт], [ЛитераФакт], [КвартираФакт], [ВводАдресаЧерезКладрФакт]) VALUES (104, NULL, N'Смирнов', N'Даниил', N'Олегович', CAST(N'2007-10-06' AS Date), N'М', N'111-111-111 00', N'demo.student4@example.test', 0, 1, N'ВШТЭ-4', N'+70000000004', N'Москва', N'Учебная запись №4', 0, N'Курская область', NULL, N'Союзная', N'1', N'А', N'1', 1, 1, NULL, NULL, NULL, NULL, NULL, NULL, 1);
            INSERT dbo.[Студенты] ([ID], [ProgramId], [Фамилия], [Имя], [Отчество], [ДатаРождения], [Пол], [Снилс], [Email], [EmailПодтвержден], [ГражданствоId], [НомерДела], [Телефон], [МестоРождения], [Заметки], [Иностранец], [Регион], [Город], [Улица], [Дом], [Литера], [Квартира], [ВводАдресаЧерезКладр], [СовпадаетСПропиской], [РегионФакт], [ГородФакт], [УлицаФакт], [ДомФакт], [ЛитераФакт], [КвартираФакт], [ВводАдресаЧерезКладрФакт]) VALUES (105, NULL, N'Кузнецова', N'Анастасия', N'Игоревна', CAST(N'2008-12-02' AS Date), N'Ж', NULL, N'demo.student5@example.test', 1, 2, N'ВШТЭ-5', N'+70000000005', N'Гомель', N'Учебная запись №5', 1, N'Курская область', NULL, N'Союзная', N'1', N'А', N'1', 1, 1, NULL, NULL, NULL, NULL, NULL, NULL, 1);
            SET IDENTITY_INSERT dbo.[Студенты] OFF;
            SET IDENTITY_INSERT dbo.[СемьяСтудента] ON;
            INSERT dbo.[СемьяСтудента] ([ID], [СтудентId], [Роль], [Фамилия], [Имя], [Отчество], [Телефон], [ГражданствоId], [ВидДокументаId], [Серия], [Номер], [КемВыдан], [ДатаВыдачи], [КодПодразделения], [МестоРождения], [Снилс], [Инн], [Регион], [Город], [Улица], [Дом], [Литера], [Квартира], [ВводАдресаЧерезКладр], [СовпадаетСПропиской], [РегионФакт], [ГородФакт], [УлицаФакт], [ДомФакт], [ЛитераФакт], [КвартираФакт], [ВводАдресаЧерезКладрФакт]) VALUES (1, 101, N'Мать', N'Тестовая', N'Татьяна', N'Учебная', N'+70000000101', 1, 1, N'0000', N'1111111', N'МВД г. Курск', CAST(N'1999-11-24' AS Date), N'350-022', N'Курск', N'111-111-111 00', N'111111111111111', N'Курская обл', N'г Курск', N'ул Союзная', N'1', NULL, N'1', 1, 1, NULL, NULL, NULL, NULL, NULL, NULL, 1);
            SET IDENTITY_INSERT dbo.[СемьяСтудента] OFF;
            SET IDENTITY_INSERT dbo.[ДокументыЛичности] ON;
            INSERT dbo.[ДокументыЛичности] ([ID], [СтудентId], [ВидДокументаId], [Серия], [Номер], [ДатаВыдачи], [КемВыдан], [КодПодразделения], [МестоВыдачи]) VALUES (1, 101, 1, N'000', N'111111', CAST(N'2026-11-17' AS Date), N'МВД', N'305', N'Курск');
            INSERT dbo.[ДокументыЛичности] ([ID], [СтудентId], [ВидДокументаId], [Серия], [Номер], [ДатаВыдачи], [КемВыдан], [КодПодразделения], [МестоВыдачи]) VALUES (2, 102, 1, N'0000', N'111111', CAST(N'2019-11-24' AS Date), N'МВД г. Мурманск', N'345-543', N'Мурманск');
            INSERT dbo.[ДокументыЛичности] ([ID], [СтудентId], [ВидДокументаId], [Серия], [Номер], [ДатаВыдачи], [КемВыдан], [КодПодразделения], [МестоВыдачи]) VALUES (3, 103, 1, N'0000', N'111111', CAST(N'2020-11-25' AS Date), N'МВД г. Астана', NULL, N'г. Астана');
            SET IDENTITY_INSERT dbo.[ДокументыЛичности] OFF;
            SET IDENTITY_INSERT dbo.[ДокументыОбОбразовании] ON;
            INSERT dbo.[ДокументыОбОбразовании] ([ID], [СтудентId], [ВидДокументаId], [Учреждение], [ТипУчебногоЗаведенияId], [СтранаId], [ЯзыкId], [ВидОбразованияId], [Серия], [Номер], [ДатаВыдачи]) VALUES (1, 101, 2, N'СОШ 35', 1, 1, 1, 1, N'0000', N'11111', CAST(N'2026-11-17' AS Date));
            INSERT dbo.[ДокументыОбОбразовании] ([ID], [СтудентId], [ВидДокументаId], [Учреждение], [ТипУчебногоЗаведенияId], [СтранаId], [ЯзыкId], [ВидОбразованияId], [Серия], [Номер], [ДатаВыдачи]) VALUES (2, 102, 2, N'СОШ 87', 1, 1, 1, 1, N'0000', N'11111', CAST(N'2022-11-24' AS Date));
            INSERT dbo.[ДокументыОбОбразовании] ([ID], [СтудентId], [ВидДокументаId], [Учреждение], [ТипУчебногоЗаведенияId], [СтранаId], [ЯзыкId], [ВидОбразованияId], [Серия], [Номер], [ДатаВыдачи]) VALUES (3, 103, 2, N'СОШ 99', 1, 3, 1, 1, N'0000', N'11111', CAST(N'2025-11-25' AS Date));
            SET IDENTITY_INSERT dbo.[ДокументыОбОбразовании] OFF;
            SET IDENTITY_INSERT dbo.[ЗаявкиНаКурсы] ON;
            INSERT dbo.[ЗаявкиНаКурсы] ([ID], [СтудентId], [ДатаСоздания], [Внебюджет], [НаправлениеId], [НомерРегистрации]) VALUES (5, 101, CAST(N'2026-11-24T14:40:41.0000000' AS DateTime2), 1, 15, N'ВШТЭ-2026-ПРИ10-1');
            INSERT dbo.[ЗаявкиНаКурсы] ([ID], [СтудентId], [ДатаСоздания], [Внебюджет], [НаправлениеId], [НомерРегистрации]) VALUES (6, 102, CAST(N'2026-11-24T14:57:33.0000000' AS DateTime2), 0, 11, N'ВШТЭ-2026-ПРИ10-2');
            INSERT dbo.[ЗаявкиНаКурсы] ([ID], [СтудентId], [ДатаСоздания], [Внебюджет], [НаправлениеId], [НомерРегистрации]) VALUES (7, 103, CAST(N'2026-11-24T14:57:33.0000000' AS DateTime2), 1, 16, N'ВШТЭ-2026-ПРИ10-3');
            INSERT dbo.[ЗаявкиНаКурсы] ([ID], [СтудентId], [ДатаСоздания], [Внебюджет], [НаправлениеId], [НомерРегистрации]) VALUES (8, 104, CAST(N'2026-11-24T14:57:33.0000000' AS DateTime2), 1, 13, N'ВШТЭ-2026-ПРИ10-4');
            INSERT dbo.[ЗаявкиНаКурсы] ([ID], [СтудентId], [ДатаСоздания], [Внебюджет], [НаправлениеId], [НомерРегистрации]) VALUES (9, 105, CAST(N'2026-11-24T14:57:33.0000000' AS DateTime2), 1, 15, N'ВШТЭ-2026-ПРИ10-5');
            SET IDENTITY_INSERT dbo.[ЗаявкиНаКурсы] OFF;
            SET IDENTITY_INSERT dbo.[Сметы] ON;
            INSERT dbo.[Сметы] ([ID], [Код], [Название]) VALUES (1, N'01', N'Оплата учёбы');
            INSERT dbo.[Сметы] ([ID], [Код], [Название]) VALUES (2, N'02', N'Индивидуальные подготовительные занятия');
            INSERT dbo.[Сметы] ([ID], [Код], [Название]) VALUES (3, N'03', N'Интенсивная подготовка');
            INSERT dbo.[Сметы] ([ID], [Код], [Название]) VALUES (4, N'04', N'Консультации по учебным предметам');
            INSERT dbo.[Сметы] ([ID], [Код], [Название]) VALUES (5, N'05', N'Пробное тестирование');
            SET IDENTITY_INSERT dbo.[Сметы] OFF;
            INSERT dbo.[ДоговорыНаКурсы] ([ЗаявкаId], [СтудентId], [Внебюджет], [Номер], [Дата], [СметаId], [ТипЗаказчика], [РодительId], [Наименование], [ИНН], [КПП], [ОГРН], [ЮридическийАдрес], [РасчётныйСчёт], [БИК], [СуммаОбучения], [Заключён]) VALUES (5, 101, 1, N'ВШТЭ-134', CAST(N'2026-11-24' AS Date), 5, 1, 1, NULL, NULL, NULL, NULL, NULL, NULL, NULL, CAST(5000.00 AS Decimal(12, 2)), 1);
            INSERT dbo.[ДоговорыНаКурсы] ([ЗаявкаId], [СтудентId], [Внебюджет], [Номер], [Дата], [СметаId], [ТипЗаказчика], [РодительId], [Наименование], [ИНН], [КПП], [ОГРН], [ЮридическийАдрес], [РасчётныйСчёт], [БИК], [СуммаОбучения], [Заключён]) VALUES (7, 103, 1, N'ВШТЭ-ДИЗ-1', CAST(N'2024-11-25' AS Date), 1, 0, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, CAST(30000.00 AS Decimal(12, 2)), 1);
            INSERT dbo.[БаллыИспытаний] ([ЗаявкаId], [НаправлениеId], [ПредметId], [Балл]) VALUES (5, 15, 9, 86);
            INSERT dbo.[БаллыИспытаний] ([ЗаявкаId], [НаправлениеId], [ПредметId], [Балл]) VALUES (5, 15, 10, 90);
            INSERT dbo.[БаллыИспытаний] ([ЗаявкаId], [НаправлениеId], [ПредметId], [Балл]) VALUES (5, 15, 15, 80);
            INSERT dbo.[БаллыИспытаний] ([ЗаявкаId], [НаправлениеId], [ПредметId], [Балл]) VALUES (6, 11, 10, 67);
            INSERT dbo.[БаллыИспытаний] ([ЗаявкаId], [НаправлениеId], [ПредметId], [Балл]) VALUES (6, 11, 12, 89);
            INSERT dbo.[БаллыИспытаний] ([ЗаявкаId], [НаправлениеId], [ПредметId], [Балл]) VALUES (6, 11, 16, 80);
            INSERT dbo.[НумерацияЗаявлений] ([Год], [Аббревиатура], [ПоследнийНомер]) VALUES (2026, N'ПРИ10', 5);
            INSERT dbo.[НумерацияЗаявлений] ([Год], [Аббревиатура], [ПоследнийНомер]) VALUES (2026, N'ПРО9', 1);
            ALTER TABLE dbo.[ДокументыЛичности] ADD [Статус] tinyint NOT NULL CONSTRAINT [DF_Fixture_Identity] DEFAULT (3) CHECK ([Статус] BETWEEN 1 AND 3);
            ALTER TABLE dbo.[ДокументыОбОбразовании] ADD [Статус] tinyint NOT NULL CONSTRAINT [DF_Fixture_Education] DEFAULT (3) CHECK ([Статус] BETWEEN 1 AND 3);
            ALTER TABLE dbo.[ДокументыАбитуриента] ADD [Статус] tinyint NOT NULL CONSTRAINT [DF_Fixture_Applicant] DEFAULT (3) CHECK ([Статус] BETWEEN 1 AND 3);
            ALTER TABLE dbo.[ДокументыЛичности] DROP CONSTRAINT [DF_Fixture_Identity];
            ALTER TABLE dbo.[ДокументыОбОбразовании] DROP CONSTRAINT [DF_Fixture_Education];
            ALTER TABLE dbo.[ДокументыАбитуриента] DROP CONSTRAINT [DF_Fixture_Applicant];
            ALTER TABLE dbo.[ЗаявкиНаКурсы] ADD [Статус] nvarchar(20) NOT NULL DEFAULT (N'Новая') CHECK ([Статус] IN (N'Новая', N'В обработке', N'Подтверждена'));
            INSERT dbo.[КладрРегионы] ([Название]) VALUES (N'Санкт-Петербург г'), (N'Курская обл'), (N'Мурманская обл');
            INSERT dbo.[КладрНаселенныеПункты] ([Название], [РегионId]) VALUES (N'г Ленинград', 1), (N'г Пушкин', 1), (N'г Курск', 2), (N'г Мурманск', 3);
            INSERT dbo.[КладрУлицы] ([Название], [НаселенныйПунктId]) VALUES (N'пр-кт Энгельса', 1), (N'пр-кт Науки', 1), (N'ул Совхозная', 2), (N'ул Союзная', 3), (N'проезд Брянский', 4);
            """;
    }
}
#endif
