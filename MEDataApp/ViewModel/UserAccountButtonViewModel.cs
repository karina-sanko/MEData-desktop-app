using MEDataApp.Enums;
using MEDataApp.Interfaces;
using MEDataApp.Models.User;
using MEDataApp.MVVM;
using MEDataApp.Tools;
using System.Windows;

namespace MEDataApp.ViewModel
{
    public class UserAccountButtonViewModel : ViewModelBase
    {
        private Thickness margin;
        private double height;
        private UserAccount account;

        public UserAccount Account
        {
            get => account;
            set
            {
                account = value;
                OnPropertyChanged();
            }
        }

        public Thickness Margin
        {
            get => margin;
            set
            {
                margin = value;
                OnPropertyChanged();
            }
        }
        public double Height
        {
            get => height;
            set
            {
                height = value;
                OnPropertyChanged();
            }
        }

        public RelayCommand ClickAccountCommand => new RelayCommand(execute => { OpenHomePage(); });
        INavigationService NavService { get; set; }
        public Action<string> ErrorRequested { get; set; }

        public UserAccountButtonViewModel(UserAccount userAccount, INavigationService navigationService)
        {
            Account = userAccount;
            NavService = navigationService;
        }

        // Якщо є пароль - перейти до його введення, якщо немає - вхід у застосунок
        private void OpenHomePage()
        {
            ClassDataBase db = ClassDataBase.GetInstance();

            try
            {
                if (string.IsNullOrEmpty(
                    db.Execute($"SELECT UserPassword FROM TBL_User WHERE IdUser = {Account.Id}")))
                {
                    NavService.NavigateWindowTo(AppWindow.MainMenu, Account, NavService);
                }
                else
                {
                    NavService.NavigateWindowTo(AppWindow.PasswordW, Account, NavService);
                }
            }
            catch
            {
                ErrorRequested?.Invoke("Сталася помилка при отриманні даних");
            }
        }
    }
}
