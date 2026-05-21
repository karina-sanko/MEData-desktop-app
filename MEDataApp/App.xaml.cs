using MEDataApp.Tools;
using MEDataApp.ViewModel;
using System.IO;
using System.Windows;

namespace MEDataApp
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            string dbPath = Path.GetFullPath(@"..\..\..\Data\MedDataBase");
            ClassDataBase.Initialize(dbPath);

            MainWindow window = new MainWindow
            {
                DataContext = new MainWindowViewModel(new NavigationService())
            };

            window.Show();
        }
    }
}
