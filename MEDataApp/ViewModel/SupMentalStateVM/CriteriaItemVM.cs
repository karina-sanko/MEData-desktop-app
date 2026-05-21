using MEDataApp.Models.MentalMetrics;
using MEDataApp.MVVM;

namespace MEDataApp.ViewModel.SupMentalStateVM
{
    public class CriteriaItemVM: ViewModelBase
    {
        private MentalCriteria itemCriteria;
        private string buttonVisibleContent;

        public event Action<CriteriaItemVM> EditNameCriteria;
        public event Action<CriteriaItemVM> ChangeVisibleCriteria;

        public RelayCommand EditCriteriaCommand => new RelayCommand(execute => { EditCriteria(); });
        public RelayCommand ChangeVisibleCommand => new RelayCommand(execute => { ChangeVisible(); });

        public MentalCriteria ItemCriteria
        {
            get => itemCriteria;
            set
            {
                if (itemCriteria != value)
                {
                    itemCriteria = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsVisible => ItemCriteria.IsVisible;

        public string ButtonVisibleContent
        {
            get => buttonVisibleContent;
            set
            {
                if (buttonVisibleContent != value)
                {
                    buttonVisibleContent = value;
                    OnPropertyChanged();
                }
            }
        }

        public CriteriaItemVM(MentalCriteria obj)
        {
            ItemCriteria = obj;
            if (obj.IsVisible)
                ButtonVisibleContent = "-";
            else ButtonVisibleContent = "+";
        }

        private void ChangeVisible()
        {
            ChangeVisibleCriteria?.Invoke(this);

            if (ItemCriteria.IsVisible)
                ButtonVisibleContent = "-";
            else ButtonVisibleContent = "+";
        }

        private void EditCriteria()
        {
            EditNameCriteria?.Invoke(this);
        }
    }
}
