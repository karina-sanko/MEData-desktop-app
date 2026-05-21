using MEDataApp.Models.HealthReports;
using MEDataApp.Models.MentalMetrics;
using MEDataApp.Models.PainMetrics;
using MEDataApp.Models.PhysioMetrics;
using MEDataApp.Models.SymptomMetrics;
using MEDataApp.Models.User;
using MEDataApp.MVVM;
using MEDataApp.Tools;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;

namespace MEDataApp.ViewModel.SupReportVM
{
    public class GenerateFDocReportVM : ViewModelBase
    {
        private int idUser;
        private ClassDataBase db;

        public event Action<string>? ErrorRequested;

        public UserInfo InfoUser;
        public ObservableCollection<AllPhysioNotesFromType> PhysioMetrics { get; set; } = [];
        public ObservableCollection<MentalState> MentalMetrics { get; set; } = [];
        public ObservableCollection<SymptomState> SymptomMetrics { get; set; } = [];
        public ObservableCollection<PainNote> PainNotes { get; set; } = [];
        public ObservableCollection<HeadacheNote> HeadacheNotes { get; set; } = [];
        ReportProperty RepProperty { get; set; } = new ReportProperty();

        private FlowDocument myReportDocument;
        public FlowDocument MyReportDocument
        {
            get => myReportDocument;
            set
            {
                myReportDocument = value;
                OnPropertyChanged();
            }
        }
        public GenerateFDocReportVM(int idUser, ReportProperty notesProperty)
        {
            this.idUser = idUser;
            RepProperty = notesProperty;
            db = ClassDataBase.GetInstance();
        }

        public void Load()
        {
            LoadUserData();

            if (RepProperty.SelectedPhysioMetrics.Count > 0)
            {
                LoadPhysioMetrics();
            }
            if (RepProperty.IsMentalStateChecked)
            {
                LoadMentalMetrics();
            }
            if (RepProperty.IsSymptomChecked)
            {
                LoadSymptomMetrics();
            }
            if (RepProperty.IsPainChecked)
            {
                LoadPainMetrics();
            }
            if (RepProperty.IsHeadacheChecked)
            {
                LoadHeadacheMetrics();
            }

            MyReportDocument = CreateReportDocument();
        }

        private void LoadPhysioMetrics()
        {
            try
            {
                PhysioMetrics.Clear();

                foreach (PhysioMetricType types in RepProperty.SelectedPhysioMetrics)
                {
                    string propertiesQuery = "SELECT LPN.IdListPropertyNote, LPN.Comments, LPN.NoteDate, PMT.IdPMType, PMT.PMName " +
                        "FROM TBL_ListPropertyNote LPN " +
                        "JOIN TBL_PropertyNote PN USING(IdListPropertyNote) " +
                        "JOIN TBL_PhysioMetricProperty PMP USING(IdPMProperty) " +
                        "JOIN TBL_PhysioMetricType PMT USING(IdPMType) " +
                        $"WHERE PMT.IdPMType = {types.IdPMType} AND IdUser = {idUser} AND NoteDate < '{RepProperty.SelectedEndDate.AddDays(1):yyyy-MM-dd}' " +
                        $"AND NoteDate > '{RepProperty.SelectedStartDate:yyyy-MM-dd}' " +
                        "GROUP BY LPN.IdListPropertyNote, LPN.Comments, LPN.NoteDate " +
                        "ORDER BY LPN.NoteDate DESC; ";

                    var notesDictionary = db.ExecuteListDictionary(propertiesQuery);
                    if (notesDictionary is not { Count: > 0 }) continue;

                    var obj = new AllPhysioNotesFromType(notesDictionary);

                    foreach (var note in obj.PhysioNotes)
                    {
                        string query = $"SELECT IdPMProperty, PMPropertyName, PMUnit, IdPropertyNote, IdPMProperty, IdListPropertyNote, Point " +
                            $"FROM TBL_ListPropertyNote JOIN TBL_PropertyNote USING(IdListPropertyNote) " +
                            $"JOIN TBL_PhysioMetricProperty USING(IdPMProperty) WHERE IdListPropertyNote = {note.Id};";

                        var result = db.ExecuteListDictionary(query);
                        note.PhysioProperties.Clear();

                        foreach (var dp in result)
                        {
                            note.PhysioProperties.Add(new PhysioProperty(dp));
                        }

                        note.IdPMType = types.IdPMType;
                        note.PMTypeName = types.PMName;
                    }

                    PhysioMetrics.Add(obj);
                }
            }
            catch
            {
                ErrorRequested?.Invoke("На жаль, сталася помилка при завантаженні даних");
            }
        }

