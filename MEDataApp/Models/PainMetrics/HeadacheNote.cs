using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Linq;
using System.Collections.ObjectModel;
using MEDataApp.Models.MentalMetrics;

namespace MEDataApp.Models.PainMetrics
{
    public class HeadacheNote : BaseNoteClass
    {
        private DateTime endDate = DateTime.Now.AddHours(1);
        private int intensity = 0;
        private bool isNausea = false;
        private bool isAura = false;
        private bool isPhotophobia = false;
        private bool isPhonophobia = false;
        private bool isMedicaments = false;

        public ObservableCollection<HeadacheLocality> Localities { get; set; } = [];

        public new DateTime NoteDate
        {
            get => base.NoteDate;
            set
            {
                if (base.NoteDate != value)
                {
                    base.NoteDate = value;
                    OnPropertyChanged(nameof(HeadacheDuration));
                }
            }
        }

        public DateTime EndDate
        {
            get => endDate;
            set
            {
                if (endDate != value)
                {
                    endDate = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(HeadacheDuration));
                }
            }
        }
        public int Intensity
        {
            get => intensity;
            set
            {
                if (intensity != value)
                {
                    intensity = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(TextIntensity));
                }
            }
        }
        public bool IsNausea
        {
            get => isNausea;
            set
            {
                if (isNausea != value)
                {
                    isNausea = value;
                    OnPropertyChanged();
                }
            }
        }
        public bool IsAura
        {
            get => isAura;
            set
            {
                if (isAura != value)
                {
                    isAura = value;
                    OnPropertyChanged();
                }
            }
        }
        public bool IsPhotophobia
        {
            get => isPhotophobia;
            set
            {
                if (isPhotophobia != value)
                {
                    isPhotophobia = value;
                    OnPropertyChanged();
                }
            }
        }
        public bool IsPhonophobia
        {
            get => isPhonophobia;
            set
            {
                if (isPhonophobia != value)
                {
                    isPhonophobia = value;
                    OnPropertyChanged();
                }
            }
        }
        public bool IsMedicaments
        {
            get => isMedicaments;
            set
            {
                if (isMedicaments != value)
                {
                    isMedicaments = value;
                    OnPropertyChanged();
                }
            }
        }

        public string HeadacheDuration
        {
            get
            {
                TimeSpan diff = EndDate - NoteDate;

                int totalHours = (int)diff.TotalHours;
                int minutes = diff.Minutes;

                return $"{totalHours} год. {minutes} хв.";
            }
        }
        public string TextIntensity
        {
            get
            {
                string text = "";

                if (Intensity == 1)
                    text = "низький";
                else if (Intensity == 2)
                    text = "середній";
                else if (Intensity >= 3)
                    text = "високий";

                return text;
            }
        }

        public HeadacheNote() { }
        public HeadacheNote(Dictionary<string, object> metricDictionary, List<Dictionary<string, object>>? localityDictionary = null)
        {
            InitializationNote(metricDictionary);

            if (localityDictionary != null)
            {
                foreach (Dictionary<string, object> locality in localityDictionary)
                {
                    Localities.Add(new HeadacheLocality(locality));
                }
            }
        }

        public void CopyPropertyValuesFrom(HeadacheNote headache)
        {
            Id = headache.Id;
            Comments = headache.Comments;
            NoteDate = headache.NoteDate;
            EndDate = headache.EndDate;
            Intensity = headache.Intensity;
            IsNausea = headache.IsNausea;
            IsAura = headache.IsAura;
            IsPhotophobia = headache.IsPhotophobia;
            IsPhonophobia = headache.IsPhonophobia;
            IsMedicaments = headache.IsMedicaments;

            Localities.Clear();
            foreach (HeadacheLocality pain in headache.Localities)
            {
                Localities.Add(new HeadacheLocality
                {
                    //Id = pain.Id,
                    IdHeadacheNote = pain.IdHeadacheNote,
                    LocalityName = pain.LocalityName
                });
            }
        }
        
        private void InitializationNote(Dictionary<string, object> metricDictionary)
        {
            if (metricDictionary.TryGetValue("IdHeadacheNote", out object? obj) && obj != null)
                Id = Convert.ToInt32(obj);

            if (metricDictionary.TryGetValue("StartTime", out obj) && obj != null)
            {
                if (DateTime.TryParse(obj.ToString(), out DateTime parsedDate))
                    NoteDate = parsedDate;
                else
                    NoteDate = DateTime.MinValue;
            }

            if (metricDictionary.TryGetValue("EndTime", out obj) && obj != null)
            {
                if (DateTime.TryParse(obj.ToString(), out DateTime parsedDate))
                    EndDate = parsedDate;
                else
                    EndDate = DateTime.MinValue;
            }

            if (metricDictionary.TryGetValue("Intensity", out obj) && obj != null)
                Intensity = Convert.ToInt32(obj);

            if (metricDictionary.TryGetValue("IsNausea", out obj) && obj != null)
                IsNausea = Convert.ToBoolean(obj);
            else IsNausea = false;

            if (metricDictionary.TryGetValue("IsAura", out obj) && obj != null)
                IsAura = Convert.ToBoolean(obj);
            else IsAura = false;

            if (metricDictionary.TryGetValue("IsPhotophobia", out obj) && obj != null)
                IsPhotophobia = Convert.ToBoolean(obj);
            else IsPhotophobia = false;

            if (metricDictionary.TryGetValue("IsPhonophobia", out obj) && obj != null)
                IsPhonophobia = Convert.ToBoolean(obj);
            else IsPhonophobia = false;

            if (metricDictionary.TryGetValue("IsMedicaments", out obj) && obj != null)
                IsMedicaments = Convert.ToBoolean(obj);
            else IsMedicaments = false;

            if (metricDictionary.TryGetValue("Comments", out obj) && obj != null)
                Comments = obj.ToString();
        }

        public string StringHeadacheLocalities
        {
            get
            {
                string note = "";
                foreach (var item in Localities)
                {
                    if (note != "")
                        note += ", ";
                    note += $"{item.LocalityName}";
                }

                return note;
            }
        }
    }
}
