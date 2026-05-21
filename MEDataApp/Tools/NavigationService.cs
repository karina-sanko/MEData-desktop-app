using MEDataApp.Enums;
using MEDataApp.Interfaces;
using MEDataApp.Models.User;
using MEDataApp.MVVM;
using MEDataApp.View.AppWindows;
using MEDataApp.View.AppWindows.AccountViews;
using MEDataApp.View.AppWindows.LoginAndRegistration;
using MEDataApp.View.AppWindows.MentalStateViews;
using MEDataApp.View.AppWindows.PainViews;
using MEDataApp.View.AppWindows.PhysioViews;
using MEDataApp.View.AppWindows.ReportViews;
using MEDataApp.View.AppWindows.SymptomsViews;
using MEDataApp.ViewModel;
using MEDataApp.ViewModel.LoginAndRegistrationVM;
using MEDataApp.ViewModel.SupAccountVM;
using MEDataApp.ViewModel.SupMentalStateVM;
using MEDataApp.ViewModel.SupPainVM;
using MEDataApp.ViewModel.SupPhysioVM;
using MEDataApp.ViewModel.SupReportVM;
using MEDataApp.ViewModel.SupSymptomVM;
using System.Windows;

namespace MEDataApp.Tools
{
    public class NavigationService : INavigationService
    {
        public void NavigateWindowTo(AppWindow appWindow, UserAccount user, INavigationService? navService = null)
        {
            Window currentWindow = null;

            foreach (Window win in Application.Current.Windows)
            {
                if (win.IsActive)
                {
                    currentWindow = win;
                    break;
                }
            }

            if (navService == null)
            {
                navService = this;
            }

            switch (appWindow)
            {
                case AppWindow.MainMenu:
                    var mainMenuWindow = new MainMenuWindow();
                    mainMenuWindow.DataContext = new MainMenuWindowViewModel(user.Id, navService);
                    mainMenuWindow.Show();
                    break;
                case AppWindow.Login:
                    var loginWindow = new MainWindow();
                    loginWindow.DataContext = new MainWindowViewModel(navService);
                    loginWindow.Show();
                    break;
                case AppWindow.PasswordW:
                    var pWindow = new PasswordWindow();
                    pWindow.DataContext = new PasswordWindowVM(user, navService);
                    pWindow.Show();
                    break;
                case AppWindow.Registration:
                    var rWindow = new RegistrationInfoUserWindow();
                    rWindow.DataContext = new RegistrationInfoUserVM(navService);
                    rWindow.Show();
                    break;
                case AppWindow.Settings:
                    var sWindow = new AcountPropertiesWindow();
                    sWindow.DataContext = new AcountPropertiesVM(user, navService);
                    sWindow.Show();
                    break;
            }

            currentWindow?.Close();
        }

        public void OpenSubWindow(AppSubWindow appWindow, int idUser, ViewModelBase? parentVM = null, object? supParameter = null, INavigationService? navService = null)
        {
            if (navService == null)
            {
                navService = this;
            }

            switch (appWindow)
            {
                case AppSubWindow.MentalMetricInfo:
                    {
                        var window = new MentalStateInfoWindow();
                        window.DataContext = new MentalStateInfoVM(idUser, navService, parentVM, supParameter);
                        window.ShowDialog();
                        break;
                    }
                case AppSubWindow.AddMentalCriteria:
                    {
                        var window = new AddMentalCriteriaWindow();
                        window.DataContext = new AddMentalCriteriaVM(idUser, parentVM);
                        window.ShowDialog();
                        break;
                    }
                case AppSubWindow.SymptomInfo:
                    {
                        var window = new SymptomInfoWindow();
                        window.DataContext = new SymptomInfoVM(idUser, navService, parentVM, supParameter);
                        window.ShowDialog();
                        break;
                    }
                case AppSubWindow.AddSymptomTags:
                    {
                        var window = new AddTagSymptomWindow();
                        window.DataContext = new AddTagSymptomVM(idUser, parentVM, supParameter);
                        window.ShowDialog();
                        break;
                    }
                case AppSubWindow.PainInfo:
                    {
                        var window = new GeneralPainInfoWindow();
                        window.DataContext = new GeneralPainInfoVM(idUser, navService, parentVM, supParameter);
                        window.ShowDialog();
                        break;
                    }
                case AppSubWindow.AddPain:
                    {
                        var window = new AddPainTypeWindow();
                        window.DataContext = new AddTypePainVM(idUser, parentVM, supParameter);
                        window.ShowDialog();
                        break;
                    }
                case AppSubWindow.HeadacheInfo:
                    {
                        var window = new HeadacheInfoWindow();
                        window.DataContext = new HeadacheInfoVM(idUser, navService, parentVM, supParameter);
                        window.ShowDialog();
                        break;
                    }
                case AppSubWindow.AddHeadache:
                    {
                        var window = new AddHeadacheLocalityWindow();
                        window.DataContext = new AddHeadacheLocalityVM(idUser, parentVM, supParameter);
                        window.ShowDialog();
                        break;
                    }
                case AppSubWindow.PhysioInfo:
                    {
                        var window = new PhysioInfoWindow();
                        window.DataContext = new PhysioInfoVM(idUser, navService, parentVM, supParameter);
                        window.ShowDialog();
                        break;
                    }
                case AppSubWindow.ReportWindow:
                    {
                        var window = new ReportWindow();
                        window.DataContext = new ReportContainerVM(idUser, supParameter);
                        window.ShowDialog();
                        break;
                    }
                case AppSubWindow.HomePageProperties:
                    {
                        var window = new HomePageProperties();
                        window.DataContext = new HomePagePropertiesVM(idUser);
                        window.ShowDialog();
                        break;
                    }
                case AppSubWindow.UserAccount:
                    {
                        var window = new AccountInfoWindow();
                        window.DataContext = new AccountInfoVM(idUser, navService);
                        window.ShowDialog();
                        break;
                    }
                case AppSubWindow.EditUserAccount:
                    {
                        var window = new RegistrationInfoUserWindow();
                        window.DataContext = new RegistrationInfoUserVM(navService, parentVM, supParameter);
                        window.Show();
                        break;
                    }
                case AppSubWindow.BadHabitInfo:
                    {
                        var window = new AddSubAccountInfo();
                        window.DataContext = new AddBadHabitsVM(idUser, parentVM);
                        window.Show();
                        break;
                    }
                case AppSubWindow.IntoleranseInfo:
                    {
                        var window = new AddSubAccountInfo();
                        window.DataContext = new AddIntoleranseVM(idUser, parentVM);
                        window.Show();
                        break;
                    }
                case AppSubWindow.SicknessInfo:
                    {
                        var window = new AddSubAccountInfo();
                        window.DataContext = new AddSicnessesVM(idUser, parentVM);
                        window.Show();
                        break;
                    }
            }
        }
    }
}
