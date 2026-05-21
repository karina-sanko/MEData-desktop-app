using MEDataApp.ViewModel.SupPainVM;
using MEDataApp.ViewModel.SupSymptomVM;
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

namespace MEDataApp.View.AppWindows.PainViews
{
    /// <summary>
    /// Interaction logic for AddPainTypeWindow.xaml
    /// </summary>
    public partial class AddPainTypeWindow : Window
    {
        public AddPainTypeWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is AddTypePainVM vm)
            {
                vm.ErrorRequested += message => MessageBox.Show(message);
                vm.SaveRequested += Close;

                vm.LoadData();
            }
        }
    }
}
