using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MEDataApp.Models.User
{
    public class BaseSupUserInfoClass : BaseChangedClass
    {
        private string name = string.Empty;
        public int Id { get; set; }
        public string Name
        {
            get => name;
            set
            {
                name = value;
                OnPropertyChanged();
            }
        }
        public BaseSupUserInfoClass() {}
        public BaseSupUserInfoClass(int objId, string objName)
        {
            Id = objId;
            Name = objName;
        }

        public void CopyPropertyValuesFrom(BaseSupUserInfoClass obj)
        {
            Id = obj.Id;
            Name = obj.Name;
        }
    }
}