        private void LoadMentalMetrics()
        {
            try
            {
                MentalMetrics.Clear();

                string query = "SELECT IdListMentalNote, WellBeing, Emotions, Comments, NoteDate FROM TBL_ListMentalNote " +
                    $"WHERE IdUser = {idUser} AND NoteDate < '{RepProperty.SelectedEndDate.AddDays(1):yyyy-MM-dd}' " +
                    $"AND NoteDate > '{RepProperty.SelectedStartDate:yyyy-MM-dd}' ORDER BY NoteDate DESC;";

                var result = db.ExecuteListDictionary(query);

                foreach (var dict in result)
                {
                    var note = new MentalState(dict);
                    MentalMetrics.Add(note);

                    string innerQuery = $"SELECT mcn.IdCriteriaNote, mc.IdCriteria, mc.CriteriaName, mcn.Point, mcn.IdListMentalNote " +
                        $"FROM TBL_MentalCriteria mc " +
                        $"LEFT JOIN TBL_MentalCriteriaNote mcn ON mc.IdCriteria = mcn.IdCriteria " +
                        $"WHERE mcn.IdListMentalNote = {note.Id} AND (mc.IsVisible = 1 OR (mc.IdUser IS NULL OR mc.IdUser = {idUser}));";

                    var innerResult = db.ExecuteListDictionary(innerQuery);
                    note.MentalCriteries.Clear();

                    foreach (var dp in innerResult)
                    {
                        note.MentalCriteries.Add(new MentalCriteria(dp));
                    }
                }
            }
            catch
            {
                ErrorRequested?.Invoke("На жаль, сталася помилка при завантаженні даних");
            }
        }

        private void LoadSymptomMetrics()
        {
            try
            {
                SymptomMetrics.Clear();

                string query = "SELECT IdListGeneralNote, GeneralState, Comments, NoteDate FROM TBL_ListGeneralState " +
                    $"WHERE IdUser = {idUser} AND NoteDate < '{RepProperty.SelectedEndDate.AddDays(1):yyyy-MM-dd}' " +
                    $"AND NoteDate > '{RepProperty.SelectedStartDate:yyyy-MM-dd}' ORDER BY NoteDate DESC;";

                var result = db.ExecuteListDictionary(query);

                foreach (var dict in result)
                {
                    var note = new SymptomState(dict);
                    SymptomMetrics.Add(note);

                    string innerQuery = $"SELECT IdGeneralTagNote, IdSymptomTag, SymptomTagName, TagCategory " +
                        $"FROM TBL_SymptomTag JOIN TBL_GeneralTagNote USING(IdSymptomTag) " +
                        $"WHERE IdListGeneralNote = {note.Id};";

                    var innerResult = db.ExecuteListDictionary(innerQuery);
                    note.SymptomTags.Clear();

                    foreach (var dp in innerResult)
                    {
                        note.SymptomTags.Add(new SymptomTag(dp));
                    }
                }
            }
            catch
            {
                ErrorRequested?.Invoke("На жаль, сталася помилка при завантаженні даних");
            }
        }

