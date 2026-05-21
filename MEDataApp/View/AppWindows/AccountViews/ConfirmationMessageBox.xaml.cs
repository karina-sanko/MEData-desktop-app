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

namespace MEDataApp.View.AppWindows.AccountViews
{
    /// <summary>
    /// Interaction logic for ConfirmationMessageBox.xaml
    /// </summary>
    public partial class ConfirmationMessageBox : Window
    {
        public bool Result { get; private set; } = false;

        public ConfirmationMessageBox()
        {
            InitializeComponent();
        }
        public ConfirmationMessageBox(string message)
        {
            InitializeComponent();
            tbMessage.Text = message;
        }

        private void btnOK_Click(object sender, RoutedEventArgs e)
        {
            Result = true;
            Close();
        }

        private void btnNO_Click(object sender, RoutedEventArgs e)
        {
            Result = false;
            Close();
        }

        public static bool Show(string message)
        {
            var dialog = new ConfirmationMessageBox(message);
            dialog.ShowDialog();
            return dialog.Result;
        }
    }
}
