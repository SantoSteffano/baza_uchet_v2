namespace baza_uchet
{
    internal static class DbConfig
    {
        private const string IntegratedSecurity = "Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";
#if DEMO_PACKAGE
        public const string DemoServer = @"(localdb)\MSSQLLocalDB";
        public const string DemoDatabase = "BazaUchetDemo";
        public static string ConnectionString { get; private set; } =
            "Server=" + DemoServer + ";Database=" + DemoDatabase + ";" + IntegratedSecurity;

        public static void UseDemoServer(string server) =>
            ConnectionString = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(ConnectionString)
            {
                DataSource = server
            }.ConnectionString;
#else
        public const string ConnectionString =
            "Server=localhost;Database=BazaUchetDev;" +
            IntegratedSecurity;
#endif
    }
}
