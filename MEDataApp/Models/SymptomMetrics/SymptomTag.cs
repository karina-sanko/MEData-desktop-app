namespace MEDataApp.Models.SymptomMetrics
{
    public class SymptomTag : BaseChangedClass
    {
        private string symptomTagName;
        public int Id { get; set; } = -1;
        public int IdGeneralTagNote { get; set; } = -1;
        public string CategoryName { get; set; } = string.Empty;
        public string SymptomTagName
        {
            get => symptomTagName;
            set
            {
                if (symptomTagName != value)
                {
                    symptomTagName = value;
                    OnPropertyChanged();
                }
            }
        }

        public SymptomTag(Dictionary<string, object> criteriaDictionaries)
        {
            if (criteriaDictionaries.TryGetValue("IdSymptomTag", out object? idValue) && idValue != null)
                Id = Convert.ToInt32(idValue);

            if (criteriaDictionaries.TryGetValue("IdGeneralTagNote", out object? idNoteValue) && idNoteValue != null)
                IdGeneralTagNote = Convert.ToInt32(idNoteValue);
            else IdGeneralTagNote = -1;

            if (criteriaDictionaries.TryGetValue("SymptomTagName", out object? wellBeingValue) && wellBeingValue != null)
                SymptomTagName = wellBeingValue.ToString();
            if (criteriaDictionaries.TryGetValue("TagCategory", out object? tagCategoryValue) && tagCategoryValue != null)
                CategoryName = tagCategoryValue.ToString();
        }

        public SymptomTag(int id, string symptomTagName)
        {
            Id = id;
            SymptomTagName = symptomTagName;
        }
    }
}
