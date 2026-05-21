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
using System.Windows.Shapes;

namespace MEDataApp.View.AppWindows
{
    /// <summary>
    /// Interaction logic for MainMenuWindow.xaml
    /// </summary>
    public partial class MainMenuWindow : Window
    {
        public MainMenuWindow()
        {
            InitializeComponent();
        }

        // Відкрити / закрити меню
        private void MenuButton_Click(object sender, RoutedEventArgs e)
        {
            if (gridMenu.Visibility == Visibility.Visible)
                gridMenu.Visibility = Visibility.Collapsed;
            else gridMenu.Visibility = Visibility.Visible;
        }

        // Вікрити / закрити підпункти меню
        private void HealthTrackingBtn_Click(object sender, RoutedEventArgs e)
        {
            if (spHealthTrackingBtns.Visibility == Visibility.Visible)
                spHealthTrackingBtns.Visibility = Visibility.Collapsed;
            else spHealthTrackingBtns.Visibility = Visibility.Visible;
        }

        private void NavButtons_Click(object sender, RoutedEventArgs e)
        {
            //gridMenu.Visibility = Visibility.Collapsed;

            var brushSelection = TryFindResource("buttonsColor") as Brush;
            var brushBase = TryFindResource("primaryColor") as Brush;
            var brushSubNav = Brushes.White;

            if (brushBase != null)
            {
                btnHome.Background = brushBase;
                btnReport.Background = brushBase;
            }

            if (brushSubNav != null)
            {
                btnPhysioMetric.Background = brushSubNav;
                btnMentalMetric.Background = brushSubNav;
                btnGeneralState.Background = brushSubNav;
                btnPain.Background = brushSubNav;
            }


            if (sender is Button btn && brushSelection != null)
            {
                btn.Background = brushSelection;
            }
        }
    }
}
