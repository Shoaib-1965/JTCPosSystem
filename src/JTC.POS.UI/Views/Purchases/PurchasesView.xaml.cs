using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace JTC.POS.UI.Views.Purchases;

public partial class PurchasesView : UserControl
{
    public PurchasesView()
    {
        InitializeComponent();
        DataContext = App.GetService<ViewModels.PurchasesViewModel>();
    }

    private async void UserControl_Loaded(object sender, RoutedEventArgs e)
    {
        if (DataContext is ViewModels.PurchasesViewModel vm)
        {
            await vm.LoadPurchasesCommand.ExecuteAsync(null);
        }
    }
}
