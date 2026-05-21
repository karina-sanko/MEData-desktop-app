using MEDataApp.ViewModel.SupPainVM;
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
    /// Interaction logic for AddHeadacheLocalityWindow.xaml
    /// </summary>
    public partial class AddHeadacheLocalityWindow : Window
    {
        public AddHeadacheLocalityWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is AddHeadacheLocalityVM vm)
            {
                vm.ErrorRequested += message => MessageBox.Show(message);
                vm.SaveRequested += () => Close();

                vm.LoadData();
            }
        }
    }
}
