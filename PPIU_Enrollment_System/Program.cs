namespace PPIU_Enrollment_System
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
            ThemeManager.Initialize();

            while (true)
            {
                using var login = new LoginForm();

                if (login.ShowDialog() != DialogResult.OK || login.AuthenticatedUser is null)
                    break;

                using var dashboard = new DashboardForm(login.AuthenticatedUser);
                dashboard.ShowDialog();
            }
        }
    }
}
