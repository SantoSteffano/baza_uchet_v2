using System.Data;

namespace baza_uchet
{
    internal enum ApplicantReportKind { Submitted, Ranking }
    internal sealed record ReportColumn(string Title, float Weight);
    internal sealed record ReportSection(string Title, string Note, ReportColumn[] Columns,
        List<string[]> Rows, bool NewPage = false);
    internal sealed record ReportContent(string Title, string Subtitle, bool Landscape,
        List<ReportSection> Sections, string Footer, DateTime CreatedAt);

    internal static class ApplicantReports
    {
        public static ReportContent Build(ApplicantReportKind kind, List<ApplicantReportRow> rows, string filters)
        {
            var sections = new List<ReportSection>();
            string summary = $"Абитуриентов — {rows.Select(row => row.StudentId).Distinct().Count()}. Заявлений — {rows.Count}.";
            if (kind == ApplicantReportKind.Submitted)
            {
                sections.Add(new("Список поданных заявлений", summary,
                    new ReportColumn[] { new("№", 28), new("№ дела", 78), new("ФИО", 145),
                        new("Дата рождения", 74), new("Телефон", 100), new("Гражданство", 95),
                        new("Заявление / дата", 120), new("Направление / год", 110), new("Основание", 88),
                        new("Статус", 102), new("Договор заключён", 80) },
                    rows.Select((row, index) => new[] { (index + 1).ToString(), row.CaseNumber, row.Name,
                        row.BirthDate.ToString("dd.MM.yyyy"), row.Phone, row.Citizenship,
                        row.Number + "\n" + row.Date.ToString("dd.MM.yyyy"), row.Direction + "\n" + row.Year,
                        row.Basis, row.Status, row.Concluded ? "Да" : "Нет" }).ToList()));
            }
            else
            {
                foreach (var group in ReportData.Rank(rows).GroupBy(item => item.Applicant.DirectionId))
                {
                    var first = group.First().Applicant;
                    var exams = first.Exams;
                    bool separateColumns = exams.Count is > 0 and <= 4;
                    var columns = new List<ReportColumn> { new("Место", 48), new("№ дела", 82),
                        new("ФИО", 185), new("№ заявления", 135) };
                    if (separateColumns) columns.AddRange(exams.Select(exam => new ReportColumn(exam.Name, 100)));
                    else columns.Add(new("Вступительные испытания", 220));
                    columns.AddRange(new ReportColumn[] { new("Сумма баллов", 70), new("Основание", 90),
                        new("Статус", 110), new("Договор заключён", 85) });
                    var values = new List<string[]>();
                    foreach (var item in group)
                    {
                        var row = item.Applicant;
                        var cells = new List<string> { item.Place?.ToString() ?? "—", row.CaseNumber, row.Name, row.Number };
                        if (separateColumns) cells.AddRange(exams.Select(exam =>
                            row.Exams.FirstOrDefault(mark => mark.Id == exam.Id)?.Score?.ToString() ?? "—"));
                        else cells.Add(ExamText(row));
                        cells.AddRange(new[] { row.Total?.ToString() ?? "—", row.Basis,
                            row.Status + (row.Complete ? "" : row.Exams.Count == 0 ? "\nИспытания не заданы" : "\nБаллы внесены не полностью"),
                            row.Concluded ? "Да" : "Нет" });
                        values.Add(cells.ToArray());
                    }
                    sections.Add(new($"{first.Direction} · набор {first.Year} · {first.Department}",
                        $"Заявлений — {group.Count()}. С полными баллами — {group.Count(item => item.Applicant.Complete)}. " +
                        "Рейтинг по убыванию суммы. При равной сумме место одинаковое. Пропуск балла обозначен «—».",
                        columns.ToArray(), values, true));
                }
            }
            if (rows.Count == 0)
            {
                sections.Clear();
                sections.Add(new("Результат отбора", "", Array.Empty<ReportColumn>(),
                    new() { new[] { "По выбранным условиям заявления не найдены." } }));
            }
            return new(kind == ApplicantReportKind.Submitted ? "Подавшиеся" : "Рейтинг студентов",
                "Подготовительное отделение ВШТЭ\n" + filters, true, sections,
                "ВШТЭ · Подготовительное отделение", DateTime.Now);
        }

        public static string ExamText(ApplicantReportRow row) => row.Exams.Count == 0 ? "Испытания не заданы" :
            string.Join("\n", row.Exams.Select(exam => $"{exam.Name}: {exam.Score?.ToString() ?? "—"}"));

        public static DataTable Grid(ApplicantReportKind kind, List<ApplicantReportRow> rows)
        {
            var table = new DataTable();
            string[] columns = kind == ApplicantReportKind.Submitted
                ? new[] { "№ дела", "ФИО", "Дата рождения", "Телефон", "Гражданство", "№ заявления", "Дата подачи",
                    "Направление", "Год набора", "Основание", "Статус", "Договор заключён" }
                : new[] { "Направление", "Год набора", "Место", "№ дела", "ФИО", "№ заявления",
                    "Вступительные испытания", "Сумма баллов", "Готовность баллов", "Основание", "Статус", "Договор заключён" };
            foreach (string column in columns) table.Columns.Add(column);
            if (kind == ApplicantReportKind.Submitted)
                foreach (var row in rows)
                    table.Rows.Add(row.CaseNumber, row.Name, row.BirthDate.ToString("dd.MM.yyyy"), row.Phone,
                        row.Citizenship, row.Number, row.Date.ToString("dd.MM.yyyy"), row.Direction, row.Year,
                        row.Basis, row.Status, row.Concluded ? "Да" : "Нет");
            else
                foreach (var item in ReportData.Rank(rows))
                {
                    var row = item.Applicant;
                    table.Rows.Add(row.Direction, row.Year, item.Place?.ToString() ?? "—", row.CaseNumber, row.Name,
                        row.Number, ExamText(row), row.Total?.ToString() ?? "—", row.Complete ? "Все баллы внесены" :
                        row.Exams.Count == 0 ? "Испытания не заданы" : "Внесены не все баллы", row.Basis, row.Status,
                        row.Concluded ? "Да" : "Нет");
                }
            return table;
        }

