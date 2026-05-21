using MEDataApp.Enums;
using MEDataApp.Interfaces;
using MEDataApp.Models.User;
using MEDataApp.MVVM;
using MEDataApp.Tools;
using System.Collections.ObjectModel;
using System.Windows;

namespace MEDataApp.ViewModel
{
    public class MainWindowViewModel
    {
        public ObservableCollection<UserAccountButtonViewModel> UserAccountButtons { get; set; }
        private ClassDataBase db;
        private INavigationService NavService { get; set; }

        public RelayCommand AddNewAccountCommand => new RelayCommand(execute => { AddNewAccount(); });

        public MainWindowViewModel(INavigationService navService)
        {
            db = ClassDataBase.GetInstance();
            UserAccountButtons = [];
            NavService = navService;

            LoadUserAccount();

        }

        private void LoadUserAccount()
        {
            List<Dictionary<string, object>> users = new List<Dictionary<string, object>>();
            try
            {
                users = db.ExecuteListDictionary("SELECT IdUser, UserName, UserAvatar, UserColorAvatar FROM TBL_User");
            }
            catch (Exception ex)
            {
                MessageBox.Show("На жаль, сталася помилка. Не можливо отримати дані");
            }

            foreach (Dictionary<string, object> user in users)
            {
                try
                {
                    UserAccountButtonViewModel userAccountButton = new UserAccountButtonViewModel(new UserAccount(user), NavService);
                    userAccountButton.Height = 70;
                    userAccountButton.Margin = new Thickness(2);
                    UserAccountButtons.Add(userAccountButton);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("На жаль, сталася помилка. Не можливо завантажити дані про акаунт");
                }
            }
        }
        private void AddNewAccount()
        {
            NavService.NavigateWindowTo(AppWindow.Registration, null);
        }
    }
}
