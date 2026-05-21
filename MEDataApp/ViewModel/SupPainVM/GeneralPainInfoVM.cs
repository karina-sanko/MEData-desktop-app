using MEDataApp.Interfaces;
using MEDataApp.Models.PainMetrics;
using MEDataApp.MVVM;
using MEDataApp.Tools;
using System.Collections.ObjectModel;

namespace MEDataApp.ViewModel.SupPainVM
{
    public class GeneralPainInfoVM : BaseInfoVM
    {
        // Команди
        public RelayCommand SaveNoteCommand => new RelayCommand(execute => { SaveNote(); });
        public RelayCommand AddPainToNoteCommand => new RelayCommand(execute => { AddPainToNote(); });

        // Події 
        public event Action SaveNoteRequested;
        public event Action<string> ErrorRequested;

        // Поля
        private PainNote painNote = new PainNote();
        private PainNote oldPainNote;

        public PainNote CurrentPainNote
        {
            get => painNote;
            set
            {
                if (painNote != value)
                {
                    painNote = value;
                    OnPropertyChanged();
                }
            }
        }

        public GeneralPainInfoVM(int idUser, INavigationService navigationService, ViewModelBase? vmBase = null, object? parameterNote = null)
        {
            this.idUser = idUser;
            db = ClassDataBase.GetInstance();
            NavService = navigationService;
            this.vmBase = vmBase;

            if (parameterNote is PainNote state)
            {
                oldPainNote = state;
            }
        }

        public void LoadData()
        {
            if (oldPainNote != null)
            {
                LoadForEditNote();
            }
            else LoadPreviousPainTypes();
        }

        private void LoadForEditNote()
        {
            isNewNote = false;
            CheckBoxText = "Старий час";
            SelectedDate = oldPainNote.NoteDate;
            SelectedHour = oldPainNote.NoteDate.Hour;
            int minute = oldPainNote.NoteDate.Minute;
            SelectedMinute = minute - (minute % 5);

            CurrentPainNote.CopyPropertyValuesFrom(oldPainNote);
        }
        private void LoadPreviousPainTypes()
        {
            string queryPreviousPainTypes = $"SELECT IdPainTypeNote, IdPainType, IdPainNote, PainName, PainCategoryName " +
                $"FROM TBL_PainType JOIN TBL_PainTypeNote USING(IdPainType) JOIN TBL_ListPainNote USING(IdPainNote)" +
                $"WHERE IdUser = {idUser} AND IdPainNote = (SELECT MAX(IdPainNote) FROM TBL_ListPainNote WHERE IdUser = {idUser}); ";

            List<Dictionary<string, object>> painTypesDictionary = [];
            try
            {
                painTypesDictionary = db.ExecuteListDictionary(queryPreviousPainTypes);
            }
            catch
            {
                ErrorRequested?.Invoke("На жаль, сталася помилка. Не можливо отримати дані про критерії");
                return;
            }

            try
            {
                CurrentPainNote.PainItems.Clear();

                foreach (Dictionary<string, object> type in painTypesDictionary)
                {
                    CurrentPainNote.PainItems.Add(new PainType(type));
                }
            }
            catch
            {
                ErrorRequested?.Invoke("На жаль, сталася помилка. Не можливо завантажити дані про стан");
            }
        }

