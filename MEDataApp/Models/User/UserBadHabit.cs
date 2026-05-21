using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MEDataApp.Models.User
{
    public class UserBadHabit : BaseSupUserInfoClass
    {
        public UserBadHabit(Dictionary<string, object> dictionary)
        {
            if (dictionary.TryGetValue("IdBadHabit", out object? value) && value != null)
                Id = Convert.ToInt32(value);

            if (dictionary.TryGetValue("BadHabitName", out value) && value != null)
                Name = value.ToString();
        }

        public UserBadHabit(int id, string name) : base(id, name) { }
    }
}
