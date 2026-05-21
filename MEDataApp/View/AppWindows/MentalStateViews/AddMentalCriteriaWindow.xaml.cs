using MEDataApp.View.AppWindows.AccountViews;
using MEDataApp.ViewModel;
using MEDataApp.ViewModel.SupMentalStateVM;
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

namespace MEDataApp.View.AppWindows.MentalStateViews
{
    /// <summary>
    /// Interaction logic for AddMentalCriteriaWindow.xaml
    /// </summary>
    public partial class AddMentalCriteriaWindow : Window
    {
        public AddMentalCriteriaWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext != null && DataContext is AddMentalCriteriaVM vm)
            {
                vm.ErrorRequested += message => { MessageBox.Show(message); };
                vm.ConfirmationRequested += message => 
                { return ConfirmationMessageBox.Show("Цей критерій зміниться для всіх записів. Ви впевнені?"); };
            }
        }
    }
}
