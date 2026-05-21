using MEDataApp.Interfaces;
using MEDataApp.Models.MentalMetrics;
using MEDataApp.MVVM;
using MEDataApp.Tools;
using System.Collections.ObjectModel;

namespace MEDataApp.ViewModel.SupMentalStateVM
{
    public class MentalStateInfoVM : BaseInfoVM
    {
        // Масиви для емоцій 
        private string[] neutralEmotions = new string[]
        {
            "Інтерес",
            "Здивування",
            "Прийняття",
            "Нудьга",
            "Ніяковість"
        };
        private string[] positiveEmotions = new string[]
        {
            "Вдячність",
            "Ентузіазм",
            "Кохання",
            "Радість",
        };
        private string[] negativeEmotions = new string[]
        {
            "Відраза",
            "Гнів",
            "Заздрість",
            "Жалість",
            "Зловтіха",
            "Образа",
            "Провина",
            "Розчарування",
            "Сором",
            "Страх",
            "Сум"
        };

        // Команди
        public RelayCommand SaveNoteCommand => new RelayCommand(execute => { SaveNote(); });
        public RelayCommand AddCriteriaInNoteCommand => new RelayCommand(execute => { AddCriteriaInNote(); });

        // Події 
        public event Action SaveNoteRequested;
        public event Action<string> ErrorRequested;

        // Поля
        private string queryCriteria = "SELECT IdCriteria, CriteriaName FROM TBL_MentalCriteria";
        private MentalState mentalState = new MentalState();
        private MentalState oldmentalState;

        public string SelectedWellBeing
        {
            get => mentalState.WellBeing;
            set
            {
                if (mentalState.WellBeing != value)
                {
                    mentalState.WellBeing = value;
                    OnPropertyChanged();
                    UpdateEmotionsByMood(value);
                }
            }
        }
        public MentalState MentalStateNote
        {
            get => mentalState;
            set
            {
                if (mentalState != value)
                {
                    mentalState = value;
                    OnPropertyChanged();
                }
            }
        }

        // Колекції
        public ObservableCollection<string> MoodOptions { get; } =
        [
            "Добре", "Нейтрально", "Погано"
        ];
        public ObservableCollection<string> EmotionItems { get; set; } = [];
        public ObservableCollection<MentalCriteria> MentalCriteries { get; set; } = [];

        public MentalStateInfoVM(int idUser, INavigationService navigationService, ViewModelBase? vmBase = null, object? parameterNote = null)
        {
            this.idUser = idUser;
            db = ClassDataBase.GetInstance();
            NavService = navigationService;

            AddNeutralEmotionToCB();
            AddPositiveEmotionToCB();
            AddNegativeEmotionToCB();
            this.vmBase = vmBase;

            if (parameterNote is MentalState state)
            {
                oldmentalState = state;
                LoadForEditNote();
            }
            else LoadForNewNote();
        }

        private void LoadForNewNote()
        {
           LoadCriteria();
        }
        private void LoadForEditNote()
        {
            isNewNote = false;
            CheckBoxText = "Старий час";
            SelectedDate = oldmentalState.NoteDate;
            SelectedHour = oldmentalState.NoteDate.Hour;
            int minute = oldmentalState.NoteDate.Minute;
            SelectedMinute = minute - (minute % 5);

            MentalStateNote.CopyPropertyValuesFrom(oldmentalState);

            string queryNote = $"SELECT IdCriteriaNote, IdCriteria, CriteriaName, Point, IdListMentalNote FROM (" +
                $"SELECT mcn.IdCriteriaNote, mc.IdCriteria, mc.CriteriaName, mcn.Point, mcn.IdListMentalNote " +
                $"FROM TBL_MentalCriteria mc JOIN TBL_MentalCriteriaNote mcn USING(IdCriteria) " +
                $"WHERE mcn.IdListMentalNote = {oldmentalState.Id} " +
                $"UNION " +
                $"SELECT NULL AS IdCriteriaNote, mc.IdCriteria, mc.CriteriaName, NULL AS Point, NULL AS IdListMentalNote " +
                $"FROM TBL_MentalCriteria mc " +
                $"WHERE mc.IsVisible = 1 " +
                $"AND (mc.IdUser IS NULL OR mc.IdUser = {idUser}) " +
                $"AND NOT EXISTS (" +
                $"SELECT 1 FROM TBL_MentalCriteriaNote mcn2 " +
                $"WHERE mcn2.IdListMentalNote = {oldmentalState.Id} AND mcn2.IdCriteria = mc.IdCriteria)) " +
                $"ORDER BY Point IS NULL, CriteriaName;";

            List <Dictionary<string, object>> noteDictionary = [];
            try
            {
                noteDictionary = db.ExecuteListDictionary(queryNote);

                MentalCriteries.Clear();

                foreach (Dictionary<string, object> criteria in noteDictionary)
                {
                    MentalCriteries.Add(new MentalCriteria(criteria));
                }
            }
            catch
            {
                ErrorRequested?.Invoke("На жаль, сталася помилка. Не можливо отримати дані про критерії");
                return;
            }
        }

