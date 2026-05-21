using MEDataApp.Interfaces;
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

namespace MEDataApp.View.AppWindows.AccountViews
{
    /// <summary>
    /// Interaction logic for AddSubAccountInfo.xaml
    /// </summary>
    public partial class AddSubAccountInfo : Window
    {
        public AddSubAccountInfo()
        {
            InitializeComponent();

            DataContextChanged += (_, _) =>
            {
                if (DataContext is IAddSupInfoUserVM vm)
                {
                    vm.ErrorRequested += (message) => MessageBox.Show(message);
                    vm.Load();
                }
            };
        }


    }
}
