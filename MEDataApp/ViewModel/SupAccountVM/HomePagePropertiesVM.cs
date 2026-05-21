using MEDataApp.Models.PhysioMetrics;
using MEDataApp.MVVM;
using MEDataApp.Tools;
using System.Collections.ObjectModel;

namespace MEDataApp.ViewModel.SupAccountVM
{
    public class HomePagePropertiesVM: ViewModelBase
    {
        private int idUser;
        private ClassDataBase db;
        private ObservableCollection<PhysioMetricType> physioMetricTypies = [];
        private bool iMentalStateChecked { get; set; } = false;
        private bool iSymptomChecked { get; set; } = false;
        private bool iPainChecked { get; set; } = false;
        private bool iHeadacheChecked { get; set; } = false;

        public RelayCommand SavePropertyCommand => new RelayCommand(execute => { SaveProperties(); });

        public event Action<string>? ErrorRequested;
        public event Action? SaveRequested;

        public bool IsMentalStateChecked
        {
            get => iMentalStateChecked;
            set
            {
                iMentalStateChecked = value;
                OnPropertyChanged();
            }
        }
        public bool IsSymptomChecked
        {
            get => iSymptomChecked;
            set
            {
                iSymptomChecked = value;
                OnPropertyChanged();
            }
        }
        public bool IsPainChecked
        {
            get => iPainChecked;
            set
            {
                iPainChecked = value;
                OnPropertyChanged();
            }
        }
        public bool IsHeadacheChecked
        {
            get => iHeadacheChecked;
            set
            {
                iHeadacheChecked = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<PhysioMetricType> PhysioMetricTypies
        {
            get => physioMetricTypies;
            set
            {
                physioMetricTypies = value;
                OnPropertyChanged();
            }
        }
        public HomePagePropertiesVM(int idUser)
        {
            this.idUser = idUser;
            db = ClassDataBase.GetInstance();
        }

        public void Load()
        {
            LoadCategories();
            LoadProperties();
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

        public void LoadProperties()
        {
            try
            {
                string query = $"SELECT MetricType FROM TBL_SelectedMetrics WHERE IdUser = '{idUser}';";

                var listSelectedMetric = db.ExecuteSingleColumnList(query);

                foreach (var item in listSelectedMetric)
                {
                    if (item == "Психічний стан")
                        IsMentalStateChecked = true;
                    else if (item == "Симптоми")
                        IsSymptomChecked = true;
                    else if (item == "Біль")
                        IsPainChecked = true;
                    else if (item == "Головний біль")
                        IsHeadacheChecked = true;
                    else
                    {
                        var metric = PhysioMetricTypies.FirstOrDefault(type => type.PMName == item);
                        if (metric != null)
                        {
                            metric.IsSelected = true;
                        }
                    }
                }
            }
            catch
            {
                ErrorRequested?.Invoke("На жаль, сталася помилка при завантаженні даних");
            }
        }

        public void SaveProperties()
        {
            string deleteQuery = $"DELETE FROM TBL_SelectedMetrics WHERE IdUser = '{idUser}';";   
            string insertQuery = "INSERT INTO TBL_SelectedMetrics (`IdUser`, `MetricType`) VALUES";
            bool isAdd = false;

            if (IsMentalStateChecked)
            {
                insertQuery += $" ('{idUser}', 'Психічний стан'),";
                isAdd = true;
            }

            if (IsSymptomChecked)
            {
                isAdd = true;
                insertQuery += $" ('{idUser}', 'Симптоми'),";
            }

            if (IsPainChecked)
            {
                isAdd = true;
                insertQuery += $" ('{idUser}', 'Біль'),";
            }

            if (IsHeadacheChecked)
            {
                isAdd = true;
                insertQuery += $"('{idUser}', 'Головний біль'),";
            }

            foreach(var item in PhysioMetricTypies)
            {
                if (item.IsSelected)
                {
                    insertQuery += $" ('{idUser}', '{item.PMName}'),";
                    isAdd = true;
                }
            }

            if(isAdd)
            {
                insertQuery = insertQuery.Remove(insertQuery.Length - 1);
            }

            try
            {
                db.ExecuteNonQuery(deleteQuery);
                db.ExecuteNonQuery(insertQuery);

                SaveRequested?.Invoke();
            }
            catch
            {
                ErrorRequested?.Invoke("На жаль, сталася помилка при завантаженні даних");
            }
        }
    }
}
