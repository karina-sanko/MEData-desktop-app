using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MEDataApp.Models.PhysioMetrics
{
    public class AllPhysioNotesFromType
    {
        public ObservableCollection<PhysioNote> PhysioNotes { get; set; } = [];

        public string GetNotesType
        {
            get
            {
                if (PhysioNotes.Count > 0)
                    return PhysioNotes[0].PMTypeName;

                return "";
            }
        }
        public string StringNoteDataWithDate
        {
            get
            {
                string noteData = "";
                string previousDate = "";
                int i = 0;

                foreach (PhysioNote property in PhysioNotes.OrderBy(p => p.NoteDate))
                {
                    string currentDate = property.StringNoteDate;

                    if (i++ > 0)
                        noteData += "\n";
                    if (currentDate != previousDate)
                    {
                        noteData += $"{currentDate} \n";
                        previousDate = currentDate;
                    }

                    noteData += $"{property.NoteDate :HH:mm}: | {property.StringNoteData}";
                }

                return noteData;
            }
        }

        public AllPhysioNotesFromType(List<Dictionary<string, object>> propertyDictionary)
        {
            foreach (Dictionary<string, object> property in propertyDictionary)
            {
                PhysioNotes.Add(new PhysioNote(property));
            }
        }
    }
}
