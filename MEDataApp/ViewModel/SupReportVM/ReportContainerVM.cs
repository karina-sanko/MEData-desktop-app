using MEDataApp.Models.HealthReports;
using MEDataApp.MVVM;
using System.Windows.Controls;
using System.Windows.Documents;

namespace MEDataApp.ViewModel.SupReportVM
{
    public class ReportContainerVM: ViewModelBase
    {
        private ViewModelBase currentReport;

        public ViewModelBase CurrentReport
        {
            get => currentReport;
            set
            {
                currentReport = value;
                OnPropertyChanged();
            }
        }

        public RelayCommand SaveCommand => new RelayCommand(execute => { SaveReport(); });

        private void SaveReport()
        {
            PrintDialog pd = new PrintDialog();
            if (CurrentReport is GenerateFDocReportVM vm)
            {
                if (pd.ShowDialog() == true)
                {
                    IDocumentPaginatorSource idp = vm.MyReportDocument;
                    pd.PrintDocument(idp.DocumentPaginator, "Flow Document");
                }
            }

        }

        public ReportContainerVM(int idUser, object? parameterNote = null)
        {
            if (parameterNote is ReportProperty property)
                CurrentReport = new GenerateFDocReportVM(idUser, property);
        }
    }
}
