using MEDataApp.Models.SymptomMetrics;
using MEDataApp.MVVM;
using MEDataApp.Tools;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;

namespace MEDataApp.ViewModel.SupSymptomVM
{
    public class AddTagSymptomVM : ViewModelBase
    {
        private int idUser;
        private string symptomCategory = string.Empty;
        private ObservableCollection<string> symptomCategories = [];
        private ObservableCollection<SymptomTag> symptomTags = [];
        private ObservableCollection<SymptomTag> selectedSymptomTags = [];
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

        public ICollectionView TagsView { get; set; }
        public ObservableCollection<string> SymptomCategories
        {
            get => symptomCategories;
            set
            {
                if (symptomCategories != value)
                {
                    symptomCategories = value;
                    OnPropertyChanged();
                }
            }
        }
        public ObservableCollection<SymptomTag> SymptomTags
        {
            get => symptomTags;
            set
            {
                if (symptomTags != value)
                {
                    symptomTags = value;
                    OnPropertyChanged();
                }
            }
        }
        public ObservableCollection<SymptomTag> SelectedSymptomTags
        {
            get => selectedSymptomTags;
            set
            {
                if (selectedSymptomTags != value)
                {
                    selectedSymptomTags = value;
                    OnPropertyChanged();
                }
            }
        }

        public string SymptomCategory
        {
            get => symptomCategory;
            set
            {
                if (symptomCategory != value)
                {
                    symptomCategory = value;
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
                    UpdateTagFilter(SymptomCategory, value);
                }
            }
        }

        public AddTagSymptomVM(int idUser, ViewModelBase? vmBase = null, object? parameterNote = null)
        {
            this.idUser = idUser;
            db = ClassDataBase.GetInstance();

            SymptomCategory = "Всі";

            if (vmBase != null)
            {
                this.vmBase = vmBase;
            }

            if (parameterNote is ObservableCollection<SymptomTag> st)
            {
                foreach (var item in st)
                {
                    SelectedSymptomTags.Add(item);
                }
            }

            TagsView = CollectionViewSource.GetDefaultView(SymptomTags);
        }

        public void LoadData()
        {
            LoadCategoryTags();
            LoadTags();
        }

        private void SelectTags(object objTag)
        {
            if (objTag is SymptomTag tag && !SelectedSymptomTags.Any(t => t.Id == tag.Id))
                SelectedSymptomTags.Add(tag);
        }
        private void UnSelectTags(object objTag)
        {
            if (objTag is SymptomTag tag)
                SelectedSymptomTags.Remove(tag);
        }

        private void LoadCategoryTags()
        {
            try
            {
                SymptomCategories = ClassSerialiaze.DeserializationFromXml<ObservableCollection<string>>(
                    @"..\..\..\Data\SymptomTagCategories.xml");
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
                string query = "SELECT IdSymptomTag, SymptomTagName, TagCategory FROM TBL_SymptomTag";
                tagsDictionary = db.ExecuteListDictionary(query);
            }
            catch
            {
                ErrorRequested?.Invoke("На жаль, сталася помилка. Не можливо отримати дані про симптоми");
                return;
            }

            try
            {
                SymptomTags.Clear();

                foreach (Dictionary<string, object> tag in tagsDictionary)
                {
                    SymptomTag symptom = new SymptomTag(tag);
                    SymptomTags.Add(symptom);
                }
            }
            catch
            {
                ErrorRequested?.Invoke("На жаль, сталася помилка. Не можливо завантажити дані про симптоми");
            }
        }
        private void SaveTags()
        {
            if (vmBase is SymptomInfoVM vm)
            {
                vm.UpdateTags(SelectedSymptomTags);
                SaveRequested?.Invoke();
            }
        }

        private void UpdateTagFilter(string category, string text)
        {
            if (TagsView == null)
                return;

            TagsView.Filter = tagObj =>
            {
                if (tagObj is SymptomTag tag)
                {
                    bool categoryMatch = category == "Всі" || tag.CategoryName == category;
                    bool searchMatch = string.IsNullOrWhiteSpace(text) ||
                                        tag.SymptomTagName.Contains(text, StringComparison.OrdinalIgnoreCase);

                    return categoryMatch && searchMatch;
                }

                return false;
            };

            TagsView.Refresh();
        }
    }
}
