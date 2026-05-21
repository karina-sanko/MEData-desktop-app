using MEDataApp.Interfaces;
using MEDataApp.Models.PainMetrics;
using MEDataApp.MVVM;
using MEDataApp.Tools;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;

namespace MEDataApp.ViewModel.SupPainVM
{
    public class GeneralPainVM : ViewModelBase
    {
        // Поля
        private int idUser;
        private ClassDataBase db;
        private string startNoteQuery = $"SELECT IdPainNote, Comments, NoteDate FROM TBL_ListPainNote";
        private string startPainQuery = $"SELECT IdPainType, IdPainNote, PainName, PainCategoryName, Point " +
            $"FROM TBL_PainType JOIN TBL_PainTypeNote USING(IdPainType) JOIN TBL_ListPainNote USING(IdPainNote)";
        private PainNote selectedPainNote;
        private DateTime selectedDate = DateTime.Now;

        // Команди
        public RelayCommand SearchDateCommand => new RelayCommand(execute => { ScrollToDate(selectedDate); });
        public RelayCommand ShowWeekStateCommand => new RelayCommand(execute => { ShowWeekState(); });
        public RelayCommand ShowMonthStateCommand => new RelayCommand(execute => { ShowMonthState(); });
        public RelayCommand ShowAllStateCommand => new RelayCommand(execute => { ShowAllState(); });
        public RelayCommand AddNewNoteCommand => new RelayCommand(execute => { AddNewNote(); });
        public RelayCommand EditNoteCommand => new RelayCommand(execute => { EditOldNote(); });

        // Колекції
        public ObservableCollection<PainNote> PainNotes { get; set; } = [];
        // Властивості
        private INavigationService NavService { get; set; }
        public ICollectionView PainView { get; set; }
        public DateTime SelectedDate
        {
            get => selectedDate;
            set
            {
                selectedDate = value;
                OnPropertyChanged();
            }
        }
        public PainNote SelectedPainNote
        {
            get => selectedPainNote;
            set
            {
                selectedPainNote = value;
                OnPropertyChanged();
            }
        }

        // Події
        public event Action<object> SearchDateRequested;
        public event Action<string> ErrorRequested;

        public GeneralPainVM(int idUser)
        {
            this.idUser = idUser;

            db = ClassDataBase.GetInstance();

            PainNotes.Add(new PainNote { NoteDate = DateTime.MinValue, Id = -1 });

            PainView = CollectionViewSource.GetDefaultView(PainNotes);

            PropertyGroupDescription groupDescription = new PropertyGroupDescription("StringNoteDate");
            PainView.GroupDescriptions.Add(groupDescription);

            NavService = new NavigationService();
        }

        public void Load()
        {
            ShowWeekState();
        }
        public void LoadForToday()
        {
            ShowChosenDay(DateTime.Now);
        }

        // Відкриття інших вікон
        private void AddNewNote()
        {
            NavService.OpenSubWindow(Enums.AppSubWindow.PainInfo, idUser, this);
        }
        private void EditOldNote()
        {
            NavService.OpenSubWindow(Enums.AppSubWindow.PainInfo, idUser, this, SelectedPainNote);
        }
        public void GetPain(PainNote state)
        {
            PainNotes.Add(state);
            SortCollection();
        }


        // Завантаження даних
        private void LoadNotesWithPainTypes(string queryNote)
        {
            try
            {
                var notesDictionary = db.ExecuteListDictionary(queryNote);

                PainNotes.Clear();
                foreach (var dict in notesDictionary)
                {
                    var note = new PainNote(dict);
                    note.DateChanged += (s, e) => SortCollection();
                    PainNotes.Add(note);
                }
                SortCollection();

                foreach (var note in PainNotes)
                {
                    string queryPain = startPainQuery + $" WHERE IdPainNote = {note.Id};";
                    var painList = db.ExecuteListDictionary(queryPain);
                    note.PainItems.Clear();
                    foreach (var dp in painList)
                    {
                        note.PainItems.Add(new PainType(dp));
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
                string query = startNoteQuery + $" WHERE IdUser = {idUser} AND NoteDate < '{start:yyyy-MM-dd}' AND NoteDate > '{end:yyyy-MM-dd}'";
                
                LoadNotesWithPainTypes(query);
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
                DateTime end = DateTime.Now.AddDays(-6);
                string query = startNoteQuery + $" WHERE IdUser = {idUser} AND NoteDate < '{start:yyyy-MM-dd}' AND NoteDate > '{end:yyyy-MM-dd}'";

                LoadNotesWithPainTypes(query);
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
                string query = startNoteQuery + $" WHERE IdUser = {idUser} AND NoteDate < '{start:yyyy-MM-dd}' AND NoteDate > '{end:yyyy-MM-dd}'";
                LoadNotesWithPainTypes(query);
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
                string query = startNoteQuery + $" WHERE IdUser = {idUser}";
                LoadNotesWithPainTypes(query);
            }
            catch
            {
                ErrorRequested?.Invoke("Помилка при зверненні до бази даних");
                return;
            }
        }
        private void SortCollection()
        {
            PainView.SortDescriptions.Clear();
            PainView.SortDescriptions.Add(new SortDescription("NoteDate", ListSortDirection.Descending));
            PainView.Refresh();
        }

        // Пошук дати
        private void ScrollToDate(DateTime? date)
        {
            if (date == null) return;

            var item = PainNotes.FirstOrDefault(x => x.StringNoteDate == date.Value.Date.ToString("dd.MM.yyyy"));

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
