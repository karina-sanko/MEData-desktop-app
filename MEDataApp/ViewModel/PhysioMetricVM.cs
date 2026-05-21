using MEDataApp.Interfaces;
using MEDataApp.Models.PhysioMetrics;
using MEDataApp.MVVM;
using MEDataApp.Tools;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;

namespace MEDataApp.ViewModel
{
    public class PhysioMetricVM : ViewModelBase
    {
        // Поля
        private int idUser;
        private ClassDataBase db;
        private string startQuery = $"SELECT LPN.IdListPropertyNote, LPN.Comments, LPN.NoteDate, PMT.IdPMType " +
                    "FROM TBL_ListPropertyNote LPN JOIN TBL_PropertyNote PN USING(IdListPropertyNote) " +
                    "JOIN TBL_PhysioMetricProperty PMP USING(IdPMProperty) " +
                    "JOIN TBL_PhysioMetricType PMT USING(IdPMType) ";
        private string startPropertiesQuery = $"SELECT IdPMProperty, PMPropertyName, PMUnit, IdPropertyNote, IdPMProperty, IdListPropertyNote, Point" +
            $" FROM TBL_ListPropertyNote JOIN TBL_PropertyNote USING(IdListPropertyNote) JOIN TBL_PhysioMetricProperty USING(IdPMProperty)";
        private PhysioNote selectedPhysioState;
        private PhysioMetricType currentCategory;
        private DateTime selectedDate = DateTime.Now;

        // Команди
        public RelayCommand SearchDateCommand => new RelayCommand(execute => { ScrollToDate(); });
        public RelayCommand ShowWeekStateCommand => new RelayCommand(execute => { ShowWeekState(); });
        public RelayCommand ShowMonthStateCommand => new RelayCommand(execute => { ShowMonthState(); });
        public RelayCommand ShowAllStateCommand => new RelayCommand(execute => { ShowAllState(); });
        public RelayCommand AddNewNoteCommand => new RelayCommand(execute => { AddNewNote(); });
        public RelayCommand EditNoteCommand => new RelayCommand(execute => { EditOldNote(); });
        public RelayCommand ClickTypeCommand => new RelayCommand(execute => { ChangeCategory(execute, ShowWeekState);});

        // Події
        public event Action<object>? SearchDateRequested;
        public event Action<string>? ErrorRequested;
        public event Action? CategoryChanged;

        private ObservableCollection<PhysioMetricType> physioMetricTypies = new();
        public ObservableCollection<PhysioMetricType> PhysioMetricTypies
        {
            get => physioMetricTypies;
            set
            {
                physioMetricTypies = value;
                OnPropertyChanged();
            }
        }
        public ObservableCollection<PhysioNote> PhysioNotes { get; set; } = [];

        // Властивості
        private INavigationService NavService { get; set; }
        public ICollectionView PhysioMetricView { get; set; }
        public DateTime SelectedDate
        {
            get => selectedDate;
            set
            {
                selectedDate = value;
                OnPropertyChanged();
            }
        }
        public PhysioNote SelectedPhysioState
        {
            get => selectedPhysioState;
            set
            {
                selectedPhysioState = value;
                OnPropertyChanged();
            }
        }
        public PhysioMetricType CurrentCategory
        {
            get => currentCategory;
            set
            {
                currentCategory = value;
                OnPropertyChanged();
                CategoryChanged?.Invoke();
            }
        }

        public PhysioMetricVM(int idUser, INavigationService navigationService, string? category = null)
        {
            this.idUser = idUser;

            db = ClassDataBase.GetInstance();

            PhysioNotes.Add(new PhysioNote { NoteDate = DateTime.MinValue, Id = -1 });

            PhysioMetricView = CollectionViewSource.GetDefaultView(PhysioNotes);

            PropertyGroupDescription groupDescription = new PropertyGroupDescription("StringNoteDate");
            PhysioMetricView.GroupDescriptions.Add(groupDescription);

            NavService = navigationService;
            LoadCategories();

            if (category != null)
            {
                var metric = PhysioMetricTypies.FirstOrDefault(type => type.PMName == category);
                if (metric != null)
                {
                    currentCategory = metric;
                }
            }
        }

        public void Load()
        {
            if (PhysioMetricTypies.Count > 0)
            {
                CurrentCategory = PhysioMetricTypies[0];
                ShowWeekState();
            }
        }

        private void LoadCategories()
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

        private void ChangeCategory(object execute, Action callback)
        {
            if (execute is PhysioMetricType type)
            {
                CurrentCategory = type;

                callback();
            }
        }

