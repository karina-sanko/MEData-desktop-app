using MEDataApp.Interfaces;
using MEDataApp.Models.User;
using MEDataApp.MVVM;
using MEDataApp.Tools;
using MEDataApp.ViewModel.SupAccountVM;
using System.Collections.ObjectModel;
using System.Windows;

namespace MEDataApp.ViewModel.LoginAndRegistrationVM
{
    public class RegistrationInfoUserVM: ViewModelBase
    {
        private string userPassword = string.Empty;
        private UserInfo infoUser;
        private ClassDataBase db;
        private INavigationService navService;
        private bool isNewAccount = true;
        private Visibility isVisibleBtnBack = Visibility.Visible;
        private string btnSaveContent = "Зберегти";
        private string windowTitle = "Створити акаунт";
        ViewModelBase? vmBase = null;

        public event Action<string> ErrorRequested;
        public event Action SaveRequested;

        public RelayCommand SelectColorCommand => new RelayCommand(execute => { SelectColor(execute); });
        public RelayCommand GoBackCommand => new RelayCommand(execute => { GoBack(); });
        public RelayCommand SaveInfoCommand => new RelayCommand(execute => { SaveInfo(); });


        public ObservableCollection<AvatarColor> AvailableColors { get; set; } = new ObservableCollection<AvatarColor>
        {
            // Відтінки синього
            new AvatarColor { Name = "Світлий синій", ColorHEX = "#ADD8E6" },
            new AvatarColor { Name = "Світлий синьо-зелений", ColorHEX = "#AFEEEE" },
            new AvatarColor { Name = "Яскравий синій", ColorHEX = "#87CEFA" },
            new AvatarColor { Name = "Синьо-зелений", ColorHEX = "#00CED1" },
            new AvatarColor { Name = "Темний синій", ColorHEX = "#4682B4" },
            new AvatarColor { Name = "Темно-бірюзовий", ColorHEX = "#008080" },
            new AvatarColor { Name = "Смарагдовий", ColorHEX = "#50C878" },

            // Відтінки зеленого
            new AvatarColor { Name = "Світлий зелений", ColorHEX = "#90EE90" },
            new AvatarColor { Name = "Ніжно-зелений", ColorHEX = "#98FF98" },
            new AvatarColor { Name = "Світло-зелений з жовтим тоном", ColorHEX = "#B2D8B2" },

            // Відтінки жовтого й помаранчевого
            new AvatarColor { Name = "Яскравий жовтий", ColorHEX = "#FFD700" },
            new AvatarColor { Name = "Помаранчевий", ColorHEX = "#FFA500" },
            new AvatarColor { Name = "Яскраво-помаранчевий", ColorHEX = "#FF7F50" },

            // Відтінки рожевого та червоного
            new AvatarColor { Name = "Помаранчево-рожевий", ColorHEX = "#FFA07A" },
            new AvatarColor { Name = "Теплий рожевий", ColorHEX = "#F08080" },
            new AvatarColor { Name = "Червоний", ColorHEX = "#FF4C4C" },
            new AvatarColor { Name = "Рожевий", ColorHEX = "#FF69B4" },

            // Відтінки фіолетового
            new AvatarColor { Name = "Яскравий фіолетовий", ColorHEX = "#DA70D6" },
            new AvatarColor { Name = "Ніжний фіолетовий", ColorHEX = "#DDA0DD" },
            new AvatarColor { Name = "Світлий рожево-фіолетовий", ColorHEX = "#E0BBE4" },

            // Натуральні й нейтральні кольори
            new AvatarColor { Name = "Світлий рожевий", ColorHEX = "#FFB6C1" },
            new AvatarColor { Name = "Світло-зелений з сірим", ColorHEX = "#C8E6C9" },
            new AvatarColor { Name = "Світло-коричневий", ColorHEX = "#D2B48C" },
            new AvatarColor { Name = "Світлий жовто-коричневий", ColorHEX = "#FFD59A" },
            new AvatarColor { Name = "Світлий помаранчевий", ColorHEX = "#FFDAB9" },
            new AvatarColor { Name = "Світлий персиковий", ColorHEX = "#FFE5B4" },
            new AvatarColor { Name = "Світлий бежевий", ColorHEX = "#F6E2D3" },
            new AvatarColor { Name = "Ніжний перламутровий рожевий", ColorHEX = "#FADADD" },
            new AvatarColor { Name = "Світлий фіолетовий", ColorHEX = "#E6E6FA" },

        };
        public ObservableCollection<string> AvailableFaces { get; set; } = new ObservableCollection<string>
        {
            "^_^",     // радість
            "UwU",     // милість
            "OwO",     // здивування + милість
            ">_<",     // збентеження або сором
            "*w*",     // захоплення
            "•w•",     // щастя
            "o_o",     // шок або нерозуміння
            "O_O",     // сильний шок
            "T_T",     // сльози, сум
            "-_-",     // байдужість
            "x_x",     // виснаження, поразка
            "^^",      // легка посмішка
            ">w<",     // зніяковіння або враження
            "TwT",     // зворушення, плач
            "-w-",     // сонність або самовдоволення
            ">o<",     // незадоволення
            "QwQ"      // розпач, сльози
        };
        public ObservableCollection<string> BloodTypes { get; set; } = new ObservableCollection<string>
        {
            "I негативна",
            "I позитивна",
            "II негативна",
            "II позитивна",
            "III негативна",
            "III позитивна",
            "IV негативна",
            "IV позитивна",
        };
        public ObservableCollection<string> Genders { get; set; } = new ObservableCollection<string>
        {
            "чоловік",
            "жінка",
        };
        public string UserPassword
        {
            get => userPassword;
            set
            {
                userPassword = value;
                OnPropertyChanged();
            }
        }
        public Visibility IsVisibleBtnBack
        {
            get => isVisibleBtnBack;
            set
            {
                isVisibleBtnBack = value;
                OnPropertyChanged();
            }
        }
        public string BtnSaveContent
        {
            get => btnSaveContent;
            set
            {
                btnSaveContent = value;
                OnPropertyChanged();
            }
        }
        public string WindowTitle
        {
            get => windowTitle;
            set
            {
                windowTitle = value;
                OnPropertyChanged();
            }
        }
        public UserInfo InfoUser
        {
            get => infoUser;
            set
            {
                infoUser = value;
                OnPropertyChanged();
            }
        }