        private void LoadPainMetrics()
        {
            try
            {
                PainNotes.Clear();

                string query = "SELECT IdPainNote, Comments, NoteDate FROM TBL_ListPainNote " +
                    $"WHERE IdUser = {idUser} AND NoteDate < '{RepProperty.SelectedEndDate.AddDays(1):yyyy-MM-dd}' " +
                    $"AND NoteDate > '{RepProperty.SelectedStartDate:yyyy-MM-dd}' ORDER BY NoteDate DESC;";

                var result = db.ExecuteListDictionary(query);

                foreach (var dict in result)
                {
                    var note = new PainNote(dict);
                    PainNotes.Add(note);

                    string innerQuery = $"SELECT IdPainType, IdPainNote, PainName, PainCategoryName, Point " +
                        $"FROM TBL_PainType " +
                        $"JOIN TBL_PainTypeNote USING(IdPainType) " +
                        $"JOIN TBL_ListPainNote USING(IdPainNote) " +
                        $"WHERE IdPainNote = {note.Id};";

                    var innerResult = db.ExecuteListDictionary(innerQuery);
                    note.PainItems.Clear();

                    foreach (var dp in innerResult)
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

        private void LoadHeadacheMetrics()
        {
            try
            {
                HeadacheNotes.Clear();

                string query = $"SELECT IdHeadacheNote, StartTime, EndTime, Intensity, IsNausea, IsAura, IsPhotophobia, IsPhonophobia, IsMedicaments, Comments " +
                    $"FROM TBL_HeadacheNote " +
                    $"WHERE IdUser = {idUser} AND StartTime < '{RepProperty.SelectedEndDate.Date.AddDays(1):yyyy-MM-dd}' " +
                    $"AND StartTime > '{RepProperty.SelectedStartDate:yyyy-MM-dd}' ORDER BY StartTime DESC;";

                var result = db.ExecuteListDictionary(query);

                foreach (var dict in result)
                {
                    var note = new HeadacheNote(dict);
                    HeadacheNotes.Add(note);

                    string innerQuery = $"SELECT IdLocalityNote, IdHeadacheNote, LocalityName " +
                        $"FROM TBL_LocalityHeadacheNote " +
                        $"WHERE IdHeadacheNote = {note.Id};";

                    var innerResult = db.ExecuteListDictionary(innerQuery);
                    note.Localities.Clear();

                    foreach (var dp in innerResult)
                    {
                        note.Localities.Add(new HeadacheLocality(dp));
                    }
                }
            }
            catch
            {
                ErrorRequested?.Invoke("На жаль, сталася помилка при завантаженні даних");
            }
        }

        public void LoadUserData()
        {
            try
            {
                string userQuery = $"SELECT UserName, UserBirthday, UserBloodType FROM TBL_User WHERE IdUser = {idUser}";
                Dictionary<string, object> notesDictionary = db.ExecuteDictionary(userQuery);

                InfoUser = new UserInfo(notesDictionary);
                InfoUser.Id = idUser;

                if (RepProperty.IsAddIntolerance)
                {
                    string intoleranseQuery = $"SELECT IdIntolerance, IntoleranceName  FROM TBL_Intolerance WHERE IdUser = {idUser}";
                    List<Dictionary<string, object>> intoleranseDictionary = db.ExecuteListDictionary(intoleranseQuery);
                    foreach (var dict in intoleranseDictionary)
                    {
                        InfoUser.UserIntoleranses.Add(new UserIntoleranse(dict));
                    }
                }
                if (RepProperty.IsAddSickness)
                {
                    string sicknessQuery = $"SELECT IdSickness , SicknessName FROM TBL_Sickness WHERE IdUser = {idUser}";
                    List<Dictionary<string, object>> sicknessDictionary = db.ExecuteListDictionary(sicknessQuery);
                    foreach (var dict in sicknessDictionary)
                    {
                        InfoUser.UserSicknesses.Add(new UserSickness(dict));
                    }
                }
                if (RepProperty.IsAddBadHabits)
                {
                    string habitQuery = $"SELECT IdBadHabit, BadHabitName FROM TBL_BadHabits WHERE IdUser = {idUser};";
                    List<Dictionary<string, object>> habitDictionary = db.ExecuteListDictionary(habitQuery);
                    foreach (var dict in habitDictionary)
                    {
                        InfoUser.UserBadHabits.Add(new UserBadHabit(dict));
                    }
                }
            }
            catch
            {
                ErrorRequested?.Invoke("На жаль, сталася помилка при завантаженні даних");
            }
        }

        public FlowDocument CreateReportDocument()
        {
            var document = new FlowDocument
            {
                FontFamily = new FontFamily("Segoe UI"), // або BaseFontFamily, якщо є
                FontSize = 18,
                PagePadding = new Thickness(20),
                ColumnWidth = double.PositiveInfinity,
                Background = Brushes.White,
                PageHeight = 1056,
            };

            // Заголовок
            var titleParagraph = new Paragraph { TextAlignment = TextAlignment.Center };
            var titleRun = new Run();
            titleRun.Text = $"Звіт за {RepProperty.SelectedStartDate:dd.MM.yyyy} - {RepProperty.SelectedEndDate:dd.MM.yyyy}";
            titleParagraph.Inlines.Add(titleRun);
            document.Blocks.Add(titleParagraph);

            // Секція "Особиста інформація"
            var personalInfoSection = new Section
            {
                BorderBrush = Brushes.Black,
                BorderThickness = new Thickness(1),
                Padding = new Thickness(10),
            };


            personalInfoSection.Blocks.Add(CreateHeaderParagraph("Особиста інформація"));
            personalInfoSection.Blocks.Add(CreateInfoParagraph("Ім'я: ", InfoUser.UserName));
            personalInfoSection.Blocks.Add(CreateInfoParagraph("Дата народження: ", InfoUser.UserBirthday.ToString("dd.MM.yyyy")));

            if (RepProperty.IsBloodTypeChecked)
                personalInfoSection.Blocks.Add(CreateInfoParagraph("Група крові: ", InfoUser.UserBloodType));
            if (RepProperty.IsAddIntolerance)
                personalInfoSection.Blocks.Add(CreateInfoParagraph("Алергії та непереносимості: ", InfoUser.GetStringIntoleranses));
            if (RepProperty.IsAddSickness)
                personalInfoSection.Blocks.Add(CreateInfoParagraph("Хвороби: ", InfoUser.GetStringSicknesses));
            if (RepProperty.IsAddBadHabits)
                personalInfoSection.Blocks.Add(CreateInfoParagraph("Погані звички: ", InfoUser.GetStringBadHabits));
            
            document.Blocks.Add(personalInfoSection);
            
            
            // Вимірювані показники            
            if (PhysioMetrics.Count > 0)
            {
                var infoSection = new Section
                {
                    BorderBrush = Brushes.Black,
                    BorderThickness = new Thickness(1),
                    Padding = new Thickness(10),
                    Margin = new Thickness(0, 10, 0, 0),
                };

                infoSection.Blocks.Add(CreateHeaderParagraph("Вимірювані показники"));

                foreach ( var physio in PhysioMetrics)
                {
                    infoSection.Blocks.Add(CreateHeaderParagraph(physio.GetNotesType));

                    string oldDate = "";
                    foreach (var note in physio.PhysioNotes)
                    {
                        if (note.StringNoteDate != oldDate)
                        {
                            infoSection.Blocks.Add(CreateHeaderParagraph(note.StringNoteDate));
                            oldDate = note.StringNoteDate;

                            infoSection.Blocks.Add(CreateInfoParagraph(note.OnlyNoteTime.ToString("HH:mm"), $" | {note.StringNoteData}"));
                        }
                    }
                }

                document.Blocks.Add(infoSection);
            }

            // Психічний стан            
            if (MentalMetrics.Count > 0)
            {
                var infoSection = new Section
                {
                    BorderBrush = Brushes.Black,
                    BorderThickness = new Thickness(1),
                    Padding = new Thickness(10),
                    Margin = new Thickness(0, 10, 0, 0),
                };

                infoSection.Blocks.Add(CreateHeaderParagraph("Психічний стан"));

                string oldDate = "";
                foreach (var mental in MentalMetrics)
                {
                    if (mental.StringNoteDate != oldDate)
                    {
                        infoSection.Blocks.Add(CreateHeaderParagraph(mental.StringNoteDate));
                        oldDate = mental.StringNoteDate;
                    }

                    infoSection.Blocks.Add(CreateBoldParagraph($"{mental.OnlyNoteTime:HH:mm} | {mental.WellBeing} | {mental.Emotions}"));
                    infoSection.Blocks.Add(CreateTextParagraph(mental.StringMentalCriteries));
                }

                document.Blocks.Add(infoSection);
            }

            // Симптоми         
            if (SymptomMetrics.Count > 0)
            {
                var infoSection = new Section
                {
                    BorderBrush = Brushes.Black,
                    BorderThickness = new Thickness(1),
                    Padding = new Thickness(10),
                    Margin = new Thickness(0, 10, 0, 0),
                };

                infoSection.Blocks.Add(CreateHeaderParagraph("Симптоми"));

                string oldDate = "";
                foreach (var symptom in SymptomMetrics)
                {
                    if (symptom.StringNoteDate != oldDate)
                    {
                        infoSection.Blocks.Add(CreateHeaderParagraph(symptom.StringNoteDate));
                        oldDate = symptom.StringNoteDate;
                    }

                    infoSection.Blocks.Add(CreateBoldParagraph($"{symptom.OnlyNoteTime:HH:mm} | {symptom.GeneralState}"));

                    string tags = symptom.StringSymptomTags;
                    if (tags != "")
                        infoSection.Blocks.Add(CreateTextParagraph(tags));
                }

                document.Blocks.Add(infoSection);
            }
            
            // Загальний біль         
            if (PainNotes.Count > 0)
            {
                var infoSection = new Section
                {
                    BorderBrush = Brushes.Black,
                    BorderThickness = new Thickness(1),
                    Padding = new Thickness(10),
                    Margin = new Thickness(0, 10, 0, 0),
                };

                infoSection.Blocks.Add(CreateHeaderParagraph("Біль"));

                string oldDate = "";
                foreach (var symptom in PainNotes)
                {
                    if (symptom.StringNoteDate != oldDate)
                    {
                        infoSection.Blocks.Add(CreateHeaderParagraph(symptom.StringNoteDate));
                        oldDate = symptom.StringNoteDate;
                    }

                    infoSection.Blocks.Add(CreateBoldParagraph($"{symptom.OnlyNoteTime:HH:mm}"));
                    infoSection.Blocks.Add(CreateTextParagraph(symptom.StringPainItems));
                }

                document.Blocks.Add(infoSection);
            }
            
            
            // Головний біль         
            if (HeadacheNotes.Count > 0)
            {
                var infoSection = new Section
                {
                    BorderBrush = Brushes.Black,
                    BorderThickness = new Thickness(1),
                    Padding = new Thickness(10),
                    Margin = new Thickness(0, 10, 0, 0),
                };

                infoSection.Blocks.Add(CreateHeaderParagraph("Головний біль"));

                string oldDate = "";
                foreach (var symptom in HeadacheNotes)
                {
                    if (symptom.StringNoteDate != oldDate)
                    {
                        infoSection.Blocks.Add(CreateHeaderParagraph(symptom.StringNoteDate));
                        oldDate = symptom.StringNoteDate;
                    }

                    string isMedicamentsText = "";
                    if (symptom.IsMedicaments)
                        isMedicamentsText = "| прийняття ліків";

                    infoSection.Blocks.Add(CreateBoldParagraph($"{symptom.OnlyNoteTime:HH:mm} | " +
                        $"{symptom.HeadacheDuration} | {symptom.TextIntensity} {isMedicamentsText}"));

                    List<string> parts = new List<string>();

                    if (symptom.IsNausea)
                        parts.Add("нудота");
                    if (symptom.IsAura)
                        parts.Add("аура");
                    if (symptom.IsPhotophobia)
                        parts.Add("фотофобія");
                    if (symptom.IsPhonophobia)
                        parts.Add("фонофобія");

                    string supText = string.Join(" | ", parts);

                    if (supText != "")
                        infoSection.Blocks.Add(CreateTextParagraph($"{supText}"));
                    infoSection.Blocks.Add(CreateTextParagraph(symptom.StringHeadacheLocalities));
                }

                document.Blocks.Add(infoSection);
            }


            return document;
        }

        private Paragraph CreateInfoParagraph(string boldLabel, string label)
        {
            var paragraph = new Paragraph { Margin = new Thickness(0, 5, 0, 0) };

            var boldRun = new Run(boldLabel) { FontWeight = FontWeights.Bold };
            var valueRun = new Run(label);

            paragraph.Inlines.Add(boldRun);
            paragraph.Inlines.Add(valueRun);

            return paragraph;
        }
        private Paragraph CreateTextParagraph(string label)
        {
            var paragraph = new Paragraph { Margin = new Thickness(0, 5, 0, 0) };
            var valueRun = new Run(label);

            paragraph.Inlines.Add(valueRun);

            return paragraph;
        }
        private Paragraph CreateBoldParagraph(string boldLabel)
        {
            var paragraph = new Paragraph { Margin = new Thickness(0, 5, 0, 0) };

            var boldRun = new Run(boldLabel) { FontWeight = FontWeights.Bold };

            paragraph.Inlines.Add(boldRun);

            return paragraph;
        }
        private Paragraph CreateHeaderParagraph(string label)
        {
            var paragraph = new Paragraph { Margin = new Thickness(0, 5, 0, 0), TextAlignment = TextAlignment.Center };

            var boldRun = new Run(label) { FontWeight = FontWeights.Bold};

            paragraph.Inlines.Add(boldRun);

            return paragraph;
        }
    }
}
