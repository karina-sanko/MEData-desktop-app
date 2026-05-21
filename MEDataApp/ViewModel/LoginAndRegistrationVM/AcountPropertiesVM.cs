using MEDataApp.Enums;
using MEDataApp.Interfaces;
using MEDataApp.Models.User;
using MEDataApp.MVVM;
using MEDataApp.ViewModel.SupAccountVM;

namespace MEDataApp.ViewModel.LoginAndRegistrationVM
{
    public class AcountPropertiesVM: HomePagePropertiesVM
    {
        private INavigationService NavService;
        private UserAccount Account;

        public RelayCommand SkipCommand => new RelayCommand(execute => { SkipProperty(); });
        public new RelayCommand SavePropertyCommand => new RelayCommand(execute => { SaveProperty(); });

        public AcountPropertiesVM(UserAccount user, INavigationService navService) : base(user.Id)
        {
            this.NavService = navService;
            Account = user;
        }

        private void SkipProperty()
        {
            NavService.NavigateWindowTo(AppWindow.MainMenu, Account, NavService);
        }

        private void SaveProperty()
        {
            SaveProperties();
            NavService.NavigateWindowTo(AppWindow.MainMenu, Account, NavService);
        }
    }
}