        public RegistrationInfoUserVM(INavigationService navigationService, ViewModelBase? vmBase = null, object? parameterNote = null)
        {
            navService = navigationService;
            db = ClassDataBase.GetInstance();
            InfoUser = new UserInfo();
            this.vmBase = vmBase;

            if (parameterNote is UserInfo usi)
            {
                isNewAccount = false;
                IsVisibleBtnBack = Visibility.Collapsed;
                BtnSaveContent = "Зберегти";
                WindowTitle = "Редагувати акаунт";
                InfoUser.CopyPropertyValuesFrom(usi);
            }
            else
            {
                BtnSaveContent = "Далі";
            }
        }

        public void LoadPassword()
        {
            if (isNewAccount)
            {
                return;
            }

            string queryPreviousPainTypes = $"SELECT UserPassword " +
                $"FROM TBL_User WHERE IdUser = {InfoUser.Id}; ";

            try
            {
                UserPassword = db.Execute(queryPreviousPainTypes);
            }
            catch
            {
                ErrorRequested?.Invoke("На жаль, сталася помилка. Не можливо отримати дані про пароль");
                return;
            }
        }

        private void SelectColor(object execute)
        {
            if (execute is string str)
                InfoUser.UserColorAvatar = str;
        }

        private void SaveInfo()
        {
            if (isNewAccount)
            {
                RegisterUser();
            }
            else
            {
                UpdateUser();
            }
        }

        private bool IsCanSave()
        {
            if (string.IsNullOrEmpty(InfoUser.UserName.Trim()))
            {
                ErrorRequested?.Invoke("Внесіть ім'я користувача");
                return false;
            }
            if (string.IsNullOrEmpty(InfoUser.UserColorAvatar.Trim()))
            {
                ErrorRequested?.Invoke("Оберіть колір зображення акаунту");
                return false;
            }
            if (string.IsNullOrEmpty(InfoUser.UserAvatar.Trim()))
            {
                ErrorRequested?.Invoke("Оберіть обличчя зображення акаунту");
                return false;
            }

            return true;
        }

        private void RegisterUser()
        {
            if (IsCanSave())
            {
                string query = "INSERT INTO TBL_User " +
                    "(`UserName`, `UserBirthday`, `UserSex`, `UserAvatar`, `UserColorAvatar`, `UserBloodType`, `UserPassword`) VALUES " +
                    $"('{InfoUser.UserName}', '{InfoUser.UserBirthday :yyyy-MM-dd}', '{InfoUser.UserSex}', '{InfoUser.UserAvatar}', '{InfoUser.UserColorAvatar}', " +
                    $"'{InfoUser.UserBloodType}', '{UserPassword}'); ";
                string queryLastId = "SELECT last_insert_rowid();";

                try
                {
                    int lastId = -1;
                    db.ExecuteNonQuery(query);

                    if (int.TryParse(db.Execute(queryLastId), out lastId) && lastId >= 0)
                    {
                        InfoUser.Id = lastId;
                    }
                    else
                    {
                        ErrorRequested?.Invoke("Сталася проблема при внесенні запису");
                        return;
                    }
                }
                catch
                {
                    ErrorRequested?.Invoke("Сталася проблема при внесенні запису");
                    return;
                }

                GoNext();
            }
        }

        private void UpdateUser()
        {
            if (IsCanSave())
            {
                string query = "UPDATE TBL_User " +
                    "SET " +
                    $"UserName = '{InfoUser.UserName}', " +
                    $"UserBirthday = '{InfoUser.UserBirthday:yyyy-MM-dd}', " +
                    $"UserBloodType = '{InfoUser.UserBloodType}', " +
                    $"UserSex = '{InfoUser.UserSex}'," +
                    $"UserPassword = '{userPassword}'," +
                    $"UserAvatar = '{InfoUser.UserAvatar}'," +
                    $"UserColorAvatar = '{InfoUser.UserColorAvatar}'" +
                    $"WHERE IdUser = {InfoUser.Id};";

                try
                {
                    db.ExecuteNonQuery(query);
                }
                catch
                {
                    ErrorRequested?.Invoke("Сталася проблема при оновлення даних");
                    return;
                }

                SaveRequested?.Invoke();
                if (vmBase is AccountInfoVM vm)
                {
                    vm.GetEditInfoAccount(InfoUser);
                }

            }
        }
        private void GoBack()
        {
            navService.NavigateWindowTo(Enums.AppWindow.Login, null);
        }
        private void GoNext()
        {
            navService.NavigateWindowTo(Enums.AppWindow.Settings, new UserAccount(InfoUser.Id, InfoUser.UserName, InfoUser.UserAvatar, InfoUser.UserColorAvatar));
        }

    }
}
