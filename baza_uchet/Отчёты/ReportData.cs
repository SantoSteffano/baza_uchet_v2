using System.Data;
using System.Globalization;
using Microsoft.Data.SqlClient;

namespace baza_uchet
{
    internal sealed record ReportFilter(int? YearId = null, int? DirectionId = null, string? Status = null);
    internal sealed record ReportDirection(int Id, string Name, int YearId, int Year);
    internal sealed record ReportExam(int Id, string Name, int? Score);

    internal sealed record ApplicantReportRow(
        int ApplicationId, int StudentId, string CaseNumber, string Name, DateTime BirthDate,
        string Phone, string Citizenship, string Number, DateTime Date, int DirectionId,
        string Direction, string Department, int Year, bool Paid, string Status, bool Concluded,
        List<ReportExam> Exams)
    {
        public bool Complete => Exams.Count > 0 && Exams.All(exam => exam.Score.HasValue);
        public int? Total => Complete ? Exams.Sum(exam => exam.Score!.Value) : null;
        public string Basis => Paid ? "Внебюджет" : "Бюджет";
    }

    internal sealed record RankedApplicant(ApplicantReportRow Applicant, int? Place);

    internal static class ReportData
    {
        public static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("ru-RU");

        public static List<ReportDirection> LoadDirections()
        {
            using var connection = new SqlConnection(DbConfig.ConnectionString);
            using var command = new SqlCommand(@"
                SELECT н.ID, н.[Название], г.ID, г.[Год]
                FROM dbo.[Программы обучения] н
                JOIN dbo.[ГодыНабора] г ON г.ID = н.[ГодНабораId]
                ORDER BY г.[Год] DESC, н.[Название], н.ID", connection);
            connection.Open();
            using var reader = command.ExecuteReader();
            var directions = new List<ReportDirection>();
            while (reader.Read())
                directions.Add(new(reader.GetInt32(0), reader.GetString(1), reader.GetInt32(2), reader.GetInt32(3)));
            return directions;
        }

        public static List<(int Id, int Year)> LoadYears()
        {
            using var connection = new SqlConnection(DbConfig.ConnectionString);
            using var command = new SqlCommand("SELECT ID, [Год] FROM dbo.[ГодыНабора] ORDER BY [Год] DESC, ID", connection);
            connection.Open();
            using var reader = command.ExecuteReader();
            var years = new List<(int, int)>();
            while (reader.Read()) years.Add((reader.GetInt32(0), reader.GetInt32(1)));
            return years;
        }

        public static List<ApplicantReportRow> LoadApplications(ReportFilter filter)
        {
            using var connection = new SqlConnection(DbConfig.ConnectionString);
            using var command = new SqlCommand(@"
                SELECT з.ID, с.ID, с.[НомерДела], с.[Полное_имя], с.[ДатаРождения], с.[Телефон],
                    гр.[Название], COALESCE(з.[НомерРегистрации], з.[Номер]), з.[ДатаСоздания],
                    н.ID, н.[Название], п.[Название], г.[Год], з.[Внебюджет], з.[Статус],
                    ISNULL(д.[Заключён], CAST(0 AS bit)), пр.ID, пр.[Название], б.[Балл]
                FROM dbo.[ЗаявкиНаКурсы] з
                JOIN dbo.[Студенты] с ON с.ID = з.[СтудентId]
                JOIN dbo.[Гражданство] гр ON гр.ID = с.[ГражданствоId]
                JOIN dbo.[Программы обучения] н ON н.ID = з.[НаправлениеId]
                JOIN dbo.[Подразделения] п ON п.ID = н.[ПодразделениеId]
                JOIN dbo.[ГодыНабора] г ON г.ID = н.[ГодНабораId]
                LEFT JOIN dbo.[ДоговорыНаКурсы] д ON д.[ЗаявкаId] = з.ID
                LEFT JOIN dbo.[ПредметыНаправлений] пн ON пн.[НаправлениеId] = н.ID
                LEFT JOIN dbo.[Предметы] пр ON пр.ID = пн.[ПредметId]
                LEFT JOIN dbo.[БаллыИспытаний] б ON б.[ЗаявкаId] = з.ID AND б.[ПредметId] = пр.ID
                WHERE (@year IS NULL OR г.ID = @year) AND (@direction IS NULL OR н.ID = @direction)
                    AND (@status IS NULL OR з.[Статус] = @status)
                ORDER BY г.[Год] DESC, н.[Название], н.ID, с.[Фамилия], с.[Имя], с.[Отчество],
                    с.ID, з.[ДатаСоздания], з.ID, пр.[Название], пр.ID", connection);
            command.Parameters.Add("@year", SqlDbType.Int).Value = (object?)filter.YearId ?? DBNull.Value;
            command.Parameters.Add("@direction", SqlDbType.Int).Value = (object?)filter.DirectionId ?? DBNull.Value;
            command.Parameters.Add("@status", SqlDbType.NVarChar, 20).Value = (object?)filter.Status ?? DBNull.Value;
            connection.Open();
            using var reader = command.ExecuteReader();
            var rows = new Dictionary<int, ApplicantReportRow>();
            while (reader.Read())
            {
                int id = reader.GetInt32(0);
                if (!rows.TryGetValue(id, out var row))
                {
                    row = new(id, reader.GetInt32(1), Text(reader, 2), reader.GetString(3), reader.GetDateTime(4),
                        reader.GetString(5), reader.GetString(6), reader.GetString(7), reader.GetDateTime(8),
                        reader.GetInt32(9), reader.GetString(10), reader.GetString(11), reader.GetInt32(12),
                        reader.GetBoolean(13), reader.GetString(14), reader.GetBoolean(15), new());
                    rows.Add(id, row);
                }
                if (!reader.IsDBNull(16))
                    row.Exams.Add(new(reader.GetInt32(16), reader.GetString(17),
                        reader.IsDBNull(18) ? null : reader.GetByte(18)));
            }
            return rows.Values.ToList();
        }

        public static List<RankedApplicant> Rank(IEnumerable<ApplicantReportRow> applications)
        {
            var result = new List<RankedApplicant>();
            foreach (var direction in applications.GroupBy(row => row.DirectionId))
            {
                int position = 0, place = 0;
                int? previous = null;
                foreach (var row in direction.OrderByDescending(row => row.Complete)
                    .ThenByDescending(row => row.Total).ThenBy(row => row.Name, StringComparer.Create(Culture, true))
                    .ThenBy(row => row.Date).ThenBy(row => row.ApplicationId))
                {
                    int? rank = null;
                    if (row.Complete)
                    {
                        position++;
                        if (previous != row.Total) place = position;
                        previous = row.Total;
                        rank = place;
                    }
                    result.Add(new(row, rank));
                }
            }
            return result;
        }

        public static DataTable LoadContract(int studentId, int applicationId)
        {
            using var connection = new SqlConnection(DbConfig.ConnectionString);
            using var command = new SqlCommand(@"
                SELECT д.*, з.[НомерРегистрации], з.[Номер] AS [НомерЗаявления], н.[Название] AS [Направление],
                    п.[Название] AS [Подразделение], г.[Год], с.[НомерДела], с.[Полное_имя] AS [Обучающийся],
                    с.[ДатаРождения], с.[Телефон] AS [ТелефонОбучающегося],
                    CONCAT_WS(N', ', NULLIF(с.[Регион], N''), NULLIF(с.[Город], N''), NULLIF(с.[Улица], N''),
                        N'д. ' + NULLIF(с.[Дом], N''), N'лит. ' + NULLIF(с.[Литера], N''),
                        N'кв. ' + NULLIF(с.[Квартира], N'')) AS [АдресОбучающегося],
                    CONCAT_WS(N' ', лич.[Вид], лич.[Серия], лич.[Номер]) AS [ДокументОбучающегося],
                    лич.[КемВыдан] AS [КемВыданОбучающегося], лич.[ДатаВыдачи] AS [ДатаВыдачиОбучающегося],
                    CONCAT_WS(N' ', р.[Фамилия], р.[Имя], р.[Отчество]) AS [Родитель],
                    р.[Телефон] AS [ТелефонРодителя],
                    CONCAT_WS(N', ', NULLIF(р.[Регион], N''), NULLIF(р.[Город], N''), NULLIF(р.[Улица], N''),
                        N'д. ' + NULLIF(р.[Дом], N''), N'лит. ' + NULLIF(р.[Литера], N''),
                        N'кв. ' + NULLIF(р.[Квартира], N'')) AS [АдресРодителя],
                    CONCAT_WS(N' ', вр.[Название], р.[Серия], р.[Номер]) AS [ДокументРодителя],
                    р.[КемВыдан] AS [КемВыданРодителя], р.[ДатаВыдачи] AS [ДатаВыдачиРодителя],
                    CONCAT_WS(N' · ', см.[Код], см.[Название]) AS [Смета]
                FROM dbo.[ДоговорыНаКурсы] д
                JOIN dbo.[ЗаявкиНаКурсы] з ON з.ID = д.[ЗаявкаId] AND з.[Внебюджет] = 1
                JOIN dbo.[Студенты] с ON с.ID = д.[СтудентId]
                JOIN dbo.[Программы обучения] н ON н.ID = з.[НаправлениеId]
                JOIN dbo.[Подразделения] п ON п.ID = н.[ПодразделениеId]
                JOIN dbo.[ГодыНабора] г ON г.ID = н.[ГодНабораId]
                LEFT JOIN dbo.[СемьяСтудента] р ON р.ID = д.[РодительId] AND р.[СтудентId] = с.ID
                LEFT JOIN dbo.[ВидыДокументов] вр ON вр.ID = р.[ВидДокументаId]
                LEFT JOIN dbo.[Сметы] см ON см.ID = д.[СметаId]
                OUTER APPLY (
                    SELECT TOP (1) в.[Название] AS [Вид], л.[Серия], л.[Номер], л.[КемВыдан], л.[ДатаВыдачи]
                    FROM dbo.[ДокументыЛичности] л JOIN dbo.[ВидыДокументов] в ON в.ID = л.[ВидДокументаId]
                    WHERE л.[СтудентId] = с.ID ORDER BY CASE л.[Статус] WHEN 3 THEN 0 ELSE 1 END, л.ID DESC
                ) лич
                WHERE д.[СтудентId] = @student AND д.[ЗаявкаId] = @application", connection);
            command.Parameters.Add("@student", SqlDbType.Int).Value = studentId;
            command.Parameters.Add("@application", SqlDbType.Int).Value = applicationId;
            connection.Open();
            using var reader = command.ExecuteReader();
            var data = new DataTable();
            data.Load(reader);
            if (data.Rows.Count == 0)
                throw new InvalidOperationException("Для выбранного заявления нет сохранённого договора. Заполните договор и сохраните заявление.");
            return data;
        }

        private static string Text(SqlDataReader reader, int index) => reader.IsDBNull(index) ? "" : reader.GetString(index);
    }
}
