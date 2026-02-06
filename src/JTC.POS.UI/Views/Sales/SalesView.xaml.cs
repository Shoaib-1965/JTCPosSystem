using System.Windows;
using System.Windows.Controls;

namespace JTC.POS.UI.Views.Sales;

/// <summary>
/// Sales/POS View code-behind
/// </summary>
public partial class SalesView : UserControl
{
    public SalesView()
    {
        InitializeComponent();
        DataContext = App.GetService<ViewModels.SalesViewModel>();
    }

    private async void UserControl_Loaded(object sender, RoutedEventArgs e)
    {
        if (DataContext is ViewModels.SalesViewModel vm)
        {
            await vm.LoadCustomersCommand.ExecuteAsync(null);
        }
    }
}