        // Відкриття інших вікон
        private void AddNewNote()
        {
            NavService.OpenSubWindow(Enums.AppSubWindow.PhysioInfo, idUser, this, CurrentCategory);
        }
        private void EditOldNote()
        {
            NavService.OpenSubWindow(Enums.AppSubWindow.PhysioInfo, idUser, this, SelectedPhysioState);
        }
        public void GetNote(PhysioNote state)
        {
            PhysioNotes.Add(state);
            SortCollection();
        }

        // Завантаження даних
        private void LoadPhysioNote(string query)
        {
            try
            {
                var notesDictionary = db.ExecuteListDictionary(query);

                PhysioNotes.Clear();
                foreach (var dict in notesDictionary)
                {
                    var note = new PhysioNote(dict);
                    note.DateChanged += (s, e) => SortCollection();
                    PhysioNotes.Add(note);
                }
                SortCollection();

                foreach (var note in PhysioNotes)
                {
                    string queryPain = startPropertiesQuery + $" WHERE IdListPropertyNote = {note.Id};";
                    var painList = db.ExecuteListDictionary(queryPain);
                    note.PhysioProperties.Clear();
                    foreach (var dp in painList)
                    {
                        note.PhysioProperties.Add(new PhysioProperty(dp));
                    }
                }
            }
            catch
            {
                ErrorRequested?.Invoke("На жаль, сталася помилка при завантаженні даних");
            }
        }

        public void ShowChosenDay(DateTime date)
        {
            try
            {
                DateTime start = date.Date.AddDays(1);
                DateTime end = date.Date;
                string query = startQuery + $" WHERE PMT.IdPMType = {CurrentCategory.IdPMType} AND IdUser = {idUser} AND NoteDate < '{start:yyyy-MM-dd}' AND NoteDate > '{end:yyyy-MM-dd}' " +
                    $"GROUP BY LPN.IdListPropertyNote, LPN.Comments, LPN.NoteDate ORDER BY LPN.NoteDate DESC;";
                LoadPhysioNote(query);
            }
            catch
            {
                ErrorRequested?.Invoke("Помилка при зверненні до бази даних");
                return;
            }
        }
        private void ShowWeekState()
        {
            try
            {
                DateTime start = DateTime.Now.AddDays(1);
                DateTime end = DateTime.Now.AddDays(-7);
                string query = startQuery + $" WHERE PMT.IdPMType = {CurrentCategory.IdPMType} AND IdUser = {idUser} AND NoteDate < '{start:yyyy-MM-dd}' " +
                    $"AND NoteDate > '{end:yyyy-MM-dd}' " +
                    $"GROUP BY LPN.IdListPropertyNote, LPN.Comments, LPN.NoteDate ORDER BY LPN.NoteDate DESC;";
                LoadPhysioNote(query);
            }
            catch
            {
                ErrorRequested?.Invoke("Помилка при зверненні до бази даних");
                return;
            }
        }
        private void ShowMonthState()
        {
            try
            {
                DateTime start = DateTime.Now.AddDays(1);
                DateTime end = DateTime.Now.AddMonths(-1);
                string query = startQuery + $" WHERE PMT.IdPMType = {CurrentCategory.IdPMType} AND IdUser = {idUser} AND NoteDate < '{start:yyyy-MM-dd}' AND NoteDate > '{end:yyyy-MM-dd}'" +
                    $"GROUP BY LPN.IdListPropertyNote, LPN.Comments, LPN.NoteDate ORDER BY LPN.NoteDate DESC;";
                LoadPhysioNote(query);
            }
            catch
            {
                ErrorRequested?.Invoke("Помилка при зверненні до бази даних");
                return;
            }
        }
        private void ShowAllState()
        {
            try
            {
                string query = startQuery + $" WHERE PMT.IdPMType = {CurrentCategory.IdPMType} AND IdUser = {idUser} " +
                    $"GROUP BY LPN.IdListPropertyNote, LPN.Comments, LPN.NoteDate ORDER BY LPN.NoteDate DESC;";
                LoadPhysioNote(query);
            }
            catch
            {
                ErrorRequested?.Invoke("Помилка при зверненні до бази даних");
                return;
            }
        }
        private void SortCollection()
        {
            PhysioMetricView.SortDescriptions.Clear();
            PhysioMetricView.SortDescriptions.Add(new SortDescription("NoteDate", ListSortDirection.Descending));
            PhysioMetricView.Refresh();
        }

        // Пошук дати
        private void ScrollToDate()
        {
            var item = PhysioNotes.FirstOrDefault(x => x.StringNoteDate == SelectedDate.Date.ToString("dd.MM.yyyy"));

            if (item != null)
            {
                SearchDateRequested?.Invoke(item);
            }
            else
            {
                ErrorRequested?.Invoke("Записів за цю дату не знайдено");
            }
        }
    }
}
