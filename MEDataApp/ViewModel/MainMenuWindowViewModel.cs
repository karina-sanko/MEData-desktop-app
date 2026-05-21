using MEDataApp.Interfaces;
using MEDataApp.MVVM;
using System.Windows;

namespace MEDataApp.ViewModel
{
    public class MainMenuWindowViewModel : ViewModelBase
    {
        private int idUser;
        private ViewModelBase currentViewModel;
        private INavigationService NavService { get; set; }

        public ViewModelBase CurrentViewModel
        {
            get => currentViewModel;
            set
            {
                currentViewModel = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsVisibleHomePropertiesBTN));
            }
        }
        public RelayCommand OpenHomePageCommand => new RelayCommand(execute => { OpenHomePage(); });
        public RelayCommand OpenPhysioMetricPageCommand => new RelayCommand(execute => { OpenPhysioMetricPage(); });
        public RelayCommand OpenMentalMetricPageCommand => new RelayCommand(execute => { OpenMentalMetricPage(); });
        public RelayCommand OpenSymptomPageCommand => new RelayCommand(execute => { OpenSymptomPage(); });
        public RelayCommand OpenPainPageCommand => new RelayCommand(execute => { OpenPainPage(); });
        public RelayCommand OpenReportPageCommand => new RelayCommand(execute => { OpenReportPage(); });
        public RelayCommand OpenHomePagePropertiesCommand => new RelayCommand(execute => { OpenHomePageProperties(); });
        public RelayCommand OpenUserAccountCommand => new RelayCommand(execute => { OpenUserAccount(); });

        public Visibility IsVisibleHomePropertiesBTN
        {
            get
            {
                if (currentViewModel is HomePageVM)
                    return Visibility.Visible;

                return Visibility.Hidden;
            }
        }

        private void OpenHomePage()
        {
            CurrentViewModel = new HomePageVM(idUser, NavService);
        }

        private void OpenPhysioMetricPage()
        {
            if (CurrentViewModel is PhysioMetricVM)
                return;

            CurrentViewModel = new PhysioMetricVM(idUser, NavService);
        }

        private void OpenMentalMetricPage()
        {
            if (CurrentViewModel is MentalMetricVM)
                return;

            CurrentViewModel = new MentalMetricVM(idUser, NavService);
        }

        private void OpenSymptomPage()
        {
            if (CurrentViewModel is SymptomMetricVM)
                return;

            CurrentViewModel = new SymptomMetricVM(idUser, NavService);
        }

        private void OpenPainPage()
        {
            if (CurrentViewModel is PainMetricVM)
                return;

            CurrentViewModel = new PainMetricVM(idUser, NavService);
        }

        private void OpenReportPage()
        {
            if (CurrentViewModel is ReportPropertiesVM)
                return;

            CurrentViewModel = new ReportPropertiesVM(idUser, NavService);
        }
        private void OpenHomePageProperties()
        {
            NavService.OpenSubWindow(Enums.AppSubWindow.HomePageProperties, idUser);

            OpenHomePage();
        }
        private void OpenUserAccount()
        {
            NavService.OpenSubWindow(Enums.AppSubWindow.UserAccount, idUser);

            if(CurrentViewModel is HomePageVM)
            {
                OpenHomePage();
            }
        }

        public MainMenuWindowViewModel(int idUser, INavigationService navService)
        {
            this.idUser = idUser;
            NavService = navService;
            OpenHomePage();
        }
    }
}
