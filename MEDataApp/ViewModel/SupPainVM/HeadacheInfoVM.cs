using MEDataApp.Interfaces;
using MEDataApp.Models.PainMetrics;
using MEDataApp.MVVM;
using MEDataApp.Tools;
using System.Collections.ObjectModel;

namespace MEDataApp.ViewModel.SupPainVM
{
    public class HeadacheInfoVM: BaseInfoVM
    {
        // Поля
        private HeadacheNote headacheNote = new HeadacheNote();
        private HeadacheNote oldHeadacheNote;
        private DateTime selectedEndDate = DateTime.Now;
        private int selectedEndMinute = DateTime.Now.Minute - (DateTime.Now.Minute % 5);
        private int selectedEndHour = DateTime.Now.Hour;

        // Команди
        public RelayCommand SaveNoteCommand => new RelayCommand(execute => { SaveNote(); });
        public RelayCommand AddLocalityToNoteCommand => new RelayCommand(execute => { AddLocalityToNote(); });

        // Події 
        public event Action SaveNoteRequested;
        public event Action<string> ErrorRequested;

        public DateTime SelectedEndDate
        {
            get => selectedEndDate;
            set
            {
                selectedEndDate = value;
                OnPropertyChanged();
            }
        }
        public int SelectedEndMinute
        {
            get => selectedEndMinute;
            set
            {
                selectedEndMinute = value;
                OnPropertyChanged();
            }
        }
        public int SelectedEndHour
        {
            get => selectedEndHour;
            set
            {
                selectedEndHour = value;
                OnPropertyChanged();
            }
        }

        public HeadacheNote CurrentHeadacheNote
        {
            get => headacheNote;
            set
            {
                if (headacheNote != value)
                {
                    headacheNote = value;
                    OnPropertyChanged();
                }
            }
        }

        public DateTime GetStartDateTime => SelectedDate.Date.AddHours(SelectedHour).AddMinutes(SelectedMinute);
        public DateTime GetEndDateTime => SelectedEndDate.Date.AddHours(SelectedEndHour).AddMinutes(SelectedEndMinute);
        public HeadacheInfoVM(int idUser, INavigationService navigationService, ViewModelBase? vmBase = null, object? parameterNote = null)
        {
            this.idUser = idUser;
            db = ClassDataBase.GetInstance();
            NavService = navigationService;
            this.vmBase = vmBase;

            if (parameterNote is HeadacheNote state)
            {
                oldHeadacheNote = state;
            }
        }

        public void LoadData()
        {
            if (oldHeadacheNote != null)
            {
                LoadForEditNote();
            }
        }

        private void LoadForEditNote()
        {
            isNewNote = false;
            SelectedDate = oldHeadacheNote.NoteDate;
            SelectedHour = oldHeadacheNote.NoteDate.Hour;
            int minute = oldHeadacheNote.NoteDate.Minute;
            SelectedMinute = minute - (minute % 5);
            SelectedEndDate = oldHeadacheNote.EndDate;
            SelectedEndHour = oldHeadacheNote.EndDate.Hour;
            int minuteEnd = oldHeadacheNote.EndDate.Minute;
            SelectedEndMinute = minuteEnd - (minuteEnd % 5);

            CurrentHeadacheNote.CopyPropertyValuesFrom(oldHeadacheNote);
        }

