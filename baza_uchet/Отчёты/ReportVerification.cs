#if DEMO_VERIFICATION
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.Reflection;
using Microsoft.Data.SqlClient;

namespace baza_uchet
{
    internal static class ReportVerification
    {
        public static void Run(SqlConnection connection, int existingStudent, int existingApplication, string output, List<string> log)
        {
            var students = new List<int>();
            var directions = new List<int>();
            int? relative = null;
            int Exec(string sql, params (string Name, object Value)[] values)
            {
                using var command = new SqlCommand(sql, connection);
                foreach (var value in values) command.Parameters.AddWithValue(value.Name, value.Value);
                object? result = command.ExecuteScalar();
                return result is int number ? number : 0;
            }
            void Check(bool success, string message) { if (!success) throw new InvalidOperationException(message); }
            ReportDocument Capture(ReportContent content, string filename)
            {
                var document = new ReportDocument(content);
                using var image = document.RenderPage(0);
                image.Save(Path.Combine(output, filename), ImageFormat.Png);
                return document;
            }
            try
            {
                int year = Exec(@"SELECT н.[ГодНабораId] FROM dbo.[ЗаявкиНаКурсы] з
                    JOIN dbo.[Программы обучения] н ON н.ID = з.[НаправлениеId] WHERE з.ID = @id", ("@id", existingApplication));
                int department = Exec("SELECT TOP (1) ID FROM dbo.[Подразделения] ORDER BY ID");
                int country = Exec("SELECT TOP (1) ID FROM dbo.[Гражданство] ORDER BY ID");
                var subjects = new List<int>();
                using (var command = new SqlCommand("SELECT TOP (2) ID FROM dbo.[Предметы] ORDER BY ID", connection))
                using (var reader = command.ExecuteReader())
                    while (reader.Read()) subjects.Add(reader.GetInt32(0));
                Check(subjects.Count == 2, "Report fixtures require two subjects.");
                foreach (string name in new[] { "Математика и русский язык", "Направление без испытаний" })
                    directions.Add(Exec(@"INSERT INTO dbo.[Программы обучения] ([Название], [ПодразделениеId], [ГодНабораId])
                        OUTPUT INSERTED.ID VALUES (@name, @department, @year)",
                        ("@name", name), ("@department", department), ("@year", year)));
                foreach (int subject in subjects)
                    Exec("INSERT INTO dbo.[ПредметыНаправлений] ([НаправлениеId], [ПредметId]) VALUES (@direction, @subject)",
                        ("@direction", directions[0]), ("@subject", subject));
                string[] surnames = { "Андреев", "Белов", "Волков", "Громов", "Денисов", "КарточкаБезЗаявления" };
                int?[][] scores = { new int?[] { 90, 80 }, new int?[] { 85, 85 }, new int?[] { 0, 0 },
                    new int?[] { 100, null }, new int?[] { null, null } };
                for (int i = 0; i < surnames.Length; i++)
                {
                    int student = Exec(@"INSERT INTO dbo.[Студенты]
                        ([Фамилия], [Имя], [Отчество], [ДатаРождения], [Пол], [ГражданствоId], [Телефон], [МестоРождения], [НомерДела])
                        OUTPUT INSERTED.ID VALUES (@name, N'Иван', N'Александрович', '20080515', N'М', @country,
                            N'+7 (921) 000-00-00', N'Санкт-Петербург', @case)",
                        ("@name", surnames[i]), ("@country", country), ("@case", "ПРИМЕР-" + (i + 1)));
                    students.Add(student);
                    if (i == scores.Length) continue;
                    int application = Exec(@"INSERT INTO dbo.[ЗаявкиНаКурсы]
                        ([СтудентId], [НаправлениеId], [НомерРегистрации], [Внебюджет], [Статус])
                        OUTPUT INSERTED.ID VALUES (@student, @direction, @number, 1, @status)",
                        ("@student", student), ("@direction", directions[0]), ("@number", "ОБРАЗЕЦ-МАТ-" + (i + 1)),
                        ("@status", i == 1 ? "Подтверждена" : i == 2 ? "В обработке" : "Новая"));
                    for (int j = 0; j < scores[i].Length; j++)
                        if (scores[i][j] is int score)
                            Exec(@"INSERT INTO dbo.[БаллыИспытаний] ([ЗаявкаId], [НаправлениеId], [ПредметId], [Балл])
                                VALUES (@application, @direction, @subject, @score)", ("@application", application),
                                ("@direction", directions[0]), ("@subject", subjects[j]), ("@score", score));
                }
                int budgetApplication = Exec(@"INSERT INTO dbo.[ЗаявкиНаКурсы]
                    ([СтудентId], [НаправлениеId], [НомерРегистрации], [Внебюджет]) OUTPUT INSERTED.ID
                    VALUES (@student, @direction, N'ОБРАЗЕЦ-БЕЗ-1', 0)",
                    ("@student", students[0]), ("@direction", directions[1]));
                var rows = ReportData.LoadApplications(new(year, directions[0]));
                Check(rows.Count == 5 && rows.All(row => row.StudentId != students[5]),
                    "Submitted report must contain applications, never cards without applications or duplicate exam rows.");
                var ranked = ReportData.Rank(rows);
                Check(ranked.Select(row => row.Place).SequenceEqual(new int?[] { 1, 1, 3, null, null }),
                    "Rank must preserve ties and rank a genuine zero ahead of missing scores.");
                Check(ranked[2].Applicant.Total == 0 && ranked[3].Applicant.Total == null,
                    "Missing marks must not turn into zero or a complete total.");
                Check(ReportData.LoadApplications(new(year, directions[0], "Подтверждена")).Count == 1,
                    "Status and direction filters must combine.");
                Check(ReportData.LoadApplications(new(int.MaxValue, directions[0])).Count == 0,
                    "Year and direction filters must combine.");
                var noExams = ReportData.LoadApplications(new(year, directions[1]));
                Check(noExams.Count == 1 && !noExams[0].Complete && ReportData.Rank(noExams)[0].Place == null,
                    "A direction with no subjects cannot produce a numeric rank.");
                var both = rows.Concat(noExams).ToList();
                var submitted = ApplicantReports.Build(ApplicantReportKind.Submitted, both, "Пример формирования отчёта");
                var rating = ApplicantReports.Build(ApplicantReportKind.Ranking, rows, "Пример формирования рейтинга");
                var submittedDocument = Capture(submitted, "report-submitted.png");
                var ratingDocument = Capture(rating, "report-rating.png");
                Check(ReportData.Rank(both).Last().Place == null, "Ranking must reset by direction.");
                Check(new ReportDocument(ApplicantReports.Build(ApplicantReportKind.Ranking, both, "")).PageCount == 2,
                    "Each ranking direction must start on its own page.");
                var empty = new ReportDocument(ApplicantReports.Build(ApplicantReportKind.Submitted, new(), "Нет заявлений"));
                Check(empty.PageCount == 1 && empty.PageText(0).Contains("не найдены"), "Empty reports must remain printable.");
                var longRows = Enumerable.Range(0, 90).Select(index => rows[0] with
                    { ApplicationId = 100000 + index, Number = "СТРОКА-" + index }).ToList();
                var many = new ReportDocument(ApplicantReports.Build(ApplicantReportKind.Submitted, longRows, "Проверка переноса страниц"));
                Check(many.PageCount > 1, "Long tables must paginate.");
                string combined = string.Join("\n", Enumerable.Range(0, many.PageCount).Select(many.PageText));
                for (int index = 0; index < 90; index++) Check(combined.Contains("СТРОКА-" + index), "Pagination lost a row.");
                for (int page = 0; page < many.PageCount; page++)
                    Check(many.PageText(page).Contains("ФИО") && many.PageText(page).Contains($"Стр. {page + 1} из {many.PageCount}"),
                        "Column headings and page numbers must repeat.");
                using (var lastPage = many.RenderPage(many.PageCount - 1))
                    lastPage.Save(Path.Combine(output, "report-last-page.png"), ImageFormat.Png);
                var wide = rows[0] with { Exams = Enumerable.Range(1, 9).Select(i => new ReportExam(i, "Предмет " + i, i)).ToList() };
                var wideReport = new ReportDocument(ApplicantReports.Build(ApplicantReportKind.Ranking, new() { wide }, ""));
                Check(wideReport.PageText(0).Contains("Предмет 9"), "Courses with many subjects must retain every mark.");
                using (var reports = new formReports())
                {
                    reports.Show();
                    Application.DoEvents();
                    var kind = (ComboBox)typeof(formReports).GetField("_kind", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(reports)!;
                    var grid = Field<DataGridView>(reports, "_grid");
                    void RebuildAndCheck()
                    {
                        Rectangle bounds = grid.Bounds;
                        int[] widths = grid.Columns.Cast<DataGridViewColumn>().Select(column => column.Width).ToArray();
                        int scroll = grid.HorizontalScrollingOffset;
                        for (int attempt = 0; attempt < 4; attempt++)
                        {
                            reports.BuildReport();
                            Application.DoEvents();
                            Check(grid.Bounds == bounds, "Rebuilding a report changed the table bounds.");
                            Check(grid.Columns.Cast<DataGridViewColumn>().Select(column => column.Width).SequenceEqual(widths),
                                "Rebuilding a report changed the column widths.");
                            Check(grid.HorizontalScrollingOffset == scroll, "Rebuilding a report reset horizontal scrolling.");
                        }
                    }
                    RebuildAndCheck();
                    grid.Columns["ФИО"].Width += 45;
                    grid.HorizontalScrollingOffset = 140;
                    RebuildAndCheck();
                    kind.SelectedIndex = 1;
                    reports.BuildReport();
                    Application.DoEvents();
                    RebuildAndCheck();
                    reports.WindowState = FormWindowState.Maximized;
                    Application.DoEvents();
                    RebuildAndCheck();
                    reports.WindowState = FormWindowState.Normal;
                    Application.DoEvents();
                    RebuildAndCheck();
                    using var image = new Bitmap(reports.Width, reports.Height);
                    reports.DrawToBitmap(image, new Rectangle(Point.Empty, image.Size));
                    image.Save(Path.Combine(output, "reports-window.png"), ImageFormat.Png);
                    reports.Close();
                }
                var self = ApplicantReports.Contract(existingStudent, existingApplication);
                var selfDocument = Capture(self, "report-contract.png");
                var uiErrors = new List<Exception>();
                System.Threading.ThreadExceptionEventHandler onUiError = (_, args) => uiErrors.Add(args.Exception);
                Application.ThreadException += onUiError;
                try
                {
                    foreach (var content in new[] { ApplicantReports.Build(ApplicantReportKind.Submitted, longRows, "Проверка масштаба"), self })
                    {
                        using var preview = new formReportPreview(content);
                        preview.Show();
                        Application.DoEvents();
                        var zoom = Field<ComboBox>(preview, "_zoom");
                        var picture = Field<PictureBox>(preview, "_picture");
                        var viewport = Field<Panel>(preview, "_viewport");
                        var document = Field<ReportDocument>(preview, "_document");
                        foreach (int index in new[] { 4, 0, 1, 4, 2, 3, 0, 4 })
                        {
                            zoom.SelectedIndex = index;
                            Application.DoEvents();
                            Check(picture.Image is Bitmap, "Changing zoom lost the report image.");
                            ((Bitmap)picture.Image!).GetPixel(0, 0);
                            if (index == 4)
                            {
                                Size expected = new((int)Math.Ceiling(document.PageSize.Width * 1.5f),
                                    (int)Math.Ceiling(document.PageSize.Height * 1.5f));
                                Check(picture.Image!.Size == expected, "The 150 percent preview has the wrong image size.");
                                foreach (var size in new[] { new Size(820, 540), new Size(1050, 700) })
                                {
                                    viewport.AutoScrollPosition = new Point(120, 80);
                                    preview.ClientSize = size;
                                    Application.DoEvents();
                                    Check(picture.Image!.Size == expected, "Resizing a zoomed preview changed its scale.");
                                    ((Bitmap)picture.Image).GetPixel(0, 0);
                                }
                            }
                        }
                        if (document.PageCount > 1)
                        {
                            Field<Button>(preview, "_next").PerformClick();
                            Application.DoEvents();
                            Check(Field<int>(preview, "_page") == 1, "Next page failed at 150 percent zoom.");
                            ((Bitmap)picture.Image!).GetPixel(0, 0);
                            Field<Button>(preview, "_previous").PerformClick();
                            Application.DoEvents();
                        }
                        using var screenshot = new Bitmap(preview.Width, preview.Height);
                        preview.DrawToBitmap(screenshot, new Rectangle(Point.Empty, screenshot.Size));
                        screenshot.Save(Path.Combine(output, content.Landscape ? "report-preview-150-landscape.png" :
                            "report-preview-150-portrait.png"), ImageFormat.Png);
                        preview.Close();
                        Application.DoEvents();
                    }
                    Check(uiErrors.Count == 0, "Preview raised a UI exception: " + string.Join("; ", uiErrors.Select(error => error.ToString())));
                }
                finally { Application.ThreadException -= onUiError; }
                log.Add("Report UI verified: repeated formation retains bounds, column widths and scroll position; zoom changes through 150 percent, window resizing, scrolling and page navigation retain valid images.");
                Check(string.Join(" ", self.Sections.SelectMany(s => s.Rows).SelectMany(row => row)).Replace('\u00a0', ' ').Contains("12 345,67"),
                    "Contract must show the stored tuition amount with kopecks.");
                Check(!string.Join(" ", self.Sections.SelectMany(s => s.Rows).SelectMany(row => row)).Contains("высшего образования"),
                    "Contract must be adapted to the preparatory department.");
                if (selfDocument.PageCount > 1)
                    using (var last = selfDocument.RenderPage(selfDocument.PageCount - 1))
                        last.Save(Path.Combine(output, "report-contract-last-page.png"), ImageFormat.Png);
                relative = Exec(@"INSERT INTO dbo.[СемьяСтудента] ([СтудентId], [Роль], [Фамилия], [Имя], [Телефон])
                    OUTPUT INSERTED.ID VALUES (@student, N'Мать', N'Проверочная', N'Мария', N'+71111111111')", ("@student", existingStudent));
                Exec("UPDATE dbo.[ДоговорыНаКурсы] SET [ТипЗаказчика] = 1, [РодительId] = @relative WHERE [ЗаявкаId] = @id",
                    ("@relative", relative.Value), ("@id", existingApplication));
                var family = ApplicantReports.Contract(existingStudent, existingApplication);
                Check(string.Join(" ", family.Sections.SelectMany(s => s.Rows).SelectMany(row => row)).Contains("Проверочная Мария"),
                    "Family customer must come from the linked family record.");
                Capture(family, "report-contract-family.png");
                Exec(@"UPDATE dbo.[ДоговорыНаКурсы] SET [ТипЗаказчика] = 2, [РодительId] = NULL,
                    [Наименование] = N'ООО «Учебный центр»', [ИНН] = N'1234567890', [КПП] = N'123456789',
                    [РасчётныйСчёт] = N'12345678901234567890', [БИК] = N'123456789' WHERE [ЗаявкаId] = @id", ("@id", existingApplication));
                var company = ApplicantReports.Contract(existingStudent, existingApplication);
                Check(string.Join(" ", company.Sections.SelectMany(s => s.Rows).SelectMany(row => row)).Contains("ООО «Учебный центр»"),
                    "Company contracts must include the stored company requisites.");
                Capture(company, "report-contract-company.png");
                bool forbidden = false;
                try { ApplicantReports.Contract(students[0], existingApplication); } catch (InvalidOperationException) { forbidden = true; }
                Check(forbidden, "A contract must be scoped to both applicant and application.");
                forbidden = false;
                try { ApplicantReports.Contract(students[0], budgetApplication); } catch (InvalidOperationException) { forbidden = true; }
                Check(forbidden, "A budget application must not print a paid contract.");
                try
                {
                    if (PrinterSettings.InstalledPrinters.Cast<string>().Contains("Microsoft Print to PDF"))
                    {
                        using var owner = new Form();
                        foreach (var pair in new[] { (submittedDocument, "Подавшиеся.pdf"), (ratingDocument, "Рейтинг студентов.pdf"),
                            (selfDocument, "Договор.pdf") })
                        {
                            string path = Path.Combine(output, pair.Item2);
                            pair.Item1.Print(owner, path);
                            bool ready = false;
                            for (int attempt = 0; attempt < 100 && !ready; attempt++)
                            {
                                try
                                {
                                    if (File.Exists(path))
                                    {
                                        using var stream = File.OpenRead(path);
                                        var header = new byte[5];
                                        ready = stream.Read(header) == 5 && System.Text.Encoding.ASCII.GetString(header) == "%PDF-";
                                    }
                                }
                                catch (IOException) { }
                                if (!ready) Thread.Sleep(50);
                            }
                            Check(ready, "The Windows PDF printer did not create the report file.");
                        }
                        log.Add("All three PDF report samples were created and their file headers verified.");
                    }
                    else log.Add("PDF printer is not installed on the Windows runner; page rendering verified independently.");
                }
                catch (System.ComponentModel.Win32Exception) { log.Add("Windows printing service is unavailable; report page rendering passed."); }
                log.Add("Reports verified: submitted applications, combined filters, equal scores, real zero, incomplete marks, per-direction ranking, empty and multi-page output, all three customer types.");
            }
            finally
            {
                Exec(@"UPDATE dbo.[ДоговорыНаКурсы] SET [ТипЗаказчика] = 0, [РодительId] = NULL,
                    [Наименование] = NULL, [ИНН] = NULL, [КПП] = NULL, [РасчётныйСчёт] = NULL, [БИК] = NULL WHERE [ЗаявкаId] = @id",
                    ("@id", existingApplication));
                if (relative.HasValue) Exec("DELETE FROM dbo.[СемьяСтудента] WHERE ID = @id", ("@id", relative.Value));
                foreach (int student in students)
                    Exec(@"DELETE б FROM dbo.[БаллыИспытаний] б JOIN dbo.[ЗаявкиНаКурсы] з ON з.ID = б.[ЗаявкаId] WHERE з.[СтудентId] = @id;
                        DELETE FROM dbo.[ЗаявкиНаКурсы] WHERE [СтудентId] = @id;
                        DELETE FROM dbo.[Студенты] WHERE ID = @id", ("@id", student));
                foreach (int direction in directions)
                    Exec(@"DELETE FROM dbo.[ПредметыНаправлений] WHERE [НаправлениеId] = @id;
                        DELETE FROM dbo.[Программы обучения] WHERE ID = @id", ("@id", direction));
            }
        }

        private static T Field<T>(object instance, string name) =>
            (T)(instance.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)?.GetValue(instance)
                ?? throw new InvalidOperationException("Missing verification field: " + name));
    }
}
#endif
