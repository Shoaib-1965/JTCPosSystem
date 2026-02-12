using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace JTC.POS.UI.Views.Repairs;

public partial class RepairsView : UserControl
{
    public RepairsView()
    {
        InitializeComponent();
        DataContext = App.GetService<ViewModels.RepairsViewModel>();
    }

    private async void UserControl_Loaded(object sender, RoutedEventArgs e)
    {
        if (DataContext is ViewModels.RepairsViewModel vm)
        {
            await vm.LoadRepairsCommand.ExecuteAsync(null);
        }
    }
}
