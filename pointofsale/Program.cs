using pointofsale.Data;
using pointofsale.Forms;

namespace pointofsale
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            DatabaseHelper.InitializeDatabase();

            while (true)
            {
                using var loginForm = new LoginForm();
                if (loginForm.ShowDialog() == DialogResult.OK && loginForm.LoggedInEmployee != null)
                {
                    using var dashboard = new DashboardForm(loginForm.LoggedInEmployee);
                    var result = dashboard.ShowDialog();
                    if (result != DialogResult.Cancel) break;
                }
                else
                {
                    break;
                }
            }
        }
    }
}