using MEDataApp.Interfaces;
using MEDataApp.Models.SymptomMetrics;
using MEDataApp.MVVM;
using MEDataApp.Tools;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;

namespace MEDataApp.ViewModel
{
    public class SymptomMetricVM : ViewModelBase
    {
        // Поля
        private int idUser;
        private ClassDataBase db;
        private string startQuery = $"SELECT IdListGeneralNote, GeneralState, Comments, NoteDate FROM TBL_ListGeneralState";
        private SymptomState selectedSymptomState;
        private DateTime selectedDate = DateTime.Now;

        // Команди
        public RelayCommand SearchDateCommand => new RelayCommand(execute => { ScrollToDate(selectedDate); });
        public RelayCommand ShowWeekStateCommand => new RelayCommand(execute => { ShowWeekState(); });
        public RelayCommand ShowMonthStateCommand => new RelayCommand(execute => { ShowMonthState(); });
        public RelayCommand ShowAllStateCommand => new RelayCommand(execute => { ShowAllState(); });
        public RelayCommand AddNewNoteCommand => new RelayCommand(execute => { AddNewNote(); });
        public RelayCommand EditNoteCommand => new RelayCommand(execute => { EditOldNote(); });

        // Події
        public Action<object> SearchDateRequested { get; set; }
        public event Action<string> ErrorRequested;

        // Колекції
        public ObservableCollection<SymptomState> SymptomNotes { get; set; } = [];

        // Властивості
        private INavigationService NavService { get; set; }
        public ICollectionView SymptomsView { get; set; }
        public DateTime SelectedDate
        {
            get => selectedDate;
            set
            {
                selectedDate = value;
                OnPropertyChanged();
            }
        }
        public SymptomState SelectedSymptomState
        {
            get => selectedSymptomState;
            set
            {
                selectedSymptomState = value;
                OnPropertyChanged();
            }
        }

        public SymptomMetricVM(int idUser, INavigationService navService)
        {
            this.idUser = idUser;

            db = ClassDataBase.GetInstance();

            SymptomNotes.Add(new SymptomState { NoteDate = DateTime.MinValue, GeneralState = "", Id = -1 });

            SymptomsView = CollectionViewSource.GetDefaultView(SymptomNotes);

            PropertyGroupDescription groupDescription = new PropertyGroupDescription("StringNoteDate");
            SymptomsView.GroupDescriptions.Add(groupDescription);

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
        public void AddDefaultRow()
        {
            if (SymptomNotes.Count < 0)
            {
                SymptomNotes.Add(new SymptomState { NoteDate = DateTime.MinValue, GeneralState = "", Id = -1 });
                SymptomNotes.Clear();
            }
        }

        // Пошук дати
        private void ScrollToDate(DateTime? date)
        {
            if (date == null) return;

            var item = SymptomNotes.FirstOrDefault(x => x.StringNoteDate == date.Value.Date.ToString("dd.MM.yyyy"));

            if (item != null)
            {
                SearchDateRequested?.Invoke(item);
            }
            else
            {
                ErrorRequested?.Invoke("Записів за цю дату не знайдено");
            }
        }

        // Відкриття інших вікон
        private void AddNewNote()
        {
            NavService.OpenSubWindow(Enums.AppSubWindow.SymptomInfo, idUser, this);
        }
        private void EditOldNote()
        {
            NavService.OpenSubWindow(Enums.AppSubWindow.SymptomInfo, idUser, this, SelectedSymptomState);
        }
        public void GetSymptom(SymptomState state)
        {
            SymptomNotes.Add(state);
            SortCollection();
        }

        // Завантаження даних
        private void LoadSymptomStates(string query)
        {
            List<Dictionary<string, object>> statesDictionary = [];

            try
            {
                statesDictionary = db.ExecuteListDictionary(query);
                SymptomNotes.Clear();

                foreach (Dictionary<string, object> state in statesDictionary)
                {
                    SymptomState symptom = new SymptomState(state);
                    symptom.DateChanged += (s, e) => { SortCollection(); };
                    SymptomNotes.Add(symptom);
                }

                SortCollection();
            }
            catch
            {
                ErrorRequested?.Invoke("На жаль, сталася помилка. Не можливо отримати дані");
                return;
            }
        }
        public void ShowChosenDay(DateTime date)
        {
            try
            {
                DateTime start = date.Date.AddDays(1);
                DateTime end = date.Date;
                string query = startQuery + $" WHERE IdUser = {idUser} AND NoteDate < '{start:yyyy-MM-dd}' AND NoteDate > '{end:yyyy-MM-dd}'";
                LoadSymptomStates(query);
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
                string query = startQuery + $" WHERE IdUser = {idUser} AND NoteDate < '{start:yyyy-MM-dd}' AND NoteDate > '{end:yyyy-MM-dd}'";
                LoadSymptomStates(query);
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
                string query = startQuery + $" WHERE IdUser = {idUser} AND NoteDate < '{start:yyyy-MM-dd}' AND NoteDate > '{end:yyyy-MM-dd}'";
                LoadSymptomStates(query);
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
                LoadSymptomStates(query);
            }
            catch
            {
                ErrorRequested?.Invoke("Помилка при зверненні до бази даних");
                return;
            }
        }    
        private void SortCollection()
        {
            SymptomsView.SortDescriptions.Clear();
            SymptomsView.SortDescriptions.Add(new SortDescription("NoteDate", ListSortDirection.Descending));
            SymptomsView.Refresh();
        }
    }
}
