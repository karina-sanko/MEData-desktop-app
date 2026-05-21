using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace MEDataApp.Models.MentalMetrics
{
    public class MentalCriteria : BaseChangedClass
    {
        private int point = 0;
        private string name = string.Empty;
        private bool isVisible = true;

        public int Id { get; set; } = -1;
        public int IdCriteriaNote { get; set; } = -1;
        public string CriteriaName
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
                }
            }
        }

        public bool IsVisible
        {
            get => isVisible;
            set
            {
                if (isVisible != value)
                {
                    isVisible = value;
                    OnPropertyChanged();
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

        public MentalCriteria(Dictionary<string, object> criteriaDictionaries)
        {
            if (criteriaDictionaries.TryGetValue("IdCriteria", out object? idValue) && idValue != null)
                Id = Convert.ToInt32(idValue);

            if (criteriaDictionaries.TryGetValue("IdCriteriaNote", out object? idNoteValue) && idNoteValue != null)
                IdCriteriaNote = Convert.ToInt32(idNoteValue);
            else IdCriteriaNote = - 1;

            if (criteriaDictionaries.TryGetValue("CriteriaName", out object? wellBeingValue) && wellBeingValue != null)
                CriteriaName = wellBeingValue.ToString();

            if (criteriaDictionaries.TryGetValue("Point", out object? pointValue) && pointValue != null)
                Point = Convert.ToInt32(pointValue);
            else Point = 0;

            if (criteriaDictionaries.TryGetValue("IsVisible", out object? isVisibleValue) && isVisibleValue != null && isVisibleValue is bool boolValue)
                IsVisible = boolValue;
            else IsVisible = true;
        }

        public MentalCriteria(int id, string criteriaName)
        {
            Id = id;
            CriteriaName = criteriaName;
        }
    }
}
