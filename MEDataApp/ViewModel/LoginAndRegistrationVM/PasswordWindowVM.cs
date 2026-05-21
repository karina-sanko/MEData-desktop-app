using MEDataApp.Enums;
using MEDataApp.Interfaces;
using MEDataApp.Models.User;
using MEDataApp.MVVM;
using MEDataApp.Tools;

namespace MEDataApp.ViewModel.LoginAndRegistrationVM
{
    class PasswordWindowVM: ViewModelBase
    {
        private UserAccount account;
        private string password = string.Empty;

        public RelayCommand GoBackCommand => new RelayCommand(execute => { GoBack(); });
        public RelayCommand GoMainMenuCommand => new RelayCommand(execute => { GoMainMenu(); });
        public Action<string> ErrorRequested { get; set; }


        public UserAccount Account
        {
            get => account;
            set
            {
                account = value;
                OnPropertyChanged();
            }
        }
        public string CurrentPassword
        {
            get => password;
            set
            {
                password = value;
                OnPropertyChanged();
            }
        }

        private INavigationService NavService;

        public PasswordWindowVM(UserAccount userAccount, INavigationService navigationService)
        {
            Account = userAccount;
            NavService = navigationService;
        }

        private void GoBack()
        {
            NavService.NavigateWindowTo(Enums.AppWindow.Login, Account);
        }

        private void GoMainMenu()
        {
            ClassDataBase db = ClassDataBase.GetInstance();

            try
            {
                string password = db.Execute($"SELECT UserPassword FROM TBL_User WHERE IdUser = {Account.Id}");
                if (CurrentPassword == password)
                    
                {
                    NavService.NavigateWindowTo(AppWindow.MainMenu, Account);
                }
                else
                {
                    ErrorRequested?.Invoke("Введено неправильний пароль(");
                }
            }
            catch
            {
                ErrorRequested?.Invoke("Сталася помилка при отриманні даних");
            }
        }
    }
}
