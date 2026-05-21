using MEDataApp.Interfaces;
using MEDataApp.Models.MentalMetrics;
using MEDataApp.MVVM;
using MEDataApp.Tools;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;

namespace MEDataApp.ViewModel
{
    public class MentalMetricVM : ViewModelBase
    {
        // Команди
        public RelayCommand SearchDateCommand => new RelayCommand(execute => { ScrollToDate(selectedDate); });
        public RelayCommand ShowWeekStateCommand => new RelayCommand(execute => { ShowWeekState(); });
        public RelayCommand ShowMonthStateCommand => new RelayCommand(execute => { ShowMonthState(); });
        public RelayCommand ShowAllStateCommand => new RelayCommand(execute => { ShowAllState(); });
        public RelayCommand AddNewNoteCommand => new RelayCommand(execute => { AddNewNote(); });
        public RelayCommand EditNoteCommand => new RelayCommand(execute => { EditOldNote(); });

        // Події
        public event Action<object> SearchDateRequested;
        public event Action<string> ErrorRequested;

        // Поля класу
        private int idUser;
        private ClassDataBase db;
        private string startQuery = $"SELECT IdListMentalNote, WellBeing, Emotions, Comments, NoteDate FROM TBL_ListMentalNote";
        private DateTime selectedDate = DateTime.Now;
        private MentalState selectedMentalState;

        private INavigationService NavService { get; set; }
        public ObservableCollection<MentalState> MentalStates { get; set; } = [];
        public ICollectionView MentalsView { get; set; }
        public DateTime SelectedDate
        {
            get => selectedDate;
            set
            {
                selectedDate = value;
                OnPropertyChanged();
            }
        }

        public MentalState SelectedMentalState
        {
            get => selectedMentalState;
            set
            {
                selectedMentalState = value;
                OnPropertyChanged();
            }
        } 

        // Конструктори
        public MentalMetricVM(int idUser, INavigationService navService)
        {
            MentalStates.Add(new MentalState { NoteDate = DateTime.MinValue, WellBeing = "", Emotions = "", Id = -1 });

            this.idUser = idUser;
            db = ClassDataBase.GetInstance();
            MentalsView = CollectionViewSource.GetDefaultView(MentalStates);

            PropertyGroupDescription groupDescription = new PropertyGroupDescription("StringNoteDate");
            MentalsView.GroupDescriptions.Add(groupDescription);

            NavService = navService;
        }

        public void LoadForWeek()
        {
            ShowWeekState();
        }
        public void LoadForToday()
        {
            ShowChosenDay(DateTime.Now);
        }

        // Додавання / редагування записів
        private void AddNewNote()
        {
            NavService.OpenSubWindow(Enums.AppSubWindow.MentalMetricInfo, idUser, this);
        }
        private void EditOldNote()
        {
            NavService.OpenSubWindow(Enums.AppSubWindow.MentalMetricInfo, idUser, this, SelectedMentalState);
        }
        public void GetMentalState(MentalState state)
        {
            MentalStates.Add(state);
            SortCollection();
        }

        // Пошук дати
        private void ScrollToDate(DateTime? date)
        {
            if (date == null) return;

            var item = MentalStates.FirstOrDefault(x => x.StringNoteDate == date.Value.Date.ToString("dd.MM.yyyy"));
            
            if (item != null)
            {
                SearchDateRequested?.Invoke(item);
            }
            else
            {
                ErrorRequested?.Invoke("Записів за цю дату не знайдено");
            }
        }

        // Завантаження даних
        private void LoadMentalStates(string query)
        {
            List<Dictionary<string, object>> statesDictionary = [];

            try
            {
                statesDictionary = db.ExecuteListDictionary(query);
            }
            catch
            {
                ErrorRequested?.Invoke("На жаль, сталася помилка. Не можливо отримати дані");
                return;
            }

            try
            {
                MentalStates.Clear();

                foreach (Dictionary<string, object> state in statesDictionary)
                {
                    MentalState metric = new MentalState(state);
                    metric.DateChanged += (s, e) => { SortCollection(); };
                    MentalStates.Add(metric);
                }

                SortCollection();
            }
            catch
            {
                ErrorRequested?.Invoke("На жаль, сталася помилка. Не можливо завантажити дані про стан");
            }
        }

        public void ShowChosenDay(DateTime date)
        {
            try
            {
                DateTime start = date.Date.AddDays(1);
                DateTime end = date.Date;
                string query = startQuery + $" WHERE IdUser = {idUser} AND NoteDate < '{start:yyyy-MM-dd}' AND NoteDate > '{end:yyyy-MM-dd}'";
                LoadMentalStates(query);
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
                DateTime start = DateTime.Now.Date.AddDays(1);
                DateTime end = DateTime.Now.Date.AddDays(-7);
                string query = startQuery + $" WHERE IdUser = {idUser} AND NoteDate < '{start:yyyy-MM-dd}' AND NoteDate > '{end:yyyy-MM-dd}'"; 
                LoadMentalStates(query);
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
                DateTime start = DateTime.Now.Date.AddDays(1);
                DateTime end = DateTime.Now.Date.AddMonths(-1);
                string query = startQuery + $" WHERE IdUser = {idUser} AND NoteDate < '{start:yyyy-MM-dd}' AND NoteDate > '{end:yyyy-MM-dd}'";
                LoadMentalStates(query);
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
                string query = startQuery + $" WHERE IdUser = {idUser}";
                LoadMentalStates(query);
            }
            catch
            {
                ErrorRequested?.Invoke("Помилка при зверненні до бази даних");
                return;
            }
        }
        private void SortCollection()
        {
            MentalsView.SortDescriptions.Clear();
            MentalsView.SortDescriptions.Add(new SortDescription("NoteDate", ListSortDirection.Descending));
            MentalsView.Refresh();
        }
    }
}
