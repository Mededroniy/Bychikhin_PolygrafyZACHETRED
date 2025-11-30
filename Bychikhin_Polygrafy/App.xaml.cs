using System.Windows;

namespace Bychikhin_Polygrafy
{
    public partial class App : Application
    {
        private void Application_Startup(object sender, StartupEventArgs e)
        {
          
            var loginWindow = new LoginWindow();
            loginWindow.Show();
        }
    }
}