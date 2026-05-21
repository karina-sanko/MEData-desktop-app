using MEDataApp.Interfaces;
using MEDataApp.Models.User;
using MEDataApp.MVVM;
using MEDataApp.Tools;
using System.Collections.ObjectModel;

namespace MEDataApp.ViewModel.SupAccountVM
{
    public class AddBadHabitsVM : ViewModelBase, IAddSupInfoUserVM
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
        public string HeaderText => "Управління поганими звичками";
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

        public AddBadHabitsVM(int idUser, ViewModelBase? vmBase)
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
            string query = $"SELECT IdBadHabit, BadHabitName FROM TBL_BadHabits WHERE IdUser = {idUser};";
            List<Dictionary<string, object>> itemDictionary = [];
            try
            {
                itemDictionary = db.ExecuteListDictionary(query);

                InfoItems.Clear();

                foreach (Dictionary<string, object> dict in itemDictionary)
                {
                    UserBadHabit item = new UserBadHabit(dict);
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

            UserBadHabit habit;

            string query = "INSERT INTO TBL_BadHabits (`IdUser`, `BadHabitName`) VALUES " +
                $"('{idUser}', '{ItemName}')";
            string queryLastId = "SELECT last_insert_rowid();";

            try
            {
                db.ExecuteNonQuery(query);

                if (int.TryParse(db.Execute(queryLastId), out int id))
                {
                    habit = new UserBadHabit(id, ItemName);
                    InfoItems.Add(habit);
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
                vm.AddBadHabit(habit);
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

            string query = $"UPDATE TBL_BadHabits SET BadHabitName = '{ItemName}' WHERE IdBadHabit = {SelectedInfoItem.Id};";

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

            if (vmBase is AccountInfoVM vm && SelectedInfoItem is UserBadHabit hObj)
            {
                vm.EditBadHabit(hObj);
            }
        }

        private void EditItem(object obj)
        {
            if (obj is BaseSupUserInfoClass habit)
            {
                SelectedInfoItem = habit;
                ItemName = SelectedInfoItem.Name;
                ButtonContent = "Редагувати";
                isNewItem = false;
            }

        }

        private void DeleteItem(object obj)
        {
            if (obj is BaseSupUserInfoClass habit)
            {
                string query = $"DELETE FROM TBL_BadHabits WHERE IdBadHabit = {habit.Id};";

                try
                {
                    db.ExecuteNonQuery(query);

                    InfoItems.Remove(habit);

                    if (vmBase is AccountInfoVM vm && habit is UserBadHabit hObj)
                    {
                        vm.DeleteBadHabit(hObj);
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
