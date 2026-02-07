using System.Windows.Controls;

namespace JTC.POS.UI.Views.Reports;

public partial class ReportsView : UserControl
{
    public ReportsView()
    {
        InitializeComponent();
        DataContext = App.GetService<ViewModels.ReportsViewModel>();
    }
}
