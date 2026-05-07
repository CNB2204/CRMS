namespace CRMS.CustomerClient
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);

            bool keepRunning = true;

            while (keepRunning)
            {
                using (LoginForm login = new LoginForm())
                {
                    // 1. Show Login
                    if (login.ShowDialog() == DialogResult.OK)
                    {
                        // 2. If login is successful, open Dashboard
                        using (CustomerDashboard dashboard = new CustomerDashboard())
                        {
                            DialogResult dashResult = dashboard.ShowDialog();

                            // 3. If they clicked Logout (Retry), the loop continues
                            if (dashResult != DialogResult.Retry)
                            {
                                keepRunning = false; // They closed the app normally
                            }
                        }
                    }
                    else
                    {
                        keepRunning = false; // They clicked 'X' or Cancel on Login
                    }
                }
            }
        }
    }
}