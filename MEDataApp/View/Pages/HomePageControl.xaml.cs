using MEDataApp.ViewModel;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MEDataApp.View.Pages
{
    /// <summary>
    /// Interaction logic for HomePageControl.xaml
    /// </summary>
    public partial class HomePageControl : UserControl
    {
        public HomePageControl()
        {
            InitializeComponent();
        }

        private void DataInitialize()
        {
            if (DataContext != null && DataContext is HomePageVM vm)
            {
                vm.ErrorRequested += message => { MessageBox.Show(message); };
                vm.Load();
            }
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            DataContextChanged += (_, _) => { DataInitialize(); };
            DataInitialize();
        }
    }
}
