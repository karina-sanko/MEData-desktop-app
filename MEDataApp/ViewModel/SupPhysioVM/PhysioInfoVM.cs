using MEDataApp.Interfaces;
using MEDataApp.Models.PhysioMetrics;
using MEDataApp.MVVM;
using MEDataApp.Tools;

namespace MEDataApp.ViewModel.SupPhysioVM
{
    public class PhysioInfoVM : BaseInfoVM
    {
        // Команди
        public RelayCommand SaveNoteCommand => new RelayCommand(execute => { SaveNote(); });

        // Події 
        public event Action SaveNoteRequested;
        public event Action<string> ErrorRequested;

        // Поля
        private PhysioNote physioNote = new PhysioNote();
        private PhysioNote oldPainNote;

        public PhysioNote CurrentPhysioNote
        {
            get => physioNote;
            set
            {
                if (physioNote != value)
                {
                    physioNote = value;
                    OnPropertyChanged();
                }
            }
        }

        public PhysioInfoVM(int idUser, INavigationService navigationService, ViewModelBase? vmBase = null, object? parameterNote = null)
        {
            this.idUser = idUser;
            db = ClassDataBase.GetInstance();
            NavService = navigationService;
            this.vmBase = vmBase;

            if (parameterNote is PhysioNote state)
            {
                oldPainNote = state;
            }
            else if (parameterNote is PhysioMetricType type)
            {
                physioNote.IdPMType = type.IdPMType;
            }
        }

        public void LoadData()
        {
            if (oldPainNote != null)
            {
                LoadForEditNote();
            }
            else LoadForNewNote();
        }

        private void LoadForEditNote()
        {
            isNewNote = false;
            CheckBoxText = "Старий час";
            SelectedDate = oldPainNote.NoteDate;
            SelectedHour = oldPainNote.NoteDate.Hour;
            int minute = oldPainNote.NoteDate.Minute;
            SelectedMinute = minute - (minute % 5);

            CurrentPhysioNote.CopyPropertyValuesFrom(oldPainNote);
        }
        private void LoadForNewNote()
        {
            string queryProperties = $"SELECT IdPMProperty, PMPropertyName, PMUnit " +
                $"FROM TBL_PhysioMetricProperty JOIN TBL_PhysioMetricType USING(IdPMType) WHERE IdPMType = {CurrentPhysioNote.IdPMType}; ";

            List<Dictionary<string, object>> propertyDictionary = [];
            try
            {
                propertyDictionary = db.ExecuteListDictionary(queryProperties);
                CurrentPhysioNote.PhysioProperties.Clear();

                foreach (Dictionary<string, object> type in propertyDictionary)
                {
                    CurrentPhysioNote.PhysioProperties.Add(new PhysioProperty(type));
                }
            }
            catch
            {
                ErrorRequested?.Invoke("На жаль, сталася помилка. Не можливо отримати дані про показник");
                return;
            }
        }

        private bool IsCanSave()
        {
            if (CurrentPhysioNote.PhysioProperties.Any(painType => painType.Point == ""))
            {
                ErrorRequested?.Invoke("Заповніть всі комірки з оцінкою показника. " +
                    "Якщо ви не бажаєте вказувати значення, поставте \"-\"");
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
                    CurrentPhysioNote.NoteDate = DateTime.Now;
                else
                    CurrentPhysioNote.NoteDate = SelectedDate.Date.AddHours(SelectedHour).AddMinutes(SelectedMinute);

                string queryListPainNote = "INSERT INTO TBL_ListPropertyNote (IdUser, Comments, NoteDate) VALUES " +
                    $"({idUser}, '{CurrentPhysioNote.Comments}', '{CurrentPhysioNote.NoteDate:yyyy-MM-dd HH:mm:ss}')";
                string queryLastId = "SELECT last_insert_rowid();";

                try
                {
                    int lastId = -1;
                    db.ExecuteNonQuery(queryListPainNote);

                    if (int.TryParse(db.Execute(queryLastId), out lastId) && lastId >= 0)
                    {
                        CurrentPhysioNote.Id = lastId;
                    }
                    else
                    {
                        ErrorRequested?.Invoke("Сталася проблема при внесенні запису");
                        return;
                    }

                    SavePropertiesInDB(lastId);
                }
                catch
                {
                    ErrorRequested?.Invoke("Сталася проблема при внесенні запису");
                    return;
                }

                if (vmBase is PhysioMetricVM vm)
                {
                    vm.GetNote(CurrentPhysioNote);
                }

                SaveNoteRequested?.Invoke();
            }
        }

        private void UpdateNote()
        {
            if (IsCanSave())
            {
                if (!IsCurrentTimeChecked)
                    CurrentPhysioNote.NoteDate = SelectedDate.Date.AddHours(SelectedHour).AddMinutes(SelectedMinute);

                string queryUpdateNote = $"UPDATE TBL_ListPropertyNote SET " +
                    $"Comments = '{CurrentPhysioNote.Comments}', " +
                    $"NoteDate = '{CurrentPhysioNote.NoteDate:yyyy-MM-dd HH:mm:ss}'" +
                    $"WHERE IdListPropertyNote = {CurrentPhysioNote.Id};; ";
                string queryDeleteNote = $"DELETE FROM TBL_PropertyNote WHERE IdListPropertyNote = {CurrentPhysioNote.Id};";

                try
                {
                    db.ExecuteNonQuery(queryUpdateNote);
                    db.ExecuteNonQuery(queryDeleteNote);
                    SavePropertiesInDB(CurrentPhysioNote.Id);

                    oldPainNote.CopyPropertyValuesFrom(CurrentPhysioNote);
                    string edit = oldPainNote.StringNoteData;
                    SaveNoteRequested?.Invoke();
                }
                catch
                {
                    ErrorRequested?.Invoke("Сталася проблема при внесенні запису");
                    return;
                }
            }
        }

        private void SavePropertiesInDB(int idNote)
        {
            if (idNote < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(idNote));
            }

            string queryCriteria = "";

            int i = 0;
            foreach (PhysioProperty property in CurrentPhysioNote.PhysioProperties)
            {
                if (i == 0)
                {
                    queryCriteria = "INSERT INTO TBL_PropertyNote (IdPMProperty, IdListPropertyNote, Point) VALUES ";
                }
                if (i > 0)
                {
                    queryCriteria += ", ";
                }
                property.IdListPropertyNote = idNote;
                queryCriteria += $"({property.IdPMProperty}, {idNote}, '{property.Point}') ";

                i++;
            }

            if (queryCriteria != "")
                db.ExecuteNonQuery(queryCriteria);
        }
    }
}
