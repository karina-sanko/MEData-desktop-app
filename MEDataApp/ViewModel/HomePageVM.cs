using MEDataApp.Interfaces;
using MEDataApp.Models.User;
using MEDataApp.MVVM;
using MEDataApp.Tools;
using MEDataApp.ViewModel.SupPainVM;
using System.Collections.ObjectModel;
using System.Windows;

namespace MEDataApp.ViewModel
{
    public class HomePageVM : ViewModelBase
    {
        private int idUser;
        private UserInfo infoUser;
        private DateTime selectedDate = DateTime.Now;
        private MentalMetricVM mentalMetricVM;
        private PhysioMetricVM physioMetricVM;
        private SymptomMetricVM symptomMetricVM;
        private GeneralPainVM generalPainVM;
        private HeadacheVM headacheVM;
        private ClassDataBase db;
        private Visibility isMentalVisible = Visibility.Collapsed;
        private Visibility isSymptomVisible = Visibility.Collapsed;
        private Visibility isGeneralPainVisible = Visibility.Collapsed;
        private Visibility isHeadacheVisible = Visibility.Collapsed;
        private INavigationService NavService { get; set; }


        public event Action<DateTime>? DateChanged;
        public event Action<string>? ErrorRequested;

        public RelayCommand NextDayCommand => new RelayCommand(execute => { NextDay(); });
        public RelayCommand PreviousDayCommand => new RelayCommand(execute => { PreviousDay(); });

        public ObservableCollection<PhysioMetricVM> PhysioMetricsVM { get; set; } = [];

        public UserInfo InfoUser
        {
            get => infoUser;
            set
            {
                infoUser = value;
                OnPropertyChanged();
            }
        }

        public PhysioMetricVM PhysioVMForHome
        {
            get => physioMetricVM;
            set
            {
                physioMetricVM = value;
                OnPropertyChanged();
            }
        }
        public MentalMetricVM MentalVMForHome
        {
            get => mentalMetricVM;
            set
            {
                mentalMetricVM = value;
                OnPropertyChanged();
            }
        }
        public SymptomMetricVM SymptomVMForHome
        {
            get => symptomMetricVM;
            set
            {
                symptomMetricVM = value;
                OnPropertyChanged();
            }
        }
        public GeneralPainVM GeneralPainVMForHome
        {
            get => generalPainVM;
            set
            {
                generalPainVM = value;
                OnPropertyChanged();
            }
        }
        public HeadacheVM HeadacheVMForHome
        {
            get => headacheVM;
            set
            {
                headacheVM = value;
                OnPropertyChanged();
            }
        }
        public DateTime SelectedDate
        {
            get => selectedDate;
            set
            {
                selectedDate = value;
                OnPropertyChanged();
                DateChanged?.Invoke(value);
            }
        }
        public Visibility IsMentalVisible
        {
            get => isMentalVisible;
            set
            {
                isMentalVisible = value;
                OnPropertyChanged();
            }
        }
        public Visibility IsSymptomVisible
        {
            get => isSymptomVisible;
            set
            {
                isSymptomVisible = value;
                OnPropertyChanged();
            }
        }
        public Visibility IsGeneralPainVisible
        {
            get => isGeneralPainVisible;
            set
            {
                isGeneralPainVisible = value;
                OnPropertyChanged();
            }
        }
        public Visibility IsHeadacheVisible
        {
            get => isHeadacheVisible;
            set
            {
                isHeadacheVisible = value;
                OnPropertyChanged();
            }
        }

        public HomePageVM(int idUser, INavigationService navigationService)
        {
            this.idUser = idUser;
            db = ClassDataBase.GetInstance();
            NavService = navigationService;
        }

        private void NextDay()
        {
            SelectedDate = SelectedDate.AddDays(1);
        }
        private void PreviousDay()
        {
            SelectedDate = SelectedDate.AddDays(-1);
        }
        public void Load()
        {
            LoadMetricData();
            LoadUserData();
        }

        private void LoadMetricData()
        {
            try
            {
                string query = $"SELECT MetricType FROM TBL_SelectedMetrics WHERE IdUser = '{idUser}';";

                var listSelectedMetric = db.ExecuteSingleColumnList(query);

                foreach (var item in listSelectedMetric)
                {
                    if (item == "Психічний стан")
                    {
                        IsMentalVisible = Visibility.Visible;
                        MentalVMForHome = new MentalMetricVM(idUser, NavService);
                        MentalVMForHome.ShowChosenDay(DateTime.Now);
                        DateChanged += MentalVMForHome.ShowChosenDay;
                    }
                    else if (item == "Симптоми")
                    {
                        IsSymptomVisible = Visibility.Visible;
                        SymptomVMForHome = new SymptomMetricVM(idUser, NavService);
                        SymptomVMForHome.ShowChosenDay(DateTime.Now);
                        DateChanged += SymptomVMForHome.ShowChosenDay;

                    }
                    else if (item == "Біль")
                    {
                        IsGeneralPainVisible = Visibility.Visible;
                        GeneralPainVMForHome = new GeneralPainVM(idUser);
                        GeneralPainVMForHome.ShowChosenDay(DateTime.Now);
                        DateChanged += GeneralPainVMForHome.ShowChosenDay;
                    }
                    else if (item == "Головний біль")
                    {
                        IsHeadacheVisible = Visibility.Visible;
                        HeadacheVMForHome = new HeadacheVM(idUser);
                        HeadacheVMForHome.ShowChosenDay(DateTime.Now);
                        DateChanged += HeadacheVMForHome.ShowChosenDay;

                    }
                    else
                    {
                        PhysioMetricVM vm = new PhysioMetricVM(idUser, NavService, item);
                        PhysioMetricsVM.Add(vm);
                        vm.ShowChosenDay(DateTime.Now);
                        DateChanged += vm.ShowChosenDay;

                    }
                }
            }
            catch(Exception ex)
            {
                ErrorRequested?.Invoke("На жаль, сталася помилка при завантаженні даних");
            }
        }

        private void LoadUserData()
        {
            try
            {
                string userQuery = $"SELECT UserName, UserBirthday, UserBloodType, UserSex, UserAvatar, UserColorAvatar FROM TBL_User WHERE IdUser = {idUser}";
                string intoleranseQuery = $"SELECT IdIntolerance, IntoleranceName  FROM TBL_Intolerance WHERE IdUser = {idUser}";

                Dictionary<string, object> notesDictionary = db.ExecuteDictionary(userQuery);
                List<Dictionary<string, object>> intoleranseDictionary = db.ExecuteListDictionary(intoleranseQuery);

                InfoUser = new UserInfo(notesDictionary);
                InfoUser.Id = idUser;

                foreach (var dict in intoleranseDictionary)
                {
                    InfoUser.UserIntoleranses.Add(new UserIntoleranse(dict));
                }
            }
            catch(Exception ex)
            {
                ErrorRequested?.Invoke("На жаль, сталася помилка при завантаженні даних");
            }
        }
    }
}
