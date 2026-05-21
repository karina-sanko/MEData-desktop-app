using MEDataApp.ViewModel.SupMentalStateVM;
using System.Windows;

namespace MEDataApp.View.AppWindows.MentalStateViews
{
    /// <summary>
    /// Interaction logic for MentalStateInfoWindow.xaml
    /// </summary>
    public partial class MentalStateInfoWindow : Window
    {
        public MentalStateInfoWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext != null && DataContext is MentalStateInfoVM vm)
            {
                vm.ErrorRequested += message => { MessageBox.Show(message); };
                vm.SaveNoteRequested += () =>
                {
                    Close();
                };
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
