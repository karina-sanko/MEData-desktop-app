using MEDataApp.Enums;
using MEDataApp.View.AppWindows;
using MEDataApp.ViewModel;
using MEDataApp.ViewModel.SupPainVM;
using Microsoft.VisualBasic;
using System.DirectoryServices.ActiveDirectory;
using System.Windows;
using System.Windows.Controls;

namespace MEDataApp.View.UserControls
{
    /// <summary>
    /// Interaction logic for AccountButtonControl.xaml
    /// </summary>
    public partial class AccountButtonControl : UserControl
    {
        public AccountButtonControl()
        {
            InitializeComponent();

            DataContextChanged += (_, _) =>
            {
                DataInitialize();
            };
        }
        public AccountButtonControl(UserAccountButtonViewModel vm)
        {
            InitializeComponent();
            DataContext = vm;
        }


        private void TextSetting()
        {
            double avatarSize = this.Height - 10;

            if (avatarSize > 0)
            {
                borderAvatar.Height = avatarSize;
                borderAvatar.Width = avatarSize;
                tbAvatar.FontSize = avatarSize * 0.37;
            }
        }

        private void UserAccountButton_Loaded(object sender, RoutedEventArgs e)
        {
            TextSetting();
            btnAccount.SizeChanged += (s, args) => TextSetting();
        }

        private void DataInitialize()
        {
            if (DataContext != null && DataContext is UserAccountButtonViewModel vm)
            {
                vm.ErrorRequested += message => { MessageBox.Show(message); };
            }
        }
    }
}
