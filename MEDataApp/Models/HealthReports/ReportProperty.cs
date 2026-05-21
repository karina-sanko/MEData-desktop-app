using MEDataApp.Models.PhysioMetrics;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MEDataApp.Models.HealthReports
{
    public class ReportProperty: BaseChangedClass
    {
        public ObservableCollection<PhysioMetricType> SelectedPhysioMetrics = [];
        private DateTime selectedStartDate = DateTime.Now;
        private DateTime selectedEndDate = DateTime.Now;

        public DateTime SelectedStartDate
        {
            get => selectedStartDate;
            set
            {
                selectedStartDate = value;
                OnPropertyChanged();
            }
        }
        public DateTime SelectedEndDate
        {
            get => selectedEndDate;
            set
            {
                selectedEndDate = value;
                OnPropertyChanged();
            }
        }

        public bool IsAddBadHabits { get; set; } = false;
        public bool IsAddSickness { get; set; } = false;
        public bool IsAddIntolerance { get; set; } = false;
        public bool IsBloodTypeChecked { get; set; } = false;
        public bool IsMentalStateChecked { get; set; } = false;
        public bool IsSymptomChecked { get; set; } = false;
        public bool IsPainChecked { get; set; } = false;
        public bool IsHeadacheChecked { get; set; } = false;
    }
}
