using System.Configuration;
using System.Data;
using System.Windows;

namespace BooksDbWPF
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        readonly MainWindow _mainWindow;

        public App(MainWindow mainWindow)
        {
            _mainWindow = mainWindow;
        }
		protected override void OnStartup(StartupEventArgs e)
		{
            _mainWindow.Show();
		}
    }

}
