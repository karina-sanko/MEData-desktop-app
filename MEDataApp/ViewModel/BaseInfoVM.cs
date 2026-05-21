using MEDataApp.Interfaces;
using MEDataApp.MVVM;
using MEDataApp.Tools;

namespace MEDataApp.ViewModel
{
    public class BaseInfoVM : ViewModelBase
    {
        // Поля
        protected int idUser;
        protected ClassDataBase db;
        protected ViewModelBase? vmBase = null;
        protected bool isNewNote = true;
        private DateTime selectedDate = DateTime.Now;
        private int selectedMinute = DateTime.Now.Minute - (DateTime.Now.Minute % 5);
        private int selectedHour = DateTime.Now.Hour;
        private bool isCurrentTime = true;
        private string checkBoxText = "Поточний час";

        protected INavigationService NavService { get; set; } = new NavigationService();

        public DateTime SelectedDate
        {
            get => selectedDate;
            set
            {
                selectedDate = value;
                OnPropertyChanged();
            }
        }
        public int SelectedMinute
        {
            get => selectedMinute;
            set
            {
                selectedMinute = value;
                OnPropertyChanged();
            }
        }
        public int SelectedHour
        {
            get => selectedHour;
            set
            {
                selectedHour = value;
                OnPropertyChanged();
            }
        }
        public bool IsCurrentTimeChecked
        {
            get => isCurrentTime;
            set
            {
                if (isCurrentTime != value)
                {
                    isCurrentTime = value;
                    OnPropertyChanged();
                }
            }
        }
        public string CheckBoxText
        {
            get => checkBoxText;
            set
            {
                if (checkBoxText != value)
                {
                    checkBoxText = value;
                    OnPropertyChanged();
                }
            }
        }
    }
}
