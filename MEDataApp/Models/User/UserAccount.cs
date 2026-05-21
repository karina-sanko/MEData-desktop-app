using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MEDataApp.Models.User
{
    public class UserAccount
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string UserAvatar { get; set; } = string.Empty;
        public string UserColorAvatar { get; set; } = string.Empty;

        public UserAccount(Dictionary<string, object> userDictionary)
        {
            if (userDictionary.TryGetValue("IdUser", out object? idValue) && idValue != null)
                Id = Convert.ToInt32(idValue);

            if (userDictionary.TryGetValue("UserName", out object? nameValue) && nameValue != null)
                UserName = nameValue.ToString();

            if (userDictionary.TryGetValue("UserAvatar", out object? avatarValue) && avatarValue != null)
                UserAvatar = avatarValue.ToString();

            if (userDictionary.TryGetValue("UserColorAvatar", out object? colorValue) && colorValue != null)
                UserColorAvatar = colorValue.ToString();
        }

        public UserAccount(int id, string userName, string userAvatar, string userColorAvatar)
        {
            Id = id;
            UserName = userName;
            UserAvatar = userAvatar;
            UserColorAvatar = userColorAvatar;
        }
    }
}
