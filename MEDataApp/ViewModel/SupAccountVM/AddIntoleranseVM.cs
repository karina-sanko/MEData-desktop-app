using MEDataApp.Interfaces;
using MEDataApp.Models.User;
using MEDataApp.MVVM;
using MEDataApp.Tools;
using System.Collections.ObjectModel;

namespace MEDataApp.ViewModel.SupAccountVM
{
    public class AddIntoleranseVM : ViewModelBase, IAddSupInfoUserVM
    {
        private string buttonContent = "Зберегти";
        private int idUser;
        private BaseSupUserInfoClass selectedInfoItem;
        private ClassDataBase db;
        private bool isNewItem = true;
        private ViewModelBase? vmBase;
        private string itemName = string.Empty;

        public event Action<string>? ErrorRequested;

        public ObservableCollection<BaseSupUserInfoClass> InfoItems { get; set; } = [];
        public BaseSupUserInfoClass SelectedInfoItem
        {
            get => selectedInfoItem;
            set
            {
                selectedInfoItem = value;
                OnPropertyChanged();
            }
        }
        public string HeaderText => "Управління непереносимостями і алергіями";
        
        public RelayCommand AddOrEditCommand => new RelayCommand(execute => { AddOrEditItem(); });
        public RelayCommand EditNameItemCommand => new RelayCommand(EditItem);
        public RelayCommand DeleteItemCommand => new RelayCommand(DeleteItem);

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
        public string ItemName
        {
            get => itemName;
            set
            {
                if (itemName != value)
                {
                    itemName = value;
                    OnPropertyChanged();
                }
            }
        }

        public AddIntoleranseVM(int idUser, ViewModelBase? vmBase)
        {
            this.idUser = idUser;
            db = ClassDataBase.GetInstance();

            if (vmBase != null)
            {
                this.vmBase = vmBase;
            }
        }

        public void Load()
        {
            string query = $"SELECT IdIntolerance, IntoleranceName FROM TBL_Intolerance WHERE IdUser = {idUser};";
            List<Dictionary<string, object>> itemDictionary = [];
            try
            {
                itemDictionary = db.ExecuteListDictionary(query);

                InfoItems.Clear();

                foreach (Dictionary<string, object> dict in itemDictionary)
                {
                    UserIntoleranse item = new UserIntoleranse(dict);
                    InfoItems.Add(item);
                }
            }
            catch
            {
                ErrorRequested?.Invoke("На жаль, сталася помилка. Не можливо інформацію про погані звички");
            }
        }

        private void AddOrEditItem()
        {
            if (isNewItem)
                AddNewItem();
            else
                SaveEditCriteria();
        }

        private void AddNewItem()
        {
            if (string.IsNullOrEmpty(ItemName))
                return;

            UserIntoleranse intolerance;

            string query = "INSERT INTO TBL_Intolerance (`IdUser`, `IntoleranceName`) VALUES " +
                $"('{idUser}', '{ItemName}')";
            string queryLastId = "SELECT last_insert_rowid();";

            try
            {
                db.ExecuteNonQuery(query);

                if (int.TryParse(db.Execute(queryLastId), out int id))
                {
                    intolerance = new UserIntoleranse(id, ItemName);
                    InfoItems.Add(intolerance);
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

            ItemName = "";

            if (vmBase is AccountInfoVM vm)
            {
                vm.AddIntoleranse(intolerance);
            }
        }

        private void SaveEditCriteria()
        {
            ButtonContent = "Додати";
            isNewItem = true;

            if (SelectedInfoItem.Id < 0 || ItemName == SelectedInfoItem.Name)
            {
                ItemName = "";
                return;
            }

            string query = $"UPDATE TBL_Intolerance SET IntoleranceName = '{ItemName}' WHERE IdIntolerance = {SelectedInfoItem.Id};";

            try
            {
                db.ExecuteNonQuery(query);
            }
            catch
            {
                ErrorRequested?.Invoke("Сталася проблема при оновленні критерії");
                return;
            }

            SelectedInfoItem.Name = ItemName;
            ItemName = "";

            if (vmBase is AccountInfoVM vm && SelectedInfoItem is UserIntoleranse iObj)
            {
                vm.EditIntoleranse(iObj);
            }
        }

        private void EditItem(object obj)
        {
            if (obj is BaseSupUserInfoClass intolerance)
            {
                SelectedInfoItem = intolerance;
                ItemName = SelectedInfoItem.Name;
                ButtonContent = "Редагувати";
                isNewItem = false;
            }
        }

        private void DeleteItem(object obj)
        {
            if (obj is BaseSupUserInfoClass intolerance)
            {
                string query = $"DELETE FROM TBL_Intolerance WHERE IdIntolerance = {intolerance.Id};";

                try
                {
                    db.ExecuteNonQuery(query);

                    InfoItems.Remove(intolerance);

                    if (vmBase is AccountInfoVM vm && intolerance is UserIntoleranse iObj)
                    {
                        vm.DeleteIntoleranse(iObj);
                    }
                }
                catch
                {
                    ErrorRequested?.Invoke("Сталася проблема при видаленні");
                    return;
                }
            }
        }
    }
}