        private bool IsCanSave()
        {
            if (GetEndDateTime < GetStartDateTime)
            {
                ErrorRequested?.Invoke("Час закінчення не може бути раніше, ніж початок болю");
                return false;
            }
            if (CurrentHeadacheNote.Localities.Count == 0)
            {
                ErrorRequested?.Invoke("Оберіть локалізацію болю");
                return false;
            }
            if (CurrentHeadacheNote.Intensity <= 0)
            {
                ErrorRequested?.Invoke("Оцініть інтенсивність болю");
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
                CurrentHeadacheNote.NoteDate = SelectedDate.Date.AddHours(SelectedHour).AddMinutes(SelectedMinute);
                CurrentHeadacheNote.EndDate = SelectedEndDate.Date.AddHours(SelectedEndHour).AddMinutes(SelectedEndMinute);

                string queryNote = "INSERT INTO TBL_HeadacheNote (IdUser, StartTime, EndTime, Intensity, IsNausea, " +
                    "IsAura, IsPhotophobia, IsPhonophobia, IsMedicaments, Comments) VALUES " +
                    $"({idUser}, " +
                    $"'{CurrentHeadacheNote.NoteDate:yyyy-MM-dd HH:mm:ss}', " +
                    $"'{CurrentHeadacheNote.EndDate:yyyy-MM-dd HH:mm:ss}', " +
                    $"{CurrentHeadacheNote.Intensity}, " +
                    $"{(CurrentHeadacheNote.IsNausea == true ? 1 : 0)}, " +
                    $"{(CurrentHeadacheNote.IsAura == true ? 1 : 0)}, " +
                    $"{(CurrentHeadacheNote.IsPhotophobia == true ? 1 : 0)}, " +
                    $"{(CurrentHeadacheNote.IsPhonophobia == true ? 1 : 0)}, " +
                    $"{(CurrentHeadacheNote.IsMedicaments == true ? 1 : 0)}, " +
                    $"'{CurrentHeadacheNote.Comments}');";

                string queryLastId = "SELECT last_insert_rowid();";

                try
                {
                    int lastId = -1;
                    db.ExecuteNonQuery(queryNote);

                    if (int.TryParse(db.Execute(queryLastId), out lastId) && lastId >= 0)
                    {
                        CurrentHeadacheNote.Id = lastId;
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

                if (vmBase is HeadacheVM vm)
                {
                    vm.GetPain(CurrentHeadacheNote);
                }

                SaveNoteRequested?.Invoke();
            }
        }
        private void UpdateNote()
        {
            if (IsCanSave())
            {
                CurrentHeadacheNote.NoteDate = GetStartDateTime;
                CurrentHeadacheNote.EndDate = GetEndDateTime;


                string queryUpdateNote = $"UPDATE TBL_HeadacheNote SET " +
                    $"StartTime = '{CurrentHeadacheNote.NoteDate:yyyy-MM-dd HH:mm:ss}', " +
                    $"EndTime = '{CurrentHeadacheNote.EndDate:yyyy-MM-dd HH:mm:ss}', " +
                    $"Intensity = {CurrentHeadacheNote.Intensity}, " +
                    $"IsNausea = {(CurrentHeadacheNote.IsNausea == true ? 1 : 0)}, " +
                    $"IsAura = {(CurrentHeadacheNote.IsAura == true ? 1 : 0)}, " +
                    $"IsPhotophobia = {(CurrentHeadacheNote.IsPhotophobia == true ? 1 : 0)}, " +
                    $"IsPhonophobia = {(CurrentHeadacheNote.IsPhonophobia == true ? 1 : 0)}, " +
                    $"IsMedicaments = {(CurrentHeadacheNote.IsMedicaments == true ? 1 : 0)}, " +
                    $"Comments = '{CurrentHeadacheNote.Comments}' " +
                    $"WHERE IdHeadacheNote = {CurrentHeadacheNote.Id}; ";

                string queryDeleteNote = $"DELETE FROM TBL_LocalityHeadacheNote WHERE IdHeadacheNote = {CurrentHeadacheNote.Id};";

                try
                {
                    db.ExecuteNonQuery(queryUpdateNote);
                    db.ExecuteNonQuery(queryDeleteNote);
                    SavePainTypesInDB(CurrentHeadacheNote.Id);
                }
                catch
                {
                    ErrorRequested?.Invoke("Сталася проблема при внесенні запису");
                    return;
                }

                oldHeadacheNote.CopyPropertyValuesFrom(CurrentHeadacheNote);
                SaveNoteRequested?.Invoke();
            }
        }

        private void SavePainTypesInDB(int idNote)
        {
            if (idNote < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(idNote));
            }

            string queryHeadache = "";

            int i = 0;
            foreach (HeadacheLocality locality in CurrentHeadacheNote.Localities)
            {
                if (i == 0)
                {
                    queryHeadache = "INSERT INTO TBL_LocalityHeadacheNote (IdHeadacheNote, LocalityName) VALUES ";
                }
                if (i > 0)
                {
                    queryHeadache += ", ";
                }
                queryHeadache += $"({idNote}, '{locality.LocalityName}') ";

                i++;
            }

            if (queryHeadache != "")
                db.ExecuteNonQuery(queryHeadache);
        }

        private void AddLocalityToNote()
        {
            NavService.OpenSubWindow(Enums.AppSubWindow.AddHeadache, idUser, this, CurrentHeadacheNote.Localities);
        }

        public void UpdateTags(ObservableCollection<HeadacheLocality> types)
        {
            foreach (HeadacheLocality tag in types)
            {
                if (CurrentHeadacheNote.Localities.FirstOrDefault(pi => pi.LocalityName == tag.LocalityName) == null)
                    CurrentHeadacheNote.Localities.Add(tag);
            }

            for (int i = CurrentHeadacheNote.Localities.Count - 1; i >= 0; i--)
            {
                var item = CurrentHeadacheNote.Localities[i];
                if (!types.Any(t => t.LocalityName == item.LocalityName))
                    CurrentHeadacheNote.Localities.RemoveAt(i);
            }
        }
    }
}
