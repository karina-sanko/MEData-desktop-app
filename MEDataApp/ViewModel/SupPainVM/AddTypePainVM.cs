using MEDataApp.Models.PainMetrics;
using MEDataApp.MVVM;
using MEDataApp.Tools;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;

namespace MEDataApp.ViewModel.SupPainVM
{
    public class AddTypePainVM : ViewModelBase
    {
        private int idUser;
        private string painCategory = string.Empty;
        private ObservableCollection<string> painCategories = [];
        private ObservableCollection<PainType> painTags = [];
        private ObservableCollection<PainType> selectedPainTags = [];
        private ClassDataBase db;
        private string searchText;
        private ViewModelBase vmBase;

        // Події
        public event Action<string> ErrorRequested;
        public event Action SaveRequested;

        // Команди
        public RelayCommand ClickTagsCommand => new RelayCommand(SelectTags);
        public RelayCommand ClickSelectedTagCommand => new RelayCommand(UnSelectTags);
        public RelayCommand SaveTagsCommand => new RelayCommand(execute => { SaveTags(); });

        public ICollectionView PainTagsView { get; set; }
        public ObservableCollection<string> PainCategories
        {
            get => painCategories;
            set
            {
                if (painCategories != value)
                {
                    painCategories = value;
                    OnPropertyChanged();
                }
            }
        }
        public ObservableCollection<PainType> PainTags
        {
            get => painTags;
            set
            {
                if (painTags != value)
                {
                    painTags = value;
                    OnPropertyChanged();
                }
            }
        }
        public ObservableCollection<PainType> SelectedPainTags
        {
            get => selectedPainTags;
            set
            {
                if (selectedPainTags != value)
                {
                    selectedPainTags = value;
                    OnPropertyChanged();
                }
            }
        }

        public string PainCategory
        {
            get => painCategory;
            set
            {
                if (painCategory != value)
                {
                    painCategory = value;
                    OnPropertyChanged();
                    UpdateTagFilter(value, SearchText);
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
                    UpdateTagFilter(PainCategory, value);
                }
            }
        }

        public AddTypePainVM(int idUser, ViewModelBase? vmBase = null, object? parameterNote = null)
        {
            this.idUser = idUser;
            db = ClassDataBase.GetInstance();

            PainCategory = "Всі";

            if (vmBase != null)
            {
                this.vmBase = vmBase;
            }

            if (parameterNote is ObservableCollection<PainType> st)
            {
                foreach (var item in st)
                {
                    SelectedPainTags.Add(item);
                }
            }

            PainTagsView = CollectionViewSource.GetDefaultView(PainTags);
        }

        public void LoadData()
        {
            LoadCategoryTags();
            LoadTags();
        }

        private void SelectTags(object objTag)
        {
            if (objTag is PainType tag && !SelectedPainTags.Any(t => t.Id == tag.Id))
                SelectedPainTags.Add(tag);
        }
        private void UnSelectTags(object objTag)
        {
            if (objTag is PainType tag)
                SelectedPainTags.Remove(tag);
        }

        private void LoadCategoryTags()
        {
            try
            {
                PainCategories = ClassSerialiaze.DeserializationFromXml<ObservableCollection<string>>(
                    @"..\..\..\Data\PainTypeCategories.xml");
            }
            catch (Exception ex)
            {
                ErrorRequested?.Invoke("Помилка отримання категорій");
            }
        }
        private void LoadTags()
        {
            List<Dictionary<string, object>> tagsDictionary = [];

            try
            {
                string query = "SELECT IdPainType, PainName, PainCategoryName FROM TBL_PainType;";
                tagsDictionary = db.ExecuteListDictionary(query);

                PainTags.Clear();

                foreach (Dictionary<string, object> tag in tagsDictionary)
                {
                    PainType symptom = new PainType(tag);
                    PainTags.Add(symptom);
                }
            }
            catch
            {
                ErrorRequested?.Invoke("На жаль, сталася помилка. Не можливо отримати дані про симптоми");
            }
        }

        private void SaveTags()
        {
            if (vmBase is GeneralPainInfoVM vm)
            {
                vm.UpdateTags(SelectedPainTags);
                SaveRequested?.Invoke();
            }
        }

        private void UpdateTagFilter(string category, string text)
        {
            if (PainTagsView == null)
                return;

            PainTagsView.Filter = tagObj =>
            {
                if (tagObj is PainType tag)
                {
                    bool categoryMatch = category == "Всі" || tag.PainCategoryName == category;
                    bool searchMatch = string.IsNullOrWhiteSpace(text) ||
                                       tag.PainName.Contains(text, StringComparison.OrdinalIgnoreCase);

                    return categoryMatch && searchMatch;
                }

                return false;
            };

            PainTagsView.Refresh();
        }
    }
}
