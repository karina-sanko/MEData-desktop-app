namespace MEDataApp.Models.PhysioMetrics
{
    public class PhysioProperty: BaseChangedClass
    {
        public event EventHandler? PointChanged;

        private string point = string.Empty;
        public int IdPMProperty {  get; set; } 
        public int IdPropertyNote {  get; set; } 
        public int IdListPropertyNote {  get; set; } 
        public string PMPropertyName { get; set; }
        public string PMUnit { get; set; }
        public string Point
        {
            get => point;
            set
            {
                if (point != value)
                {
                    point = value;
                    OnPropertyChanged();
                    PointChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        public PhysioProperty() { }
        public PhysioProperty(Dictionary<string, object> propertyDictionaries)
        {
            if (propertyDictionaries.TryGetValue("IdPMProperty", out object? value) && value != null)
                IdPMProperty = Convert.ToInt32(value);

            if (propertyDictionaries.TryGetValue("IdPropertyNote", out value) && value != null)
                IdPropertyNote = Convert.ToInt32(value);
            else IdPropertyNote = -1;

            if (propertyDictionaries.TryGetValue("IdListPropertyNote", out value) && value != null)
                IdListPropertyNote = Convert.ToInt32(value);
            else IdListPropertyNote = -1;

            if (propertyDictionaries.TryGetValue("PMPropertyName", out value) && value != null)
                PMPropertyName = value.ToString();

            if (propertyDictionaries.TryGetValue("PMUnit", out value) && value != null)
                PMUnit = value.ToString();
            
            if (propertyDictionaries.TryGetValue("Point", out value) && value != null)
                Point = value.ToString();
        }
    }
}
