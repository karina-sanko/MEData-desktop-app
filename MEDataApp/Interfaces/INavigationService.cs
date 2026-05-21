using MEDataApp.Enums;
using MEDataApp.Models.User;
using MEDataApp.MVVM;

namespace MEDataApp.Interfaces
{
    public interface INavigationService
    {
        void NavigateWindowTo(AppWindow appWindow, UserAccount user, INavigationService? navService = null);
        void OpenSubWindow(AppSubWindow appWindow, int idUser, ViewModelBase? parentVM = null, object? supParameter = null, INavigationService? navService = null);
    }
}
