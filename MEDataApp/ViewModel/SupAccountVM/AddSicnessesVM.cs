using MEDataApp.Interfaces;
using MEDataApp.Models.User;
using MEDataApp.MVVM;
using MEDataApp.Tools;
using System.Collections.ObjectModel;

namespace MEDataApp.ViewModel.SupAccountVM
{
    public class AddSicnessesVM : ViewModelBase, IAddSupInfoUserVM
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
        public string HeaderText => "Управління довготривалими хворобами";
        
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

        public AddSicnessesVM(int idUser, ViewModelBase? vmBase)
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
            string query = $"SELECT IdSickness , SicknessName FROM TBL_Sickness WHERE IdUser = {idUser};";
            List<Dictionary<string, object>> itemDictionary = [];
            try
            {
                itemDictionary = db.ExecuteListDictionary(query);

                InfoItems.Clear();

                foreach (Dictionary<string, object> dict in itemDictionary)
                {
                    UserSickness item = new UserSickness(dict);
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

            UserSickness sickness;

            string query = "INSERT INTO TBL_Sickness (`IdUser`, `SicknessName`) VALUES " +
                $"('{idUser}', '{ItemName}')";
            string queryLastId = "SELECT last_insert_rowid();";

            try
            {
                db.ExecuteNonQuery(query);

                if (int.TryParse(db.Execute(queryLastId), out int id))
                {
                    sickness = new UserSickness(id, ItemName);
                    InfoItems.Add(sickness);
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
                vm.AddSickness(sickness);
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

            string query = $"UPDATE TBL_Sickness  SET SicknessName = '{ItemName}' WHERE IdSickness = {SelectedInfoItem.Id};";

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

            if (vmBase is AccountInfoVM vm && SelectedInfoItem is UserSickness sObj)
            {
                vm.EditSickness(sObj);
            }
        }

        private void EditItem(object obj)
        {
            if (obj is BaseSupUserInfoClass sickness)
            {
                SelectedInfoItem = sickness;
                ItemName = SelectedInfoItem.Name;
                ButtonContent = "Редагувати";
                isNewItem = false;
            }

        }

        private void DeleteItem(object obj)
        {
            if (obj is BaseSupUserInfoClass sickness)
            {
                string query = $"DELETE FROM TBL_Sickness WHERE IdSickness = {sickness.Id};";

                try
                {
                    db.ExecuteNonQuery(query);

                    InfoItems.Remove(sickness);

                    if (vmBase is AccountInfoVM vm && sickness is UserSickness sObj)
                    {
                        vm.DeleteSickness(sObj);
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
