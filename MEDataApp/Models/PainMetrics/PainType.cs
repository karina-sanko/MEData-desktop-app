namespace MEDataApp.Models.PainMetrics
{
    public class PainType : BaseChangedClass
    {
        private int point = 0;
        private string name = string.Empty;

        public int Id { get; set; } = -1;
        public int IdPainNote { get; set; } = -1;
        public string PainCategoryName { get; set; } = string.Empty;
        public string PainName
        {
            get => name;
            set
            {
                if (name != value)
                {
                    name = value;
                    OnPropertyChanged();
                }
            }
        }
        public int Point
        {
            get => point;
            set
            {
                if (point != value)
                {
                    point = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(TextPoint));
                }
            }
        }
        public string TextPoint
        {
            get
            {
                string text = "";

                if (Point == 1)
                    text = "низький";
                else if (Point == 2)
                    text = "середній";
                else if (Point >= 3)
                    text = "високий";

                return text;
            }
        }


        public PainType() { }

        public PainType(Dictionary<string, object> painTypeDictionaries)
        {
            if (painTypeDictionaries.TryGetValue("IdPainType", out object? idValue) && idValue != null)
                Id = Convert.ToInt32(idValue);

            if (painTypeDictionaries.TryGetValue("IdPainNote", out object? idNoteValue) && idNoteValue != null)
                IdPainNote = Convert.ToInt32(idNoteValue);
            else IdPainNote = -1;

            if (painTypeDictionaries.TryGetValue("PainName", out object? painNameValue) && painNameValue != null)
                PainName = painNameValue.ToString();

            if (painTypeDictionaries.TryGetValue("PainCategoryName", out object? painCategoryNameValue) && painCategoryNameValue != null)
                PainCategoryName = painCategoryNameValue.ToString();

            if (painTypeDictionaries.TryGetValue("Point", out object? pointValue) && pointValue != null)
                Point = Convert.ToInt32(pointValue);
            else Point = 0;
        }
    }
}
