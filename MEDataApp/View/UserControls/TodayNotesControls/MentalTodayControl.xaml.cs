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

namespace MEDataApp.View.UserControls.TodayNotesControls
{
    /// <summary>
    /// Interaction logic for MentalTodayControl.xaml
    /// </summary>
    public partial class MentalTodayControl : UserControl
    {
        public MentalTodayControl()
        {
            InitializeComponent();

            DataContextChanged += (_, _) => { DataInitialize(); };

        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            DataInitialize();
        }

        private void DataInitialize()
        {
            if (DataContext != null && DataContext is MentalMetricVM vm)
            {
                vm.ErrorRequested += message => { MessageBox.Show(message); };
                vm.LoadForToday();
                RefreshCol();

                vm.MentalStates.CollectionChanged += (_, _) => { RefreshCol(); };
                dgMentalState.SizeChanged += (_, _) => { RefreshCol(); };

                gridState.Visibility = Visibility.Collapsed;

            }
        }

        private void RefreshCol()
        {
            if (columnTime == null || columnState == null || columnEmotoon == null || columnbtn == null || dgMentalState == null || dgMentalState.ActualWidth == 0)
                return;

            columnTime.Width = new DataGridLength(200);
            columnbtn.Width = new DataGridLength(200);
            columnState.Width = new DataGridLength((dgMentalState.ActualWidth - 400)/2 - 1);
            columnEmotoon.Width = new DataGridLength((dgMentalState.ActualWidth - 400)/ 2 - 1);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (gridState.Visibility == Visibility.Visible)
                gridState.Visibility = Visibility.Collapsed;
            else gridState.Visibility = Visibility.Visible;
        }
    }
}
