using MEDataApp.ViewModel;
using MEDataApp.ViewModel.SupAccountVM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace MEDataApp.View.AppWindows.AccountViews
{
    /// <summary>
    /// Interaction logic for HomePageProperties.xaml
    /// </summary>
    public partial class HomePageProperties : Window
    {
        public HomePageProperties()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext != null && DataContext is HomePagePropertiesVM vm)
            {
                vm.ErrorRequested += message => { MessageBox.Show(message); };
                vm.SaveRequested += Close;
                vm.Load();
            }
        }
    }
}
