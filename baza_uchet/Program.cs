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
#if DEMO_PACKAGE
            if (args is ["--prepare-demo"])
                return DemoDatabase.PrepareFromCommandLine();
#endif
#if DEMO_VERIFICATION
            if (args is ["--verify-demo"])
                return DemoVerification.Run();
#endif
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

#if DEMO_PACKAGE
            if (!DemoDatabase.ShowPreparation())
                return 1;
#endif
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
