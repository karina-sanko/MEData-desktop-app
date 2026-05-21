using MEDataApp.Models.MentalMetrics;
using MEDataApp.MVVM;
using MEDataApp.Tools;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;

namespace MEDataApp.ViewModel.SupMentalStateVM
{
    public class AddMentalCriteriaVM : ViewModelBase
    {
        private int idUser;
        private bool isNewCriteria = true;
        private string buttonContent = "Зберегти";
        private string criteriaName;
        private ClassDataBase db;
        private ViewModelBase vmBase;

        public RelayCommand AddAndEditCriteriaCommand => new RelayCommand(execute => { AddAndEditCriteria(); });

        // Подія
        public event Action<string> ErrorRequested;
        public event Func<string, bool> ConfirmationRequested;

        public ObservableCollection<CriteriaItemVM> Criteries { get; set; } = [];
        CriteriaItemVM SelectedEditCriteria { get; set; }
        public ICollectionView CriteriesView { get; private set; }
        public string ButtonContent
        {
            get => buttonContent;
            set
            {
                if (buttonContent != value)
                {
                    buttonContent = value;
                    OnPropertyChanged();
                }
            }
        }
        public string CriteriaName
        {
            get => criteriaName;
            set
            {
                if (criteriaName != value)
                {
                    criteriaName = value;
                    OnPropertyChanged();
                }
            }
        }

        public AddMentalCriteriaVM(int idUser, ViewModelBase? vmBase)
        {
            this.idUser = idUser;
            db = ClassDataBase.GetInstance();
            CriteriesView = CollectionViewSource.GetDefaultView(Criteries);

            if (vmBase != null)
            {
                this.vmBase = vmBase;
            }

            LoadCriteria();
        }

        private void SortCollection()
        {
            CriteriesView.SortDescriptions.Clear();
            CriteriesView.SortDescriptions.Add(new SortDescription(nameof(CriteriaItemVM.IsVisible), ListSortDirection.Descending));
            CriteriesView.Refresh();
        }

        private void LoadCriteria()
        {
            string criteriaQuery = $"SELECT IdCriteria, CriteriaName, IsVisible FROM TBL_MentalCriteria WHERE IdUser = {idUser} OR IdUser IS NULL;";
            List<Dictionary<string, object>> criteriaDictionary = [];
            try
            {
                criteriaDictionary = db.ExecuteListDictionary(criteriaQuery);
            }
            catch
            {
                ErrorRequested?.Invoke("На жаль, сталася помилка. Не можливо отримати дані");
                return;
            }

            try
            {
                Criteries.Clear();

                foreach (Dictionary<string, object> criteria in criteriaDictionary)
                {
                    CriteriaItemVM cItem = new CriteriaItemVM(new MentalCriteria(criteria));
                    cItem.EditNameCriteria += EditCriteria;
                    cItem.ChangeVisibleCriteria += ChangeVisible;
                    Criteries.Add(cItem);
                }

                SortCollection();
            }
            catch
            {
                ErrorRequested?.Invoke("На жаль, сталася помилка. Не можливо завантажити дані");
            }
        }

        private void AddAndEditCriteria()
        {
            if (isNewCriteria)
                AddCriteria();
            else
                SaveEditCriteria();
        }

        private void AddCriteria()
        {
            if (string.IsNullOrEmpty(CriteriaName))
                return;

            MentalCriteria criteria;

            string query = "INSERT INTO TBL_MentalCriteria (CriteriaName, IdUser, IsVisible) " +
                $"VALUES ('{CriteriaName}', {idUser}, 1);";

            string queryLastId = "SELECT last_insert_rowid();";

            try
            {
                db.ExecuteNonQuery(query);

                if (int.TryParse(db.Execute(queryLastId), out int id))
                {
                    criteria = new MentalCriteria(id, CriteriaName);
                }
                else
                {
                    ErrorRequested?.Invoke("Сталася проблема при збереженні критерії");
                    return;
                }
            }
            catch
            {
                ErrorRequested?.Invoke("Сталася проблема при збереженні критерії");
                return;
            }

            CriteriaItemVM cItem = new CriteriaItemVM(criteria);
            cItem.EditNameCriteria += EditCriteria;
            cItem.ChangeVisibleCriteria += ChangeVisible;
            Criteries.Add(cItem);
            CriteriaName = "";

            if (vmBase is MentalStateInfoVM vm)
            {
                vm.AddCriteria(criteria);
            }
        }

        private void SaveEditCriteria()
        {
            CriteriaItemVM criteria = SelectedEditCriteria;
            ButtonContent = "Додати";
            isNewCriteria = true;

            if (criteria.ItemCriteria.Id < 0 
                || CriteriaName == criteria.ItemCriteria.CriteriaName
                || ConfirmationRequested?.Invoke("Цей критерій зміниться для всіх записів. Ви впевнені?")
                    == false)
            {
                CriteriaName = "";
                return;
            }

            string query = $"UPDATE TBL_MentalCriteria SET CriteriaName = '{CriteriaName}' WHERE IdCriteria = {criteria.ItemCriteria.Id};";

            try
            {
                db.ExecuteNonQuery(query);
            }
            catch
            {
                ErrorRequested?.Invoke("Сталася проблема при оновленні критерії");
                return;
            }

            criteria.ItemCriteria.CriteriaName = CriteriaName;
            CriteriaName = "";

            if (vmBase is MentalStateInfoVM vm)
            {
                vm.EditCriteria(criteria.ItemCriteria);
            }
        }

        private void EditCriteria(CriteriaItemVM criteria)
        {
            SelectedEditCriteria = criteria;
            CriteriaName = SelectedEditCriteria.ItemCriteria.CriteriaName;
            ButtonContent = "Редагувати";
            isNewCriteria = false;
        }

        private void  ChangeVisible(CriteriaItemVM criteria)
        {
            criteria.ItemCriteria.IsVisible = !criteria.ItemCriteria.IsVisible;

            int intVisible = 0;
            if (criteria.ItemCriteria.IsVisible)
                intVisible = 1;

            string query = $"UPDATE TBL_MentalCriteria SET IsVisible = '{intVisible}' WHERE IdCriteria = {criteria.ItemCriteria.Id};";

            try
            {
                db.ExecuteNonQuery(query);

                if (vmBase is MentalStateInfoVM vm)
                {
                    if (!criteria.ItemCriteria.IsVisible)
                    {
                        vm.RemoveCriteria(criteria.ItemCriteria.Id);
                    }
                    else
                    {
                        vm.AddCriteria(criteria.ItemCriteria);
                    }
                }

                SortCollection();
            }
            catch
            {
                ErrorRequested?.Invoke("Сталася проблема при оновленні критерії");
                return;
            }
        }
    }
}
