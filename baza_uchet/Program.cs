namespace baza_uchet
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static int Main(string[] args)
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            using (var auth = new formAuth())
            {
                if (auth.ShowDialog() != DialogResult.OK)
                    return 0;
            }

            Application.Run(new formMain());
            return 0;
        }
    }
}
