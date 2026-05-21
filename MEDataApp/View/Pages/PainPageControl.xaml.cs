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
    /// Interaction logic for PainPageControl.xaml
    /// </summary>
    public partial class PainPageControl : UserControl
    {
        public PainPageControl()
        {
            InitializeComponent();
        }

        private void btnSection_Click(object sender, RoutedEventArgs e)
        {
            var brushSelection = TryFindResource("buttonsColor") as Brush;
            var brushBase = TryFindResource("primaryColor") as Brush;

            if (brushBase != null)
            {
                btnHeadachePain.Background = brushBase;
                btnGeneralPain.Background = brushBase;
            }

            if (sender is Button btn && brushSelection != null)
            {
                btn.Background = brushSelection;
            }
        }
    }
}
