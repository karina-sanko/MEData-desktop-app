using MEDataApp.Models.MentalMetrics;
using System.Collections.ObjectModel;

namespace MEDataApp.Models.SymptomMetrics
{
    public class SymptomState: BaseNoteClass
    {
        private string generalState = String.Empty;
        public string GeneralState
        {
            get => generalState;
            set
            {
                if (generalState != value)
                {
                    generalState = value;
                    OnPropertyChanged();
                }
            }
        }
        public ObservableCollection<SymptomTag> SymptomTags { get; set; } = [];

        public string StringSymptomTags
        {
            get
            {
                string note = "";
                foreach (var item in SymptomTags)
                {
                    if (note != "")
                        note += ", ";
                    note += $"{item.SymptomTagName}";
                }

                return note;
            }
        }

        public SymptomState() {}
        public SymptomState(Dictionary<string, object> metricDictionary)
        {
            if (metricDictionary.TryGetValue("IdListGeneralNote", out object? value) && value != null)
                Id = Convert.ToInt32(value);

            if (metricDictionary.TryGetValue("GeneralState", out value) && value != null)
                GeneralState = value.ToString();

            if (metricDictionary.TryGetValue("Comments", out value) && value != null)
                Comments = value.ToString();

            if (metricDictionary.TryGetValue("NoteDate", out value) && value != null)
            {
                if (DateTime.TryParse(value.ToString(), out DateTime parsedDate))
                    NoteDate = parsedDate;
                else
                    NoteDate = DateTime.MinValue;
            }
        }
        public void CopyPropertyValuesFrom(SymptomState state)
        {
            Id = state.Id;
            GeneralState = state.GeneralState;
            Comments = state.Comments;
            NoteDate = state.NoteDate;
        }
    }
}
