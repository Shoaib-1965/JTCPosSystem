using System.Windows.Controls;

namespace JTC.POS.UI.Views.Inventory;

public partial class InventoryView : UserControl
{
    public InventoryView()
    {
        InitializeComponent();
        DataContext = App.GetService<ViewModels.InventoryViewModel>();
    }
}
