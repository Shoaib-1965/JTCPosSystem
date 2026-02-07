using System.Windows.Controls;

namespace JTC.POS.UI.Views.Settings;

public partial class SettingsView : UserControl
{
    public SettingsView()
    {
        InitializeComponent();
        DataContext = App.GetService<ViewModels.SettingsViewModel>();
    }
}
