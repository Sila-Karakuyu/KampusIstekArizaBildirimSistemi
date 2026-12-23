namespace KampusIstekArizaBildirimSistemi
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Idle += (s, e) =>
            {
                if (!Application.OpenForms.Cast<Form>().Any(f => f.Visible)) Application.Exit();
            };
            Application.Run(new Girisekran());
        }
    }
}