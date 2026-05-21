using MEDataApp.Interfaces;
using MEDataApp.Models.HealthReports;
using MEDataApp.Models.PhysioMetrics;
using MEDataApp.MVVM;
using MEDataApp.Tools;
using System.Collections.ObjectModel;

namespace MEDataApp.ViewModel
{
    public class ReportPropertiesVM: ViewModelBase
    {
        private int idUser;
        private ClassDataBase db;
        private ObservableCollection<PhysioMetricType> physioMetricTypies = [];

        public ReportProperty Property { get; set; } = new ReportProperty();
        private INavigationService NavService { get; set; }

        public RelayCommand GenerateReportCommand => new RelayCommand(execute => { GenerateReport(); });
        public RelayCommand ToggleMetricCommand => new RelayCommand(ToggleMetric);

        public event Action<string>? ErrorRequested;
        public ObservableCollection<PhysioMetricType> PhysioMetricTypies
        {
            get => physioMetricTypies;
            set
            {
                physioMetricTypies = value;
                OnPropertyChanged();
            }
        }

        public ReportPropertiesVM(int idUser, INavigationService navigationService)
        {
            this.idUser = idUser;
            db = ClassDataBase.GetInstance();

            NavService = navigationService;
        }

        public void LoadCategories()
        {
            try
            {
                string query = "SELECT IdPMType, PMName FROM TBL_PhysioMetricType";

                var categoryDictionary = db.ExecuteListDictionary(query);

                PhysioMetricTypies.Clear();
                foreach (var dict in categoryDictionary)
                {
                    PhysioMetricTypies.Add(new PhysioMetricType(dict));
                }
            }
            catch
            {
                ErrorRequested?.Invoke("На жаль, сталася помилка при завантаженні даних");
            }
        }

        private void GenerateReport()
        {
            NavService.OpenSubWindow(Enums.AppSubWindow.ReportWindow, idUser, null, Property);
        }

        private void ToggleMetric(object execute)
        {
            if (execute is PhysioMetricType metric)
            { 
                if (Property.SelectedPhysioMetrics.Contains(metric))
                    Property.SelectedPhysioMetrics.Remove(metric);
                else
                    Property.SelectedPhysioMetrics.Add(metric);            
            }
        }
    }
}
