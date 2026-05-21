using MEDataApp.Models.MentalMetrics;
using MEDataApp.Models.SymptomMetrics;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MEDataApp.Models.PainMetrics
{
    public class PainNote : BaseNoteClass
    {
        public ObservableCollection<PainType> PainItems { get; set; } = [];

        public PainNote() { }
        public PainNote(Dictionary<string, object> noteDictionary, List<Dictionary<string, object>>? painListDictionary = null)
        {
            InitializationNote(noteDictionary);

            if (painListDictionary != null)
            {
                foreach(Dictionary<string, object> d in painListDictionary)
                {
                    PainItems.Add(new PainType(d));
                }    
            }
        }

        public void CopyPropertyValuesFrom(PainNote state)
        {
            Id = state.Id;
            Comments = state.Comments;
            NoteDate = state.NoteDate;

            PainItems.Clear();
            foreach (PainType pain in state.PainItems)
            {
                PainItems.Add(new PainType
                {
                    Id = pain.Id,
                    IdPainNote = pain.IdPainNote,
                    PainName = pain.PainName,
                    PainCategoryName = pain.PainCategoryName,
                    Point = pain.Point
                });
            }
        }
        private void InitializationNote(Dictionary<string, object> noteDictionary)
        {
            if (noteDictionary.TryGetValue("IdPainNote", out object? idValue) && idValue != null)
                Id = Convert.ToInt32(idValue);

            if (noteDictionary.TryGetValue("Comments", out object? commentsValue) && commentsValue != null)
                Comments = commentsValue.ToString();

            if (noteDictionary.TryGetValue("NoteDate", out object? noteDate) && noteDate != null)
            {
                if (DateTime.TryParse(noteDate.ToString(), out DateTime parsedDate))
                    NoteDate = parsedDate;
                else
                    NoteDate = DateTime.MinValue;
            }
        }

        public string StringPainItems
        {
            get
            {
                string note = "";
                foreach (var item in PainItems)
                {
                    if (note != "")
                        note += "\n";
                    note += $"{item.PainName} : {item.TextPoint}";
                }

                return note;
            }
        }
    }
}
