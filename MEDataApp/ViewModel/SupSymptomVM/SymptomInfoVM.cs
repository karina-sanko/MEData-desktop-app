using MEDataApp.Interfaces;
using MEDataApp.Models.SymptomMetrics;
using MEDataApp.MVVM;
using MEDataApp.Tools;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;

namespace MEDataApp.ViewModel.SupSymptomVM
{
    public class SymptomInfoVM : BaseInfoVM
    {
        private SymptomState symptomState = new SymptomState();
        private SymptomState oldmentalState;

        // Команди
        public RelayCommand SaveNoteCommand => new RelayCommand(execute => { SaveNote(); });
        public RelayCommand AddTagToNoteCommand => new RelayCommand(execute => { AddTags(); });

        // Події 
        public event Action SaveNoteRequested;
        public event Action<string> ErrorRequested;

        // Колекція
        public ObservableCollection<SymptomTag> SymptomTags { get; set; } = [];
        public List<string> GeneralStatesList { get; } = new() { "Добре", "Нейтрально", "Погано" };

        public SymptomState SymptomStateNote
        {
            get => symptomState;
            set
            {
                if (symptomState != value)
                {
                    symptomState = value;
                    OnPropertyChanged();
                }
            }
        }
        public ICollectionView TagsView { get; private set; }

        public SymptomInfoVM(int idUser, INavigationService navigationService, ViewModelBase? vmBase = null, object? parameterNote = null)
        {
            this.idUser = idUser;
            db = ClassDataBase.GetInstance();
            NavService = navigationService;
            TagsView = CollectionViewSource.GetDefaultView(SymptomTags);

            this.vmBase = vmBase;

            if (parameterNote is SymptomState state)
            {
                oldmentalState = state;
            }
        }
        public void LoadData()
        {
            if (oldmentalState != null)
            {
                LoadForEditNote();
            }
        }

        private void LoadForEditNote()
        {
            isNewNote = false;
            CheckBoxText = "Старий час";
            SelectedDate = oldmentalState.NoteDate;
            SelectedHour = oldmentalState.NoteDate.Hour;
            int minute = oldmentalState.NoteDate.Minute;
            SelectedMinute = minute - (minute % 5);

            SymptomStateNote.CopyPropertyValuesFrom(oldmentalState);

            string queryNote = $"SELECT IdGeneralTagNote, IdSymptomTag, SymptomTagName, TagCategory " +
                $"FROM TBL_SymptomTag JOIN TBL_GeneralTagNote USING(IdSymptomTag) WHERE IdListGeneralNote = {oldmentalState.Id}; ";

            List<Dictionary<string, object>> noteDictionary = [];
            try
            {
                noteDictionary = db.ExecuteListDictionary(queryNote);
            }
            catch
            {
                ErrorRequested?.Invoke("На жаль, сталася помилка. Не можливо отримати дані про симптоми");
                return;
            }

            try
            {
                SymptomTags.Clear();

                foreach (Dictionary<string, object> tag in noteDictionary)
                {
                    SymptomTags.Add(new SymptomTag(tag));
                }
            }
            catch
            {
                ErrorRequested?.Invoke("На жаль, сталася помилка. Не можливо завантажити дані про стан");
            }
        }

        private bool IsCanSave()
        {
            if (string.IsNullOrEmpty(SymptomStateNote.GeneralState))
            {
                ErrorRequested?.Invoke("Оцініть загальне самопочуття");
                return false;
            }

            return true;
        }

        private void SaveNote()
        {
            if (isNewNote)
                SaveNewNote();
            else UpdateNote();
        }
        private void AddTags()
        {
            NavService.OpenSubWindow(Enums.AppSubWindow.AddSymptomTags, idUser, this, SymptomTags);
        }
        public void UpdateTags(ObservableCollection<SymptomTag> tags)
        {
            SymptomTags.Clear();

            foreach (SymptomTag tag in tags)
                SymptomTags.Add(tag);
        }

        private void SaveNewNote()
        {
            if (IsCanSave())
            {
                if (IsCurrentTimeChecked)
                    SymptomStateNote.NoteDate = DateTime.Now;
                else
                    SymptomStateNote.NoteDate = SelectedDate.Date.AddHours(SelectedHour).AddMinutes(SelectedMinute);

                string queryListMentalNote = "INSERT INTO TBL_ListGeneralState (IdUser, GeneralState, Comments, NoteDate) " +
                    $"VALUES ({idUser}, '{SymptomStateNote.GeneralState}', '{SymptomStateNote.Comments}', " +
                    $"'{SymptomStateNote.NoteDate:yyyy-MM-dd HH:mm:ss}');";
                string queryLastId = "SELECT last_insert_rowid();";

                int lastId = -1;
                try
                {
                    db.ExecuteNonQuery(queryListMentalNote);

                    if (int.TryParse(db.Execute(queryLastId), out lastId))
                    {
                        SymptomStateNote.Id = lastId;
                    }
                    else
                    {
                        ErrorRequested?.Invoke("Сталася проблема при внесенні запису");
                        return;
                    }

                    SaveTagsInDB(lastId);
                }
                catch
                {
                    ErrorRequested?.Invoke("Сталася проблема при внесенні запису");
                    return;
                }

                if (vmBase is SymptomMetricVM vm)
                {
                    vm.GetSymptom(SymptomStateNote);
                }

                SaveNoteRequested?.Invoke();
            }
        }
       
        private void SaveTagsInDB(int idNote)
        {
            string queryCriteria = "";

            int i = 0;
            foreach (SymptomTag tag in SymptomTags)
            {
                if (i == 0)
                {
                    queryCriteria = "INSERT INTO TBL_GeneralTagNote (IdSymptomTag, IdListGeneralNote) VALUES";
                }
                if (i > 0)
                {
                    queryCriteria += ", ";
                }
                queryCriteria += $"({tag.Id}, {idNote})";

                i++;
            }

            if (queryCriteria != "")
                db.ExecuteNonQuery(queryCriteria);
        }

        private void UpdateNote()
        {
            if (IsCanSave())
            {
                if (!IsCurrentTimeChecked)
                    SymptomStateNote.NoteDate = SelectedDate.Date.AddHours(SelectedHour).AddMinutes(SelectedMinute);

                string queryUpdateNote = $"UPDATE TBL_ListGeneralState SET " +
                    $"GeneralState = '{SymptomStateNote.GeneralState}', " +
                    $"Comments = '{SymptomStateNote.Comments}', " +
                    $"NoteDate = '{SymptomStateNote.NoteDate:yyyy-MM-dd HH:mm:ss}' " +
                    $"WHERE IdListGeneralNote = {SymptomStateNote.Id};";
                string queryDeleteNote = $"DELETE FROM TBL_GeneralTagNote WHERE IdListGeneralNote = {SymptomStateNote.Id};";

                try
                {
                    db.ExecuteNonQuery(queryUpdateNote);
                    db.ExecuteNonQuery(queryDeleteNote);
                    SaveTagsInDB(SymptomStateNote.Id);
                }
                catch
                {
                    ErrorRequested?.Invoke("Сталася проблема при внесенні запису");
                    return;
                }

                oldmentalState.CopyPropertyValuesFrom(SymptomStateNote);
                SaveNoteRequested?.Invoke();
            }
        }
    }
}
