using MEDataApp.Interfaces;
using MEDataApp.MVVM;
using MEDataApp.ViewModel.SupPainVM;

namespace MEDataApp.ViewModel
{
    public class PainMetricVM: ViewModelBase
    {
        // Поля
        private int idUser;
        private ViewModelBase currentViewModel;
        public ViewModelBase CurrentViewModel
        {
            get => currentViewModel;
            set
            {
                currentViewModel = value;
                OnPropertyChanged();
            }
        }

        // Команди
        public RelayCommand ShowGeneralPainCommand => new RelayCommand(execute => { ShowGeneralPain(); });
        public RelayCommand ShowHeadacheCommand => new RelayCommand(execute => { ShowHeadache(); });


        public PainMetricVM(int idUser, INavigationService navService)
        {
            this.idUser = idUser;
            ShowGeneralPain();
        }

        private void ShowGeneralPain()
        {
            if(CurrentViewModel is not GeneralPainVM)
            { 
                CurrentViewModel = new GeneralPainVM(idUser);
            }
        }
        private void ShowHeadache()
        {
            if (CurrentViewModel is not HeadacheVM)
            {
                CurrentViewModel = new HeadacheVM(idUser);
            }
        }
    }
}
