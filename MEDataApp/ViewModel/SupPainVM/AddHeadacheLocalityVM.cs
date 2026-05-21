using MEDataApp.Models.PainMetrics;
using MEDataApp.MVVM;
using MEDataApp.Tools;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;

namespace MEDataApp.ViewModel.SupPainVM
{
    public class AddHeadacheLocalityVM : ViewModelBase
    {
        private int idUser;
        private ObservableCollection<HeadacheLocality> localityTags = [];
        private ObservableCollection<HeadacheLocality> selectedLocalityTags = [];
        private string searchText;
        private ViewModelBase vmBase;

        public event Action<string> ErrorRequested;
        public event Action SaveRequested;

        // Команди
        public RelayCommand ClickTagsCommand => new RelayCommand(SelectTags);
        public RelayCommand ClickSelectedTagCommand => new RelayCommand(UnSelectTags);
        public RelayCommand SaveTagsCommand => new RelayCommand(execute => { SaveTags(); });

        public ICollectionView LocalityView { get; set; }

        public ObservableCollection<HeadacheLocality> LocalityTags
        {
            get => localityTags;
            set
            {
                if (localityTags != value)
                {
                    localityTags = value;
                    OnPropertyChanged();
                }
            }
        }
        public ObservableCollection<HeadacheLocality> SelectedLocalityTags
        {
            get => selectedLocalityTags;
            set
            {
                if (selectedLocalityTags != value)
                {
                    selectedLocalityTags = value;
                    OnPropertyChanged();
                }
            }
        }
        public string SearchText
        {
            get => searchText;
            set
            {
                if (searchText != value)
                {
                    searchText = value;
                    OnPropertyChanged();
                    UpdateLocalityFilter(value);
                }
            }
        }

        public AddHeadacheLocalityVM(int idUser, ViewModelBase? vmBase = null, object? parameterNote = null)
        {
            this.idUser = idUser;

            if (vmBase != null)
            {
                this.vmBase = vmBase;
            }

            if (parameterNote is ObservableCollection<HeadacheLocality> st)
            {
                foreach (var item in st)
                {
                    SelectedLocalityTags.Add(item);
                }
            }

            LocalityView = CollectionViewSource.GetDefaultView(LocalityTags);
        }

        public void LoadData()
        {
            LoadLocalityTags();
        }

        private void SelectTags(object objTag)
        {
            if (objTag is HeadacheLocality tag && !SelectedLocalityTags.Any(t => t.LocalityName == tag.LocalityName))
                SelectedLocalityTags.Add(tag);
        }
        private void UnSelectTags(object objTag)
        {
            if (objTag is HeadacheLocality tag)
                SelectedLocalityTags.Remove(tag);
        }

        private void LoadLocalityTags()
        {
            try
            {
                ObservableCollection<HeadacheLocality> sup = [];
                sup = ClassSerialiaze.DeserializationFromXml<ObservableCollection<HeadacheLocality>>(
                    @"..\..\..\Data\HeadacheLocality.xml");

                foreach (var item in sup)
                    LocalityTags.Add(item);
            }
            catch (Exception ex)
            {
                ErrorRequested?.Invoke("Помилка отримання категорій");
            }
        }
        private void SaveTags()
        {
            if (vmBase is HeadacheInfoVM vm)
            {
                vm.UpdateTags(SelectedLocalityTags);
                SaveRequested?.Invoke();
            }
        }

        private void UpdateLocalityFilter(string text)
        {
            if (LocalityView == null)
                return;

            LocalityView.Filter = tagObj =>
            {
                if (tagObj is HeadacheLocality tag)
                {
                    return string.IsNullOrWhiteSpace(text) || tag.LocalityName.Contains(text, StringComparison.OrdinalIgnoreCase);
                }

                return false;
            };

            LocalityView.Refresh();
        }
    }
}
