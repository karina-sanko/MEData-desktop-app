using MEDataApp.ViewModel.SupPhysioVM;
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

namespace MEDataApp.View.AppWindows.PhysioViews
{
    /// <summary>
    /// Interaction logic for PhysioInfoWindow.xaml
    /// </summary>
    public partial class PhysioInfoWindow : Window
    {
        public PhysioInfoWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is PhysioInfoVM vm)
            {
                vm.ErrorRequested += message => MessageBox.Show(message, "Помилка");
                vm.SaveNoteRequested += () => Close();

                vm.LoadData();
            }
        }

        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            if (spDate != null)
            {
                spDate.Visibility = Visibility.Collapsed;
            }
        }

        private void CheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            spDate.Visibility = Visibility.Visible;
        }
    }
}
