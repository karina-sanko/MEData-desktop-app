using MEDataApp.Interfaces;
using MEDataApp.Models.User;
using MEDataApp.MVVM;
using MEDataApp.Tools;

namespace MEDataApp.ViewModel.SupAccountVM
{
    public class AccountInfoVM: ViewModelBase
    {
        private ClassDataBase db;
        private UserInfo infoUser = new();
        private INavigationService navService;


        private int idUser;
        public event Action<string> ErrorRequested;

        public RelayCommand EditAccountCommand => new RelayCommand(execute => { EditAccount(); });
        public RelayCommand ManadgeBadHabitsCommand => new RelayCommand(execute => { ManadgeBadHabits(); });
        public RelayCommand ManadgeIntoleranseCommand => new RelayCommand(execute => { ManadgeIntoleranse(); });
        public RelayCommand ManadgeSicknessCommand => new RelayCommand(execute => { ManadgeSickness(); });

        public UserInfo InfoUser
        {
            get => infoUser;
            set
            {
                infoUser = value;
                OnPropertyChanged();
            }
        }

        public AccountInfoVM(int idUser, INavigationService navigationService)
        {
            this.idUser = idUser;
            db = ClassDataBase.GetInstance();
            navService = navigationService;
        }

        public void LoadData()
        {
            try
            {
                string userQuery = $"SELECT UserName, UserBirthday, UserBloodType, UserSex, UserAvatar, UserColorAvatar FROM TBL_User WHERE IdUser = {idUser}";
                string intoleranseQuery = $"SELECT IdIntolerance, IntoleranceName  FROM TBL_Intolerance WHERE IdUser = {idUser}";
                string habitQuery = $"SELECT IdBadHabit, BadHabitName FROM TBL_BadHabits WHERE IdUser = {idUser};";
                string sicknessQuery = $"SELECT IdSickness , SicknessName FROM TBL_Sickness WHERE IdUser = {idUser}";

                Dictionary<string, object> notesDictionary = db.ExecuteDictionary(userQuery);
                List<Dictionary<string, object>> intoleranseDictionary = db.ExecuteListDictionary(intoleranseQuery);
                List<Dictionary<string, object>> habitDictionary = db.ExecuteListDictionary(habitQuery);
                List<Dictionary<string, object>> sicknessDictionary = db.ExecuteListDictionary(sicknessQuery);

                InfoUser = new UserInfo(notesDictionary);
                InfoUser.Id = idUser;

                foreach (var dict in intoleranseDictionary)
                {
                    InfoUser.UserIntoleranses.Add(new UserIntoleranse(dict));
                }

                foreach (var dict in habitDictionary)
                {
                    InfoUser.UserBadHabits.Add(new UserBadHabit(dict));
                }

                foreach (var dict in sicknessDictionary)
                {
                    InfoUser.UserSicknesses.Add(new UserSickness(dict));
                }
            }
            catch
            {
                ErrorRequested?.Invoke("На жаль, сталася помилка при завантаженні даних");
            }
        }

        private void EditAccount()
        {
            navService.OpenSubWindow(Enums.AppSubWindow.EditUserAccount, idUser, this, infoUser, navService);
        }
        public void GetEditInfoAccount(UserInfo info)
        {
            InfoUser.CopyPropertyValuesFrom(info);
        }

        public void ManadgeBadHabits()
        {
            navService.OpenSubWindow(Enums.AppSubWindow.BadHabitInfo, idUser, this);
        }

        public void AddBadHabit(UserBadHabit obj)
        {
            InfoUser.UserBadHabits.Add(obj);
        }

        public void EditBadHabit(UserBadHabit obj)
        {
            var habit = InfoUser.UserBadHabits.FirstOrDefault(h => h.Id == obj.Id);
            if (habit != null)
            {
                habit.Name = obj.Name;
            }
        }

        public void DeleteBadHabit(UserBadHabit obj)
        {
            var habit = InfoUser.UserBadHabits.FirstOrDefault(h => h.Id == obj.Id);
            if (habit != null)
            {
                InfoUser.UserBadHabits.Remove(habit);
            }
        }

        public void ManadgeIntoleranse()
        {
            navService.OpenSubWindow(Enums.AppSubWindow.IntoleranseInfo, idUser, this);
        }

        public void AddIntoleranse(UserIntoleranse obj)
        {
            InfoUser.UserIntoleranses.Add(obj);
        }

        public void EditIntoleranse(UserIntoleranse obj)
        {
            var intoleranse = InfoUser.UserIntoleranses.FirstOrDefault(h => h.Id == obj.Id);
            if (intoleranse != null)
            {
                intoleranse.Name = obj.Name;
            }
        }

        public void DeleteIntoleranse(UserIntoleranse obj)
        {
            var intoleranse = InfoUser.UserIntoleranses.FirstOrDefault(h => h.Id == obj.Id);
            if (intoleranse != null)
            {
                InfoUser.UserIntoleranses.Remove(intoleranse);
            }
        }

        public void ManadgeSickness()
        {
            navService.OpenSubWindow(Enums.AppSubWindow.SicknessInfo, idUser, this);
        }

        public void AddSickness(UserSickness obj)
        {
            InfoUser.UserSicknesses.Add(obj);
        }

        public void EditSickness(UserSickness obj)
        {
            var sickness = InfoUser.UserSicknesses.FirstOrDefault(h => h.Id == obj.Id);
            if (sickness != null)
            {
                sickness.Name = obj.Name;
            }
        }

        public void DeleteSickness(UserSickness obj)
        {
            var sickness = InfoUser.UserSicknesses.FirstOrDefault(h => h.Id == obj.Id);
            if (sickness != null)
            {
                InfoUser.UserSicknesses.Remove(sickness);
            }
        }
    }
}