        private bool IsCanSave()
        {
            if (string.IsNullOrEmpty(MentalStateNote.WellBeing))
            {
                ErrorRequested?.Invoke("Оберіть самопочуття");
                return false;
            }
            if (string.IsNullOrEmpty(MentalStateNote.Emotions))
            {
                ErrorRequested?.Invoke("Оберіть емоцію, що переважає");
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
        private void SaveNewNote()
        {
            if (IsCanSave())
            {
                if (IsCurrentTimeChecked)
                    MentalStateNote.NoteDate = DateTime.Now;
                else
                    MentalStateNote.NoteDate = SelectedDate.Date.AddHours(SelectedHour).AddMinutes(SelectedMinute);

                string queryListMentalNote = "INSERT INTO TBL_ListMentalNote (IdUser, WellBeing, Emotions, Comments, NoteDate) " +
                    $"VALUES ({idUser}, '{MentalStateNote.WellBeing}', '{MentalStateNote.Emotions}', '{MentalStateNote.Comments}', " +
                    $"'{MentalStateNote.NoteDate :yyyy-MM-dd HH:mm:ss}');";
                string queryLastId = "SELECT last_insert_rowid();";

                try
                {
                    int lastId = -1;
                    db.ExecuteNonQuery(queryListMentalNote);

                    if (int.TryParse(db.Execute(queryLastId), out lastId))
                    {
                        MentalStateNote.Id = lastId;
                    }
                    else
                    {
                        ErrorRequested?.Invoke("Сталася проблема при внесенні запису");
                        return;
                    }

                    string queryCriteria = "";

                    int i = 0;
                    foreach (MentalCriteria criteria in MentalCriteries)
                    {
                        if (criteria.Point != 0)
                        {
                            if (i == 0)
                            {
                                queryCriteria = "INSERT INTO TBL_MentalCriteriaNote (IdCriteria, IdListMentalNote, Point) VALUES ";
                            }
                            if (i > 0)
                            {
                                queryCriteria += ", ";
                            }
                            queryCriteria += $"({criteria.Id}, {lastId}, '{criteria.Point}') ";

                            i++;
                        }
                    }

                    if (queryCriteria != "")
                        db.ExecuteNonQuery(queryCriteria);
                }
                catch
                {
                    ErrorRequested?.Invoke("Сталася проблема при внесенні запису");
                    return;
                }

                if (vmBase is MentalMetricVM vm)
                {
                    vm.GetMentalState(MentalStateNote);
                }

                SaveNoteRequested?.Invoke();
            }
        }
        private void UpdateNote()
        {
            if (IsCanSave())
            {
                if (!IsCurrentTimeChecked)
                        MentalStateNote.NoteDate = SelectedDate.Date.AddHours(SelectedHour).AddMinutes(SelectedMinute);

                string queryUpdateNote = "UPDATE TBL_ListMentalNote SET " +
                    $"WellBeing = '{MentalStateNote.WellBeing}', " +
                    $"Emotions = '{MentalStateNote.Emotions}', " +
                    $"Comments = '{MentalStateNote.Comments}', " +
                    $"NoteDate = '{MentalStateNote.NoteDate:yyyy-MM-dd HH:mm:ss}' " +
                    $"WHERE IdListMentalNote = {MentalStateNote.Id};";
                
                try
                {
                    db.ExecuteNonQuery(queryUpdateNote);

                    string queryCriteria = "";
                    foreach (MentalCriteria criteria in MentalCriteries)
                    {
                        if (criteria.Point != 0)
                        {
                            if (criteria.IdCriteriaNote >= 0)
                            {
                                queryCriteria = "UPDATE TBL_MentalCriteriaNote " +
                                    $"SET Point = {criteria.Point} WHERE IdCriteriaNote = {criteria.IdCriteriaNote};";

                            }
                            else
                            {
                                queryCriteria = "INSERT INTO TBL_MentalCriteriaNote (IdCriteria, IdListMentalNote, Point) " +
                                    $"VALUES ({criteria.Id}, {MentalStateNote.Id}, {criteria.Point})";
                            }

                            db.ExecuteNonQuery(queryCriteria);
                        }
                    }
                }
                catch
                {
                    ErrorRequested?.Invoke("Сталася проблема при внесенні запису");
                    return;
                }

                oldmentalState.CopyPropertyValuesFrom(MentalStateNote);
                SaveNoteRequested?.Invoke();
            }
        }

        private void UpdateEmotionsByMood(string mood)
        {
            string emotion = MentalStateNote.Emotions;
            EmotionItems.Clear();

            if (mood == "Добре")
            {
                AddPositiveEmotionToCB();
                AddNeutralEmotionToCB();
                AddNegativeEmotionToCB();
            }
            else if (mood == "Нейтрально")
            {
                AddNeutralEmotionToCB();
                AddPositiveEmotionToCB();
                AddNegativeEmotionToCB();
            }
            else if (mood == "Погано")
            {
                AddNegativeEmotionToCB();
                AddNeutralEmotionToCB();
                AddPositiveEmotionToCB();
            }

            MentalStateNote.Emotions = emotion;
        }
        private void AddPositiveEmotionToCB()
        {
            for (int i = 0; positiveEmotions.Length > i; ++i)
            {
                EmotionItems.Add(positiveEmotions[i]);
            }
        }
        private void AddNeutralEmotionToCB()
        {
            for (int i = 0; neutralEmotions.Length > i; ++i)
            {
                EmotionItems.Add(neutralEmotions[i]);
            }
        }
        private void AddNegativeEmotionToCB()
        {
            for (int i = 0; negativeEmotions.Length > i; ++i)
            {
                EmotionItems.Add(negativeEmotions[i]);
            }
        }

        private void LoadCriteria()
        {
            string allQuery = queryCriteria + $" WHERE (IdUser = {idUser} OR IdUser IS NULL) AND IsVisible = 1";
            List<Dictionary<string, object>> criteriaDictionary = [];
            try
            {
                criteriaDictionary = db.ExecuteListDictionary(allQuery);
            }
            catch
            {
                ErrorRequested?.Invoke("На жаль, сталася помилка. Не можливо отримати дані");
                return;
            }

            try
            {
                MentalCriteries.Clear();

                foreach (Dictionary<string, object> criteria in criteriaDictionary)
                {
                    MentalCriteries.Add(new MentalCriteria(criteria));
                }
            }
            catch
            {
                ErrorRequested?.Invoke("На жаль, сталася помилка. Не можливо завантажити дані про стан");
            }
        }

        private void AddCriteriaInNote()
        {
            NavService.OpenSubWindow(Enums.AppSubWindow.AddMentalCriteria, idUser, this);
        }

        public void AddCriteria(MentalCriteria itemCriteria)
        {
            MentalCriteries.Add(itemCriteria);
        }

        public void RemoveCriteria(int idCriteria)
        {
            MentalCriteria? itemCriteria = MentalCriteries.FirstOrDefault(mc => mc.Id == idCriteria);

            if (itemCriteria != null)
            {
                MentalCriteries.Remove(itemCriteria);
            }
        }

        public void EditCriteria(MentalCriteria itemCriteria)
        {
            MentalCriteria? findCriteria = MentalCriteries.FirstOrDefault(mc => mc.Id == itemCriteria.Id); ;

            if (findCriteria != null)
            {
                findCriteria.CriteriaName = itemCriteria.CriteriaName;
            }
        }
    }
}
