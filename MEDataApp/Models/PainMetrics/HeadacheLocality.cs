using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace MEDataApp.Models.PainMetrics
{
    public class HeadacheLocality : BaseChangedClass
    {
        private string name = string.Empty;

        //public int Id { get; set; } = -1;

        [XmlIgnore]
        public int IdHeadacheNote { get; set; } = -1;

        [XmlElement("LocalityName")]
        public string LocalityName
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

        public HeadacheLocality() { }

        public HeadacheLocality(Dictionary<string, object> localityDictionaries)
        {
            //if (localityDictionaries.TryGetValue("IdLocalityNote", out object? idValue) && idValue != null)
            //    Id = Convert.ToInt32(idValue);

            if (localityDictionaries.TryGetValue("IdHeadacheNote", out object? idNoteValue) && idNoteValue != null)
                IdHeadacheNote = Convert.ToInt32(idNoteValue);
            else IdHeadacheNote = -1;

            if (localityDictionaries.TryGetValue("LocalityName", out object? localityNameValue) && localityNameValue != null)
                LocalityName = localityNameValue.ToString();
        }
    }
}