        public static ReportContent Contract(int studentId, int applicationId)
        {
            var data = ReportData.LoadContract(studentId, applicationId).Rows[0];
            string Value(string name) => data.IsNull(name) || string.IsNullOrWhiteSpace(Convert.ToString(data[name]))
                ? "________________" : data[name] is DateTime date ? date.ToString("dd.MM.yyyy") : Convert.ToString(data[name])!;
            string Document(string suffix) => Value("Документ" + suffix) + "; выдан " + Value("ДатаВыдачи" + suffix) +
                "; " + Value("КемВыдан" + suffix);
            byte payer = (byte)data["ТипЗаказчика"];
            string customer = payer switch { 1 => Value("Родитель"), 2 => Value("Наименование"), _ => Value("Обучающийся") };
            var sections = new List<ReportSection>();
            void Section(string title, params string[] paragraphs) => sections.Add(new(title, "",
                Array.Empty<ReportColumn>(), paragraphs.Select(text => new[] { text }).ToList()));
            Section("Стороны договора",
                "Исполнитель: Санкт-Петербургский государственный университет промышленных технологий и дизайна, " +
                "Высшая школа технологии и энергетики (ВШТЭ), подготовительное отделение.",
                "Представитель исполнителя: ______________________________. Основание полномочий: ______________________________.",
                "Заказчик: " + customer + (payer == 2 ? " (юридическое лицо)." : payer == 1 ? " (член семьи обучающегося)." : " (обучающийся самостоятельно)."),
                $"Обучающийся: {Value("Обучающийся")}. Дата рождения: {Value("ДатаРождения")}. № дела: {Value("НомерДела")}.");
            Section("1. Предмет договора",
                "Обучение на подготовительном отделении по направлению «" + Value("Направление") + "». " +
                "Подразделение: " + Value("Подразделение") + ". Год набора: " + Value("Год") + ".",
                "Заявление: " + (data.IsNull("НомерРегистрации") ? Value("НомерЗаявления") : Value("НомерРегистрации")) + ".",
                "Объём программы: __________ часов. Форма обучения: __________________. " +
                "Срок обучения: с ______________ по ______________.");
            Section("2. Взаимодействие сторон",
                "Исполнитель организует обучение по учебному плану и расписанию подготовительного отделения. " +
                "Заказчик оплачивает обучение на согласованных условиях. Обучающийся посещает занятия, " +
                "выполняет учебные задания и соблюдает правила внутреннего распорядка.",
                "Дополнительные условия и порядок прекращения обучения: ________________________________________________________________.");
            string amount = data.IsNull("СуммаОбучения") ? "________________" :
                ((decimal)data["СуммаОбучения"]).ToString("N2", ReportData.Culture);
            Section("3. Стоимость обучения и порядок оплаты",
                $"Стоимость обучения: {amount} руб. Смета: {Value("Смета")}.",
                "Сроки и порядок внесения оплаты: ________________________________________________________________.",
                "Сохранённый статус договора: " + ((bool)data["Заключён"] ? "заключён." : "не заключён."));
            var details = new List<string>
            {
                "Обучающийся: " + Value("Обучающийся") + ". Телефон: " + Value("ТелефонОбучающегося") + ".",
                "Адрес обучающегося: " + Value("АдресОбучающегося") + ".",
                "Документ обучающегося: " + Document("Обучающегося") + "."
            };
            if (payer == 1)
                details.AddRange(new[] { "Заказчик: " + customer + ". Телефон: " + Value("ТелефонРодителя") + ".",
                    "Адрес заказчика: " + Value("АдресРодителя") + ".", "Документ заказчика: " + Document("Родителя") + "." });
            if (payer == 2)
                details.AddRange(new[] { "Юридическое лицо: " + customer + ".",
                    $"ИНН: {Value("ИНН")}. КПП: {Value("КПП")}. ОГРН: {Value("ОГРН")}.",
                    "Юридический адрес: " + Value("ЮридическийАдрес") + ".",
                    $"Расчётный счёт: {Value("РасчётныйСчёт")}. БИК: {Value("БИК")}." });
            details.Add("Реквизиты исполнителя: ________________________________________________________________.");
            Section("4. Реквизиты и подписи", details.ToArray());
            Section("Подписи сторон", "Исполнитель __________________     Заказчик __________________",
                "Обучающийся __________________");
            return new("Договор № " + Value("Номер"),
                "Об обучении на подготовительном отделении\nг. Санкт-Петербург · " + Value("Дата") +
                "\nДемонстрационный образец. Условия и незаполненные реквизиты требуют согласования с институтом.",
                false, sections, "Демонстрационный образец · Подготовительное отделение ВШТЭ", DateTime.Now);
        }
    }
}
