using System.Windows;

namespace JTC.POS.UI.Views;

/// <summary>
/// Main Window code-behind
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = App.GetService<ViewModels.MainViewModel>();
    }
}
