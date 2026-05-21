using MEDataApp.Models.PainMetrics;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MEDataApp.Models.User
{
    public class UserInfo: BaseChangedClass
    {
        public int Id { get; set; }

        private string userName = string.Empty;
        public string UserName
        {
            get => userName;
            set
            {
                if (userName != value)
                {
                    userName = value;
                    OnPropertyChanged();
                }
            }
        }

        private DateTime userBirthday = DateTime.Now.Date;
        public DateTime UserBirthday
        {
            get => userBirthday;
            set
            {
                if (userBirthday != value)
                {
                    userBirthday = value;
                    OnPropertyChanged();
                }
            }
        }

        private string userBloodType = string.Empty;
        public string UserBloodType
        {
            get => userBloodType;
            set
            {
                if (userBloodType != value)
                {
                    userBloodType = value;
                    OnPropertyChanged();
                }
            }
        }

        private string userSex = string.Empty;
        public string UserSex
        {
            get => userSex;
            set
            {
                if (userSex != value)
                {
                    userSex = value;
                    OnPropertyChanged();
                }
            }
        }

        private string userAvatar = string.Empty;
        public string UserAvatar
        {
            get => userAvatar;
            set
            {
                if (userAvatar != value)
                {
                    userAvatar = value;
                    OnPropertyChanged();
                }
            }
        }

        private string userColorAvatar = string.Empty;
        public string UserColorAvatar
        {
            get => userColorAvatar;
            set
            {
                if (userColorAvatar != value)
                {
                    userColorAvatar = value;
                    OnPropertyChanged();
                }
            }
        }

        public ObservableCollection<UserIntoleranse> UserIntoleranses { get; set; } = [];
        public ObservableCollection<UserBadHabit> UserBadHabits { get; set; } = [];
        public ObservableCollection<UserSickness> UserSicknesses { get; set; } = [];

        public UserInfo() { }
        public UserInfo(Dictionary<string, object> userDictionary)
        {
            if (userDictionary.TryGetValue("IdUser", out object? value) && value != null)
                Id = Convert.ToInt32(value);

            if (userDictionary.TryGetValue("UserName", out value) && value != null)
                UserName = value.ToString();

            if (userDictionary.TryGetValue("UserBirthday", out value) && value != null)
            {
                if (DateTime.TryParse(value.ToString(), out DateTime parsedDate))
                    UserBirthday = parsedDate;
            }

            if (userDictionary.TryGetValue("UserBloodType", out value) && value != null)
                UserBloodType = value.ToString();

            if (userDictionary.TryGetValue("UserSex", out value) && value != null)
                UserSex = value.ToString();

            if (userDictionary.TryGetValue("UserAvatar", out value) && value != null)
                UserAvatar = value.ToString();

            if (userDictionary.TryGetValue("UserColorAvatar", out value) && value != null)
                UserColorAvatar = value.ToString();

            UserIntoleranses.CollectionChanged += (_, _) => { OnPropertyChanged(nameof(GetStringIntoleranses)); };
            UserBadHabits.CollectionChanged += (_, _) => { OnPropertyChanged(nameof(GetStringBadHabits)); };
            UserSicknesses.CollectionChanged += (_, _) => { OnPropertyChanged(nameof(GetStringSicknesses)); };
        }

        public string GetStringIntoleranses
        {
            get
            {
                if (UserIntoleranses == null || UserIntoleranses.Count == 0)
                    return string.Empty;

                return string.Join(", ", UserIntoleranses.Select(x => x.Name));
            }
        }
        public string GetStringBadHabits
        {
            get
            {
                if (UserBadHabits == null || UserBadHabits.Count == 0)
                    return string.Empty;

                return string.Join(", ", UserBadHabits.Select(x => x.Name));
            }
        }
        public string GetStringSicknesses
        {
            get
            {
                if (UserSicknesses == null || UserSicknesses.Count == 0)
                    return string.Empty;

                return string.Join(", ", UserSicknesses.Select(x => x.Name));
            }
        }

        public void CopyPropertyValuesFrom(UserInfo info)
        {
            Id = info.Id;
            UserName = info.UserName;
            UserBirthday = info.UserBirthday;
            UserBloodType = info.UserBloodType;
            UserSex = info.UserSex;
            UserAvatar = info.UserAvatar;
            UserColorAvatar = info.UserColorAvatar;

            UserIntoleranses.Clear();
            foreach (UserIntoleranse intoleranse in info.UserIntoleranses)
            {
                UserIntoleranses.Add(new UserIntoleranse(intoleranse.Id, intoleranse.Name));
            }
            UserBadHabits.Clear();
            foreach (UserBadHabit habit in info.UserBadHabits)
            {
                UserBadHabits.Add(new UserBadHabit(habit.Id, habit.Name));
            }
            UserSicknesses.Clear();
            foreach (UserSickness intoleranse in info.UserSicknesses)
            {
                UserSicknesses.Add(new UserSickness(intoleranse.Id, intoleranse.Name));
            }
        }
    }
}
