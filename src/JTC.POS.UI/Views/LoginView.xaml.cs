using System.Windows;
using System.Windows.Controls;

namespace JTC.POS.UI.Views;

/// <summary>
/// Login View code-behind
/// </summary>
public partial class LoginView : Window
{
    public LoginView()
    {
        InitializeComponent();
        DataContext = App.GetService<ViewModels.LoginViewModel>();
        
        // Focus username on load
        Loaded += (s, e) => UsernameBox.Focus();
        
        // Allow dragging window
        MouseLeftButtonDown += (s, e) => DragMove();
    }

    private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (DataContext is ViewModels.LoginViewModel vm)
        {
            vm.Password = ((PasswordBox)sender).Password;
        }
    }
}
