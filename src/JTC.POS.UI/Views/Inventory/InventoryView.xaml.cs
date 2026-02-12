using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace JTC.POS.UI.Views.Inventory;

public partial class InventoryView : UserControl
{
    public InventoryView()
    {
        InitializeComponent();
        DataContext = App.GetService<ViewModels.InventoryViewModel>();
    }

    private async void UserControl_Loaded(object sender, RoutedEventArgs e)
    {
        if (DataContext is ViewModels.InventoryViewModel vm)
        {
            await vm.LoadDataCommand.ExecuteAsync(null);
        }
    }
}
