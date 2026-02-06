using System.Windows;
using System.Windows.Controls;

namespace JTC.POS.UI.Views.Dashboard;

/// <summary>
/// Dashboard View code-behind
/// </summary>
public partial class DashboardView : UserControl
{
    public DashboardView()
    {
        InitializeComponent();
        DataContext = App.GetService<ViewModels.DashboardViewModel>();
    }

    private async void UserControl_Loaded(object sender, RoutedEventArgs e)
    {
        if (DataContext is ViewModels.DashboardViewModel vm)
        {
            await vm.LoadDataCommand.ExecuteAsync(null);
        }
    }
}
