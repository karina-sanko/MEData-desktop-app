using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace MEDataApp.Models.PhysioMetrics
{
    public class PhysioMetricType: BaseChangedClass
    {
        private bool isSelected = false;
        public int IdPMType { get; set; }
        public string PMName { get; set; } = string.Empty;
        public bool IsSelected
        {
            get => isSelected;
            set
            {
                isSelected = value;
                OnPropertyChanged();
            }
        }

        public PhysioMetricType(Dictionary<string, object> metricDictionary)
        {
            if (metricDictionary.TryGetValue("IdPMType", out object? value) && value != null)
                IdPMType = Convert.ToInt32(value);

            if (metricDictionary.TryGetValue("PMName", out value) && value != null)
                PMName = value.ToString();
        }
    }
}