        private bool IsCanSave()
        {
            if (CurrentPainNote.PainItems.Any(painType => painType.Point > 0))
            {
                return true;
            }

            ErrorRequested?.Invoke("Повинен бути хоча б один оцінений вид болю");
            return false;

        }
        private void SaveNote()
        {
            if (isNewNote)
                SaveNewNote();
            else UpdateNote();
        }
        private void SaveNewNote()
        {
            if (IsCanSave())
            {
                if (IsCurrentTimeChecked)
                    CurrentPainNote.NoteDate = DateTime.Now;
                else
                    CurrentPainNote.NoteDate = SelectedDate.Date.AddHours(SelectedHour).AddMinutes(SelectedMinute);

                string queryListPainNote = "INSERT INTO TBL_ListPainNote (IdUser, Comments, NoteDate) VALUES " +
                    $"({idUser}, '{CurrentPainNote.Comments}', '{CurrentPainNote.NoteDate:yyyy-MM-dd HH:mm:ss}');";
                string queryLastId = "SELECT last_insert_rowid();";

                try
                {
                    int lastId = -1;
                    db.ExecuteNonQuery(queryListPainNote);

                    if (int.TryParse(db.Execute(queryLastId), out lastId) && lastId >= 0)
                    {
                        CurrentPainNote.Id = lastId;
                    }
                    else
                    {
                        ErrorRequested?.Invoke("Сталася проблема при внесенні запису");
                        return;
                    }

                    SavePainTypesInDB(lastId);
                }
                catch
                {
                    ErrorRequested?.Invoke("Сталася проблема при внесенні запису");
                    return;
                }

                if (vmBase is GeneralPainVM vm)
                {
                    vm.GetPain(CurrentPainNote);
                }

                SaveNoteRequested?.Invoke();
            }
        }
        private void UpdateNote() 
        {
            if (IsCanSave())
            {
                if (!IsCurrentTimeChecked)
                    CurrentPainNote.NoteDate = SelectedDate.Date.AddHours(SelectedHour).AddMinutes(SelectedMinute);

                string queryUpdateNote = $"UPDATE TBL_ListPainNote SET " +
                    $"Comments = '{CurrentPainNote.Comments}', " +
                    $"NoteDate = '{CurrentPainNote.NoteDate:yyyy-MM-dd HH:mm:ss}'" +
                    $"WHERE IdPainNote = {CurrentPainNote.Id};; ";
                string queryDeleteNote = $"DELETE FROM TBL_PainTypeNote WHERE IdPainNote = {CurrentPainNote.Id};";

                try
                {
                    db.ExecuteNonQuery(queryUpdateNote);
                    db.ExecuteNonQuery(queryDeleteNote);
                    SavePainTypesInDB(CurrentPainNote.Id);
                }
                catch
                {
                    ErrorRequested?.Invoke("Сталася проблема при внесенні запису");
                    return;
                }

                oldPainNote.CopyPropertyValuesFrom(CurrentPainNote);
                SaveNoteRequested?.Invoke();
            }
        }

        private void SavePainTypesInDB(int idNote)
        {
            if (idNote < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(idNote));
            }

            string queryCriteria = "";

            int i = 0;
            foreach (PainType pain in CurrentPainNote.PainItems)
            {
                if (pain.Point != 0)
                {
                    if (i == 0)
                    {
                        queryCriteria = "INSERT INTO TBL_PainTypeNote (IdPainType, IdPainNote, Point) VALUES ";
                    }
                    if (i > 0)
                    {
                        queryCriteria += ", ";
                    }
                    queryCriteria += $"({pain.Id}, {idNote}, '{pain.Point}') ";

                    i++;
                }
            }

            if (queryCriteria != "")
                db.ExecuteNonQuery(queryCriteria);
        }

        private void AddPainToNote()
        {
            NavService.OpenSubWindow(Enums.AppSubWindow.AddPain, idUser, this, CurrentPainNote.PainItems);
        }

        public void UpdateTags(ObservableCollection<PainType> types)
        {
            foreach (PainType tag in types)
            {
                if (CurrentPainNote.PainItems.FirstOrDefault(pi => pi.Id == tag.Id) == null)
                    CurrentPainNote.PainItems.Add(tag);
            }

            for (int i = CurrentPainNote.PainItems.Count - 1; i >= 0; i--)
            {
                var item = CurrentPainNote.PainItems[i];
                if (!types.Any(t => t.Id == item.Id))
                    CurrentPainNote.PainItems.RemoveAt(i);
            }
        }
    }
}
