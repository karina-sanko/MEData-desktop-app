using MEDataApp.MVVM;
using MEDataApp.ViewModel.SupMentalStateVM;
using MEDataApp.ViewModel.SupSymptomVM;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Metadata.Edm;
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

namespace MEDataApp.View.AppWindows.SymptomsViews
{
    /// <summary>
    /// Interaction logic for SymptomInfoWindow.xaml
    /// </summary>
    public partial class SymptomInfoWindow : Window
    {
        public SymptomInfoWindow()
        {
            InitializeComponent();
        }
        public SymptomInfoWindow(ViewModelBase vm)
        {
            InitializeComponent();
            DataContext = vm;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is SymptomInfoVM vm)
            {
                vm.ErrorRequested += message => MessageBox.Show(message);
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
