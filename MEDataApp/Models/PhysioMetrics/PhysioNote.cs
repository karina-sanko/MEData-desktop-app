using MEDataApp.Models.MentalMetrics;
using MEDataApp.Models.PainMetrics;
using MEDataApp.Models.SymptomMetrics;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MEDataApp.Models.PhysioMetrics
{
    public class PhysioNote: BaseNoteClass
    {
        public int IdPMType { get; set; }
        public string PMTypeName { get; set; } = string.Empty;

        public ObservableCollection<PhysioProperty> PhysioProperties { get; set; } = [];


        public string StringNoteData
        {
            get
            {
                string noteData = "";
                int i = 0;

                foreach (PhysioProperty property in PhysioProperties)
                {
                    if (i++ > 0)
                        noteData += " | ";
                    noteData += $"{property.PMPropertyName}: {property.Point} {property.PMUnit}";
                }

                return noteData;
            }
        }
        public PhysioNote() 
        {
            PhysioProperties.CollectionChanged += (_, _) => OnPropertyChanged(nameof(StringNoteData));
        }
        public PhysioNote(Dictionary<string, object> metricDictionary, List<Dictionary<string, object>>? propertyDictionary = null)
        {
            InitializationNote(metricDictionary);

            if (propertyDictionary != null)
            {
                foreach (Dictionary<string, object> property in propertyDictionary)
                {
                    PhysioProperty physio = new PhysioProperty(property);
                    PhysioProperties.Add(physio);
                }
            }

            PhysioProperties.CollectionChanged += (_, _) => OnPropertyChanged(nameof(StringNoteData));
        }

        public void CopyPropertyValuesFrom(PhysioNote note)
        {
            Id = note.Id;
            IdPMType = note.IdPMType;
            Comments = note.Comments;
            NoteDate = note.NoteDate;

            PhysioProperties.Clear();
            foreach (PhysioProperty prop in note.PhysioProperties)
            {
                PhysioProperties.Add(new PhysioProperty
                {
                    IdPMProperty = prop.IdPMProperty,
                    IdPropertyNote = prop.IdPropertyNote,
                    IdListPropertyNote = prop.IdListPropertyNote,
                    PMPropertyName = prop.PMPropertyName,
                    PMUnit = prop.PMUnit,
                    Point = prop.Point,
                });
            }
        }


        private void InitializationNote(Dictionary<string, object> metricDictionary)
        {
            if (metricDictionary.TryGetValue("IdListPropertyNote", out object? value) && value != null)
                Id = Convert.ToInt32(value);

            if (metricDictionary.TryGetValue("Comments", out value) && value != null)
                Comments = value.ToString();

            if (metricDictionary.TryGetValue("IdPMType", out value) && value != null)
                IdPMType = Convert.ToInt32(value);
            else IdPMType = -1;

            if (metricDictionary.TryGetValue("PMName", out value) && value != null)
                PMTypeName = value.ToString();

            if (metricDictionary.TryGetValue("NoteDate", out value) && value != null)
            {
                if (DateTime.TryParse(value.ToString(), out DateTime parsedDate))
                    NoteDate = parsedDate;
                else
                    NoteDate = DateTime.MinValue;
            }
        }
    }
}