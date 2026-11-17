#if DEMO_PACKAGE
using System.Data;
using System.Globalization;
using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace baza_uchet
{
    internal static class DemoDatabase
    {
        private const string DatabaseGuard = "IF DB_NAME() <> N'BazaUchetDev'";
        private const int ExpectedRegions = 90;
        private const int ExpectedLocalities = 239670;
        private const int ExpectedStreets = 1970508;
        private static readonly Regex AddressRow = new(
            @"^\(([0-9]+),(?:([0-9]+),)?N'((?:[^']|'')*)'\)[,;]$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

        public static bool ShowPreparation()
        {
            using var form = new Form
            {
                Text = "Подготовка демонстрационной базы",
                StartPosition = FormStartPosition.CenterScreen,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                ControlBox = false,
                ClientSize = new Size(520, 105),
                Padding = new Padding(16)
            };
            var status = new Label { Dock = DockStyle.Top, Height = 40, Text = "Подключение к локальному SQL Server…" };
            var bar = new ProgressBar { Dock = DockStyle.Bottom, Style = ProgressBarStyle.Marquee, Height = 18 };
            form.Controls.Add(status);
            form.Controls.Add(bar);
            form.FormClosing += (_, e) => e.Cancel = form.DialogResult == DialogResult.None;
            form.Shown += async (_, _) =>
            {
                var progress = new Progress<string>(message => status.Text = message);
                try
                {
                    await Task.Run(() => PrepareAsync(progress));
                    form.DialogResult = DialogResult.OK;
                }
                catch (Exception error)
                {
                    MessageBox.Show(form, error.Message, form.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    form.DialogResult = DialogResult.Abort;
                }
            };
            return form.ShowDialog() == DialogResult.OK;
        }

        public static int PrepareFromCommandLine()
        {
            string log = Path.Combine(AppContext.BaseDirectory, "demo-setup.log");
            try
            {
                PrepareAsync().GetAwaiter().GetResult();
                string server = new SqlConnectionStringBuilder(DbConfig.ConnectionString).DataSource;
                File.WriteAllText(log, $"Демонстрационная база готова. SQL Server — {server}.");
                return 0;
            }
            catch (Exception error)
            {
                File.WriteAllText(log, error.ToString());
                return 1;
            }
        }

        private static async Task PrepareAsync(IProgress<string>? progress = null)
        {
            using var master = await OpenMasterAsync();

            using var databaseLock = new SqlCommand(@"
                DECLARE @result int;
                EXEC @result = sys.sp_getapplock @Resource = N'BazaUchetDemo.Setup',
                    @LockMode = 'Exclusive', @LockOwner = 'Session', @LockTimeout = 180000;
                SELECT @result;", master) { CommandTimeout = 190 };
            if (await databaseLock.ExecuteScalarAsync() is not int result || result < 0)
                throw new InvalidOperationException("Демонстрационная база уже готовится. Повторите запуск после завершения.");

            using var exists = new SqlCommand(
                $"SELECT CASE WHEN DB_ID(N'{DbConfig.DemoDatabase}') IS NULL THEN 0 ELSE 1 END;", master);
            if (await exists.ExecuteScalarAsync() is 0)
            {
                using var create = new SqlCommand(
                    $"CREATE DATABASE [{DbConfig.DemoDatabase}] COLLATE Cyrillic_General_100_CI_AS;", master)
                {
                    CommandTimeout = 120
                };
                await create.ExecuteNonQueryAsync();
            }

            progress?.Report("Подготовка таблиц и справочников…");
            using var database = new SqlConnection(DbConfig.ConnectionString);
            await database.OpenAsync();

            using var schema = OpenResource("BazaUchetDev.sql");
            await RunScriptAsync(database, schema);

            if (await KladrIsReadyAsync(database))
                return;

            progress?.Report("Загрузка КЛАДР. Это выполняется при первом запуске…");
            using var compressed = OpenResource("KladrSeed.sql.zip");
            using var archive = new ZipArchive(compressed, ZipArchiveMode.Read);
            var entry = archive.GetEntry("KladrSeed.sql")
                ?? throw new InvalidDataException("В комплекте отсутствует файл КЛАДР.");
            using var seed = entry.Open();
            await LoadKladrAsync(database, seed, progress);

            if (!await KladrIsReadyAsync(database))
                throw new InvalidDataException("КЛАДР загружен не полностью.");
        }

        private static async Task<bool> KladrIsReadyAsync(SqlConnection connection)
        {
            using var command = new SqlCommand(@"
                SELECT CASE WHEN
                    (SELECT COUNT_BIG(*) FROM dbo.[КладрРегионы]) >= @regions AND
                    (SELECT COUNT_BIG(*) FROM dbo.[КладрНаселенныеПункты]) >= @localities AND
                    (SELECT COUNT_BIG(*) FROM dbo.[КладрУлицы]) >= @streets
                THEN 1 ELSE 0 END;", connection);
            command.Parameters.AddWithValue("@regions", ExpectedRegions);
            command.Parameters.AddWithValue("@localities", ExpectedLocalities);
            command.Parameters.AddWithValue("@streets", ExpectedStreets);
            return await command.ExecuteScalarAsync() is 1;
        }

        private static async Task<SqlConnection> OpenMasterAsync()
        {
            SqlException? localDbError = null;
            foreach (var (server, timeout) in new[] { (DbConfig.DemoServer, 25), ("localhost", 5), (@".\SQLEXPRESS", 5) })
            {
                var settings = new SqlConnectionStringBuilder(DbConfig.ConnectionString)
                {
                    DataSource = server,
                    InitialCatalog = "master",
                    Pooling = false,
                    ConnectTimeout = timeout
                };
                var connection = new SqlConnection(settings.ConnectionString);
                try
                {
                    await connection.OpenAsync();
                }
                catch (SqlException error)
                {
                    localDbError ??= error;
                    connection.Dispose();
                    continue;
                }
                DbConfig.UseDemoServer(server);
                return connection;
            }

            throw new InvalidOperationException(
                $"Не удалось подключиться к локальному SQL Server. Для показа можно установить SQL Server Express LocalDB. Код SQL — {localDbError?.Number}.",
                localDbError);
        }

        private static async Task LoadKladrAsync(SqlConnection connection, Stream script, IProgress<string>? progress)
        {
            using var command = connection.CreateCommand();
            command.CommandTimeout = 600;
            using var rows = new DataTable();
            rows.Columns.Add("ID", typeof(int));
            rows.Columns.Add("Название", typeof(string));
            int copied = 0;

            async Task FlushAsync()
            {
                if (rows.Rows.Count == 0)
                    return;

                using var bulk = new SqlBulkCopy(connection)
                {
                    DestinationTableName = "tempdb.." + rows.TableName,
                    BulkCopyTimeout = 120
                };
                foreach (DataColumn column in rows.Columns)
                    bulk.ColumnMappings.Add(column.ColumnName, column.ColumnName);

                await bulk.WriteToServerAsync(rows);
                copied += rows.Rows.Count;
                rows.Clear();
                progress?.Report($"Загрузка КЛАДР. Подготовлено адресов — {copied:N0}.");
            }

            await foreach (string batch in ReadBatchesAsync(script))
            {
                if (!batch.StartsWith("INSERT INTO #", StringComparison.Ordinal))
                {
                    await FlushAsync();
                    progress?.Report(copied == 0 ? "Подготовка таблиц КЛАДР…" : "Сохранение адресов в базе…");
                    command.CommandText = batch;
                    await command.ExecuteNonQueryAsync();
                    continue;
                }

                using var data = new StringReader(batch);
                var (tableName, parentColumn) = data.ReadLine() switch
                {
                    "INSERT INTO #Regions ([ID], [Название]) VALUES" => ("#Regions", null),
                    "INSERT INTO #Localities ([ID], [РегионId], [Название]) VALUES" => ("#Localities", "РегионId"),
                    "INSERT INTO #Streets ([ID], [НаселенныйПунктId], [Название]) VALUES" =>
                        ("#Streets", "НаселенныйПунктId"),
                    _ => throw new InvalidDataException("Неизвестный формат таблицы КЛАДР.")
                };

                if (rows.TableName != tableName)
                {
                    await FlushAsync();
                    if (rows.Columns.Count > 2)
                        rows.Columns.RemoveAt(2);
                    if (parentColumn is not null)
                        rows.Columns.Add(parentColumn, typeof(int));
                    rows.TableName = tableName;
                }

                while (data.ReadLine() is { } line)
                {
                    var match = AddressRow.Match(line);
                    if (!match.Success || match.Groups[2].Success != (parentColumn is not null))
                        throw new InvalidDataException("Не удалось прочитать строку адресного справочника.");

                    int id = int.Parse(match.Groups[1].ValueSpan, CultureInfo.InvariantCulture);
                    string name = match.Groups[3].Value.Replace("''", "'", StringComparison.Ordinal);
                    if (parentColumn is null)
                        rows.Rows.Add(id, name);
                    else
                        rows.Rows.Add(id, name, int.Parse(match.Groups[2].ValueSpan, CultureInfo.InvariantCulture));
                }

                if (rows.Rows.Count >= 20000)
                    await FlushAsync();
            }
            await FlushAsync();
        }

        private static async Task RunScriptAsync(SqlConnection connection, Stream script)
        {
            using var command = connection.CreateCommand();
            command.CommandTimeout = 600;
            await foreach (string batch in ReadBatchesAsync(script))
            {
                command.CommandText = batch;
                await command.ExecuteNonQueryAsync();
            }
        }

        private static async IAsyncEnumerable<string> ReadBatchesAsync(Stream script)
        {
            using var reader = new StreamReader(script);
            var batch = new StringBuilder();
            while (await reader.ReadLineAsync() is { } line)
            {
                if (line.Trim().Equals("GO", StringComparison.OrdinalIgnoreCase))
                {
                    if (batch.Length > 0)
                        yield return batch.ToString();
                    batch.Clear();
                }
                else
                {
                    batch.AppendLine(line == DatabaseGuard
                        ? $"IF DB_NAME() <> N'{DbConfig.DemoDatabase}'"
                        : line);
                }
            }
            if (batch.Length > 0 && !string.IsNullOrWhiteSpace(batch.ToString()))
                yield return batch.ToString();
        }

        private static Stream OpenResource(string name) =>
            typeof(DemoDatabase).Assembly.GetManifestResourceStream(name)
            ?? throw new InvalidDataException($"В комплекте отсутствует файл {name}.");
    }
}
#endif
