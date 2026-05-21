using MEDataApp.Interfaces;
using MEDataApp.Models.PainMetrics;
using MEDataApp.MVVM;
using MEDataApp.Tools;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;

namespace MEDataApp.ViewModel.SupPainVM
{
    public class HeadacheVM : ViewModelBase
    {
        // Поля
        private int idUser;
        private ClassDataBase db;
        private string startNoteQuery = $"SELECT IdHeadacheNote, StartTime, EndTime, Intensity, IsNausea, " +
            $"IsAura, IsPhotophobia, IsPhonophobia, IsMedicaments, Comments FROM TBL_HeadacheNote";
        private string startLocalityQuery = $"SELECT IdLocalityNote, IdHeadacheNote, LocalityName FROM TBL_LocalityHeadacheNote";
        private HeadacheNote headachePainNote;
        private DateTime selectedDate = DateTime.Now;

        // Команди
        public RelayCommand SearchDateCommand => new RelayCommand(execute => { ScrollToDate(selectedDate); });
        public RelayCommand ShowWeekStateCommand => new RelayCommand(execute => { ShowWeekState(); });
        public RelayCommand ShowMonthStateCommand => new RelayCommand(execute => { ShowMonthState(); });
        public RelayCommand ShowAllStateCommand => new RelayCommand(execute => { ShowAllState(); });
        public RelayCommand AddNewNoteCommand => new RelayCommand(execute => { AddNewNote(); });
        public RelayCommand EditNoteCommand => new RelayCommand(execute => { EditOldNote(); });

        // Колекції
        public ObservableCollection<HeadacheNote> HeadacheNotes { get; set; } = [];
        // Властивості
        private INavigationService NavService { get; set; }
        public ICollectionView HeadacheView { get; set; }
        public DateTime SelectedDate
        {
            get => selectedDate;
            set
            {
                selectedDate = value;
                OnPropertyChanged();
            }
        }
        public HeadacheNote SelectedHeadacheNote
        {
            get => headachePainNote;
            set
            {
                headachePainNote = value;
                OnPropertyChanged();
            }
        }

        // Події
        public event Action<object> SearchDateRequested;
        public event Action<string> ErrorRequested;

        public HeadacheVM(int idUser)
        {
            this.idUser = idUser;

            db = ClassDataBase.GetInstance();

            HeadacheNotes.Add(new HeadacheNote { NoteDate = DateTime.MinValue, Id = -1 });

            HeadacheView = CollectionViewSource.GetDefaultView(HeadacheNotes);

            PropertyGroupDescription groupDescription = new PropertyGroupDescription("StringNoteDate");
            HeadacheView.GroupDescriptions.Add(groupDescription);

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
            NavService.OpenSubWindow(Enums.AppSubWindow.HeadacheInfo, idUser, this);
        }
        private void EditOldNote()
        {
            NavService.OpenSubWindow(Enums.AppSubWindow.HeadacheInfo, idUser, this, SelectedHeadacheNote);
        }
        public void GetPain(HeadacheNote note)
        {
            HeadacheNotes.Add(note);
            SortCollection();
        }


        // Завантаження даних
        private void LoadNotesWithPainTypes(string queryNote)
        {
            try
            {
                var notesDictionary = db.ExecuteListDictionary(queryNote);

                HeadacheNotes.Clear();
                foreach (var dict in notesDictionary)
                {
                    var note = new HeadacheNote(dict);
                    note.DateChanged += (s, e) => SortCollection();
                    HeadacheNotes.Add(note);
                }
                SortCollection();

                foreach (var note in HeadacheNotes)
                {
                    try
                    {
                        string queryPain = startLocalityQuery + $" WHERE IdHeadacheNote = {note.Id};";
                        var painList = db.ExecuteListDictionary(queryPain);
                        note.Localities.Clear();
                        foreach (var dp in painList)
                        {
                            note.Localities.Add(new HeadacheLocality(dp));
                        }
                    }
                    catch
                    {
                        ErrorRequested?.Invoke("На жаль, сталася помилка при завантаженні локалізацій болю");
                    }
                }
            }
            catch
            {
                ErrorRequested?.Invoke("На жаль, сталася помилка при завантаженні головних болів");
            }
        }

        public void ShowChosenDay(DateTime date)
        {
            try
            {
                DateTime start = date.Date.AddDays(1);
                DateTime end = date.Date;
                string query = startNoteQuery + $" WHERE IdUser = {idUser} AND StartTime < '{start:yyyy-MM-dd}' AND StartTime > '{end:yyyy-MM-dd}'";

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
                string query = startNoteQuery + $" WHERE IdUser = {idUser} AND StartTime < '{start:yyyy-MM-dd}' AND StartTime > '{end:yyyy-MM-dd}'";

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
                string query = startNoteQuery + $" WHERE IdUser = {idUser} AND StartTime < '{start:yyyy-MM-dd}' AND StartTime > '{end:yyyy-MM-dd}'";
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
            HeadacheView.SortDescriptions.Clear();
            HeadacheView.SortDescriptions.Add(new SortDescription("NoteDate", ListSortDirection.Descending));
            HeadacheView.Refresh();
        }

        // Пошук дати
        private void ScrollToDate(DateTime? date)
        {
            if (date == null) return;

            var item = HeadacheNotes.FirstOrDefault(x => x.StringNoteDate == date.Value.Date.ToString("dd.MM.yyyy"));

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
