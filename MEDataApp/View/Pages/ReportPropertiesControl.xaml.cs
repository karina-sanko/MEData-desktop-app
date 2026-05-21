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
    /// Interaction logic for ReportPropertiesControl.xaml
    /// </summary>
    public partial class ReportPropertiesControl : UserControl
    {
        public ReportPropertiesControl()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext != null && DataContext is ReportPropertiesVM vm)
            {
                vm.ErrorRequested += message => { MessageBox.Show(message); };
                vm.LoadCategories();
            }
        }
    }
}
