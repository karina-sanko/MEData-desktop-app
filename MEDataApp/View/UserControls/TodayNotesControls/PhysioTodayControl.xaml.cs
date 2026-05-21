using MEDataApp.ViewModel;
using Microsoft.VisualBasic;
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
using System.Windows.Threading;

namespace MEDataApp.View.UserControls.TodayNotesControls
{
    /// <summary>
    /// Interaction logic for PhysioTodayControl.xaml
    /// </summary>
    public partial class PhysioTodayControl : UserControl
    {
        public PhysioTodayControl()
        {
            InitializeComponent();
            DataContextChanged += (_, _) => { DataInitialize(); };
        }

        private void DataInitialize()
        {
            if (DataContext is PhysioMetricVM vm)
            {
                vm.ErrorRequested += message => MessageBox.Show(message);
                //vm.LoadForCategoryToday();
                vm.PhysioNotes.CollectionChanged += (_, _) => { RefreshCol(); };
                dgState.SizeChanged += (_, _) => { RefreshCol(); };

                gPhysioState.Visibility = Visibility.Collapsed;
            }
        }

        private void RefreshCol()
        {
            if (columnTime == null || columnData == null || columnbtn == null || dgState == null || dgState.ActualWidth == 0)
                return;

            columnTime.Width = new DataGridLength(200);
            columnbtn.Width = new DataGridLength(200);
            columnData.Width = dgState.ActualWidth - 402;

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (gPhysioState.Visibility == Visibility.Visible)
                gPhysioState.Visibility = Visibility.Collapsed;
            else gPhysioState.Visibility = Visibility.Visible;
        }
    }
}
