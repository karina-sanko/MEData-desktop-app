using MEDataApp.Models.PhysioMetrics;
using MEDataApp.ViewModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls.Primitives;
using System.Xml.Linq;

namespace MEDataApp.Models.MentalMetrics
{
    public class MentalState : BaseNoteClass
    {
        private string wellBeing = String.Empty;
        private string emotions = String.Empty;
        public string WellBeing
        {
            get => wellBeing;
            set
            {
                if (wellBeing != value)
                {
                    wellBeing = value;
                    OnPropertyChanged();
                }
            }
        }
        public string Emotions
        {
            get => emotions;
            set
            {
                if (emotions != value)
                {
                    emotions = value;
                    OnPropertyChanged();
                }
            }
        }

        public string StringMentalCriteries
        {
            get
            {
                string note = "";
                foreach (var item in MentalCriteries)
                {
                    if (note != "")
                        note += "\n";
                    note += $"{item.CriteriaName} : {item.TextPoint}";
                }

                return note;
            }
        }

        public ObservableCollection<MentalCriteria> MentalCriteries { get; set; } = [];


        public MentalState()
        {
            MentalCriteries.CollectionChanged += (_, _) => OnPropertyChanged(nameof(StringMentalCriteries));
        }

        public MentalState(Dictionary<string, object> metricDictionary, List<Dictionary<string, object>>? criteriaDictionary = null) 
        {
            if (metricDictionary.TryGetValue("IdListMentalNote", out object? idValue) && idValue != null)
                Id = Convert.ToInt32(idValue);

            if (metricDictionary.TryGetValue("WellBeing", out object? wellBeing) && wellBeing != null)
                WellBeing = wellBeing.ToString();

            if (metricDictionary.TryGetValue("Emotions", out object? emotions) && emotions != null)
                Emotions = emotions.ToString();

            if (metricDictionary.TryGetValue("Comments", out object? commentsValue) && commentsValue != null)
                Comments = commentsValue.ToString();

            if (metricDictionary.TryGetValue("NoteDate", out object? noteDate) && noteDate != null)
            {
                if (DateTime.TryParse(noteDate.ToString(), out DateTime parsedDate))
                    NoteDate = parsedDate;
                else
                    NoteDate = DateTime.MinValue;
            }

            if (criteriaDictionary != null)
            {
                foreach (Dictionary<string, object> property in criteriaDictionary)
                {
                    MentalCriteries.Add(new MentalCriteria(property));
                }
            }

            MentalCriteries.CollectionChanged += (_, _) => OnPropertyChanged(nameof(StringMentalCriteries));
        }
        public void CopyPropertyValuesFrom(MentalState state)
        {
            Id = state.Id;
            WellBeing = state.WellBeing;
            Emotions = state.Emotions;
            Comments = state.Comments;
            NoteDate = state.NoteDate;
        }
    }
}
