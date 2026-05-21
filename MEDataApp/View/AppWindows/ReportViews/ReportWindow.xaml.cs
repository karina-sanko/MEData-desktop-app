using PdfSharp.Drawing;
using PdfSharp.Pdf;
using System.IO;
using System.Printing;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Xps;

namespace MEDataApp.View.AppWindows.ReportViews
{
    /// <summary>
    /// Interaction logic for ReportWindow.xaml
    /// </summary>
    public partial class ReportWindow : Window
    {
        public ReportWindow()
        {
            InitializeComponent();
        }

        //private void SaveButton_Click(object sender, RoutedEventArgs e)
        //{
        //    foreach (Window window in Application.Current.Windows)
        //    {
        //        if (window is ReportWindow reportWindow)
        //        {
        //            var control = reportWindow.GetReportControl();
        //            if (control != null)
        //            {
        //                PrintDialog pd = new PrintDialog();
        //                if (pd.ShowDialog() == true)
        //                {
        //                    XpsDocumentWriter writer = PrintQueue.CreateXpsDocumentWriter(pd.PrintQueue);
        //                    writer.Write(control); // <- Це вже візуальний елемент!


        //                }
        //                if (pd.ShowDialog() == true)
        //                {
        //                    IDocumentPaginatorSource idp = FlowDoc;
        //                    pd.PrintDocument(idp.DocumentPaginator, "Flow Document");
        //                }
        //            }
        //        }


        //    }

        //var dlg = new Microsoft.Win32.SaveFileDialog()
        //{
        //    Filter = "PDF files (*.pdf)|*.pdf",
        //    FileName = "Report.pdf"
        //};
        //if (dlg.ShowDialog() == true)
        //{
        //    ExportReportToPdf(dlg.FileName);
        //    MessageBox.Show("Збережено у PDF!", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
        //}
        //}

        //public UserControl? GetReportControl()
        //{
        //    return FindVisualChild<UserControl>(ReportContentControl);
        //}

        //private static T? FindVisualChild<T>(DependencyObject parent) where T : DependencyObject
        //{
        //    for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        //    {
        //        DependencyObject child = VisualTreeHelper.GetChild(parent, i);
        //        if (child is T typedChild)
        //            return typedChild;

        //        var result = FindVisualChild<T>(child);
        //        if (result != null)
        //            return result;
        //    }
        //    return null;
        //}

        //public void ExportReportToPdf(string outputPath)
        //{
        //    // 1. Знаходимо контрол з візуального дерева
        //    var reportControl = FindVisualChild<GenerateReportControl>(ReportContentControl);
        //    if (reportControl == null) return;

        //    // 2. Отримуємо розміри
        //    var bounds = VisualTreeHelper.GetDescendantBounds(reportControl);
        //    double dpi = 86; // стандартний WPF DPI

        //    // 3. Рендеримо у bitmap
        //    var rtb = new RenderTargetBitmap(
        //        (int)bounds.Width, (int)bounds.Height,
        //        dpi, dpi,
        //        PixelFormats.Pbgra32);

        //    var dv = new DrawingVisual();
        //    using (var ctx = dv.RenderOpen())
        //    {
        //        var vb = new VisualBrush(reportControl);
        //        ctx.DrawRectangle(vb, null, new Rect(new Point(), bounds.Size));
        //    }
        //    rtb.Render(dv);

        //    // 4. Експортуємо у PNG-потік
        //    var encoder = new PngBitmapEncoder();
        //    encoder.Frames.Add(BitmapFrame.Create(rtb));

        //    byte[] imageBytes;
        //    using (var ms = new MemoryStream())
        //    {
        //        encoder.Save(ms);
        //        imageBytes = ms.ToArray();
        //    }

        //    // 5. Створюємо PDF і вставляємо картинку
        //    using (var doc = new PdfDocument())
        //    {
        //        var page = doc.AddPage();
        //        page.Width = XUnit.FromPoint(bounds.Width * 72 / dpi);
        //        page.Height = XUnit.FromPoint(bounds.Height * 72 / dpi);

        //        using (var gfx = XGraphics.FromPdfPage(page))
        //        using (var imgStream = new MemoryStream(imageBytes))
        //        {
        //            var ximg = XImage.FromStream(imgStream); // без лямбди
        //            gfx.DrawImage(ximg, 0, 0, page.Width, page.Height);
        //        }

        //        doc.Save(outputPath);
        //    }
        //}
    }
}
