using MEDataApp.ViewModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace MEDataApp.View.Pages
{
    /// <summary>
    /// Interaction logic for PhysioMetricPageControl.xaml
    /// </summary>
    public partial class PhysioMetricPageControl : UserControl
    {
        public PhysioMetricPageControl()
        {
            InitializeComponent();
        }

        private void btnTimeFilter_Click(object sender, RoutedEventArgs e)
        {
            var brushSelection = TryFindResource("buttonsColor") as Brush;
            var brushBase = TryFindResource("primaryColor") as Brush;

            if (brushBase != null)
            {
                btnWeek.Background = brushBase;
                btnMonth.Background = brushBase;
                btnAllTime.Background = brushBase;
            }

            if (sender is Button btn && brushSelection != null)
            {
                btn.Background = brushSelection;
            }
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext != null && DataContext is PhysioMetricVM vm)
            {
                vm.SearchDateRequested += item =>
                {
                    dgState.ScrollIntoView(item);
                };
                vm.ErrorRequested += message => { MessageBox.Show(message); };
                vm.CategoryChanged += () => btnTimeFilter_Click(btnWeek, new RoutedEventArgs());

                vm.Load();
            }
        }
    }
}
