using MEDataApp.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MEDataApp.View.Pages
{
    /// <summary>
    /// Interaction logic for SymptomMetricPageControl.xaml
    /// </summary>
    public partial class SymptomMetricPageControl : UserControl
    {
        public SymptomMetricPageControl()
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
            if (DataContext != null && DataContext is SymptomMetricVM vm)
            {
                vm.SearchDateRequested += item =>
                {
                    dgState.ScrollIntoView(item);
                };
                vm.ErrorRequested += message => { MessageBox.Show(message); };

                vm.LoadForWeek();
            }
        }
    }
}
