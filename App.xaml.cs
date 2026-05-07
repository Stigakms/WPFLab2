using System.Configuration;
using System.Data;
using System.Windows;

namespace WPFLab2
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var loginWindow = new LoginWindow();
            if (loginWindow.ShowDialog() == true)
            {
                var mainWindow = new MainWindow(loginWindow.LoggedUser);
                Application.Current.MainWindow = mainWindow;

                // 🔑 Закрываем приложение ТОЛЬКО когда пользователь закроет главное окно
                mainWindow.Closed += (s, args) => Current.Shutdown();

                mainWindow.Show();
            }
            else
            {
                Current.Shutdown();
            }
        }
    }

}
