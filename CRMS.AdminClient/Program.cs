namespace CRMS.AdminClient
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            bool keepRunning = true;

            while (keepRunning)
            {
                using (LoginForm login = new LoginForm())
                {
                    // 1. Show Login
                    if (login.ShowDialog() == DialogResult.OK)
                    {
                        // 2. If login is successful, open Dashboard
                        using (AdminDashboard dashboard = new AdminDashboard())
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