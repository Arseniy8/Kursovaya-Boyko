using System.Windows;

namespace RepairApp
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Не закрывать приложение, пока окно входа закрывается
            ShutdownMode = ShutdownMode.OnExplicitShutdown;

            LoginWindow loginWindow = new LoginWindow();
            bool? dialogResult = loginWindow.ShowDialog();

            if (dialogResult != true || loginWindow.LoggedInUser == null)
            {
                Shutdown();
                return;
            }

            MainWindow mainWindow = new MainWindow(loginWindow.LoggedInUser);
            MainWindow = mainWindow;

            // Теперь приложение живёт, пока открыто главное окно
            ShutdownMode = ShutdownMode.OnMainWindowClose;
            mainWindow.Show();
        }
    }
}