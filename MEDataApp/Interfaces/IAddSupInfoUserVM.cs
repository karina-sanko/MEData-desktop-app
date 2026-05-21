using MEDataApp.Models.User;
using MEDataApp.MVVM;
using System.Collections.ObjectModel;

namespace MEDataApp.Interfaces
{
    public interface IAddSupInfoUserVM
    {
        string HeaderText { get; }
        string ButtonContent { get; set; }
        string ItemName { get; set; }
        ObservableCollection<BaseSupUserInfoClass> InfoItems { get; set; }
        BaseSupUserInfoClass SelectedInfoItem { get; set; }
        RelayCommand AddOrEditCommand { get; }
        RelayCommand EditNameItemCommand { get; }
        RelayCommand DeleteItemCommand { get; }

        event Action<string> ErrorRequested;

        void Load ();
    }
}
