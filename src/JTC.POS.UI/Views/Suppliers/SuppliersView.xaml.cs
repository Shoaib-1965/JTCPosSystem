using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace JTC.POS.UI.Views.Suppliers;

public partial class SuppliersView : UserControl
{
    public SuppliersView()
    {
        InitializeComponent();
        DataContext = App.GetService<ViewModels.SuppliersViewModel>();
    }

    private async void UserControl_Loaded(object sender, RoutedEventArgs e)
    {
        if (DataContext is ViewModels.SuppliersViewModel vm)
        {
            await vm.LoadSuppliersCommand.ExecuteAsync(null);
        }
    }
}
