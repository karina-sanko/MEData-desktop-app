using MEDataApp.ViewModel.SupPainVM;
using System.Windows;

namespace MEDataApp.View.AppWindows.PainViews
{
    /// <summary>
    /// Interaction logic for GeneralPainInfoWindow.xaml
    /// </summary>
    public partial class GeneralPainInfoWindow : Window
    {
        public GeneralPainInfoWindow()
        {
            InitializeComponent();
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is GeneralPainInfoVM vm)
            {
                vm.ErrorRequested += message => MessageBox.Show(message);
                vm.SaveNoteRequested += () => Close();

                vm.LoadData();
            }
        }

        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            if (spDate != null)
            {
                spDate.Visibility = Visibility.Collapsed;
            }
        }

        private void CheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            spDate.Visibility = Visibility.Visible;
        }
    }
}
