#if DEMO_PACKAGE
using System.IO.Compression;
using System.Text;
using Microsoft.Data.SqlClient;

namespace baza_uchet
{
    internal static class DemoDatabase
    {
        private const string DatabaseGuard = "IF DB_NAME() <> N'BazaUchetDev'";
        private const int ExpectedRegions = 90;
        private const int ExpectedLocalities = 239670;
        private const int ExpectedStreets = 1970508;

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

            using var exists = new SqlCommand($"SELECT DB_ID(N'{DbConfig.DemoDatabase}');", master);
            if (await exists.ExecuteScalarAsync() is not int)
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
            await RunScriptAsync(database, seed, progress);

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

        private static async Task RunScriptAsync(SqlConnection connection, Stream script, IProgress<string>? progress = null)
        {
            using var reader = new StreamReader(script);
            using var command = connection.CreateCommand();
            command.CommandTimeout = 600;
            var batch = new StringBuilder();
            int batches = 0;

            while (await reader.ReadLineAsync() is { } line)
            {
                if (line.Trim().Equals("GO", StringComparison.OrdinalIgnoreCase))
                {
                    if (batch.Length > 0)
                    {
                        command.CommandText = batch.ToString();
                        await command.ExecuteNonQueryAsync();
                        batch.Clear();
                        if (++batches % 100 == 0)
                            progress?.Report($"Загрузка КЛАДР. Выполнено пакетов — {batches}.");
                    }
                    continue;
                }

                batch.AppendLine(line == DatabaseGuard
                    ? $"IF DB_NAME() <> N'{DbConfig.DemoDatabase}'"
                    : line);
            }

            if (batch.Length > 0 && !string.IsNullOrWhiteSpace(batch.ToString()))
            {
                command.CommandText = batch.ToString();
                await command.ExecuteNonQueryAsync();
            }
        }

        private static Stream OpenResource(string name) =>
            typeof(DemoDatabase).Assembly.GetManifestResourceStream(name)
            ?? throw new InvalidDataException($"В комплекте отсутствует файл {name}.");
    }
}
#endif
