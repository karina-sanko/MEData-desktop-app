using MEDataApp.ViewModel;
using MEDataApp.ViewModel.SupPainVM;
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

namespace MEDataApp.View.UserControls.TodayNotesControls
{
    /// <summary>
    /// Interaction logic for HeadacheTodayControl.xaml
    /// </summary>
    public partial class HeadacheTodayControl : UserControl
    {
        public HeadacheTodayControl()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            DataInitialize();
            DataContextChanged += (_, _) => { DataInitialize(); };
        }

        private void DataInitialize()
        {
            if (DataContext != null && DataContext is HeadacheVM vm)
            {
                vm.ErrorRequested += message => { MessageBox.Show(message); };
                vm.LoadForToday();
                RefreshCol();
                vm.HeadacheNotes.CollectionChanged += (_, _) => { RefreshCol(); };
                dgPain.SizeChanged += (_, _) => { RefreshCol(); };

                gridState.Visibility = Visibility.Collapsed;
            }
        }

        private void RefreshCol()
        {
            if (columnTime == null || columnDuration == null || columnIntensity == null || columnLocality == null || dgPain == null || dgPain.ActualWidth == 0)
                return;

            columnTime.Width = new DataGridLength(150);
            columnbtn.Width = new DataGridLength(150);
            columnDuration.Width = new DataGridLength(200);
            columnIntensity.Width = new DataGridLength(150);
            columnLocality.Width = new DataGridLength(dgPain.ActualWidth - 650);

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (gridState.Visibility == Visibility.Visible)
                gridState.Visibility = Visibility.Collapsed;
            else gridState.Visibility = Visibility.Visible;
        }
    }
}
