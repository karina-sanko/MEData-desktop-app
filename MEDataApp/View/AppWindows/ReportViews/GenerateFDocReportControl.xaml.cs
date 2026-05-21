using MEDataApp.ViewModel.SupReportVM;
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

namespace MEDataApp.View.AppWindows.ReportViews
{
    /// <summary>
    /// Interaction logic for GenerateFDocReportControl.xaml
    /// </summary>
    public partial class GenerateFDocReportControl : UserControl
    {
        public GenerateFDocReportControl()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext != null && DataContext is GenerateFDocReportVM vm)
            {
                vm.ErrorRequested += message => { MessageBox.Show(message); };
                vm.Load();
            }
        }
    }
}
