using MEDataApp.Models.PainMetrics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MEDataApp.Models.User
{
    public class UserIntoleranse : BaseSupUserInfoClass
    {
        public UserIntoleranse(Dictionary<string, object> dictionary)
        {
            if (dictionary.TryGetValue("IdIntolerance", out object? value) && value != null)
                Id = Convert.ToInt32(value);

            if (dictionary.TryGetValue("IntoleranceName", out value) && value != null)
                Name = value.ToString();
        }

        public UserIntoleranse(int id, string name) : base(id, name) { }
    }
}
