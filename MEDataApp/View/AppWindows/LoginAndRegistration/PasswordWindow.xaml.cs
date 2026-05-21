using MEDataApp.ViewModel;
using MEDataApp.ViewModel.LoginAndRegistrationVM;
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

namespace MEDataApp.View.AppWindows.LoginAndRegistration
{
    /// <summary>
    /// Interaction logic for PasswordWindow.xaml
    /// </summary>
    public partial class PasswordWindow : Window
    {
        public PasswordWindow()
        {
            InitializeComponent();
            DataContextChanged += (_, _) =>
            {
                DataInitialize();
            };
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (sender is PasswordBox pb && DataContext is PasswordWindowVM vm)
            {
                vm.CurrentPassword = pb.Password;
            }
        }

        private void DataInitialize()
        {
            if (DataContext != null && DataContext is PasswordWindowVM vm)
            {
                vm.ErrorRequested += message => { MessageBox.Show(message); };
            }
        }
    }
}
