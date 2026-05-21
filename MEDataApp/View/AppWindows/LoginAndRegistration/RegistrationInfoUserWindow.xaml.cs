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
    /// Interaction logic for RegistrationInfoUserWindow.xaml
    /// </summary>
    public partial class RegistrationInfoUserWindow : Window
    {
        public RegistrationInfoUserWindow()
        {
            InitializeComponent();

            DataContextChanged += (_, _) =>
            {
                if (DataContext is RegistrationInfoUserVM vm)
                {
                    vm.ErrorRequested += (message) => MessageBox.Show(message);
                    vm.LoadPassword();
                    vm.SaveRequested += Close;
                }
            };
        }
    }
}
