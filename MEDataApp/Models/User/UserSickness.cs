using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MEDataApp.Models.User
{
    public class UserSickness : BaseSupUserInfoClass
    {
        public UserSickness(Dictionary<string, object> dictionary)
        {
            if (dictionary.TryGetValue("IdSickness", out object? value) && value != null)
                Id = Convert.ToInt32(value);

            if (dictionary.TryGetValue("SicknessName", out value) && value != null)
                Name = value.ToString();
        }

        public UserSickness(int id, string name) : base(id, name) { }
    }
}
