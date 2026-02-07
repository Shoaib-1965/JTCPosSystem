using System.Windows.Controls;

namespace JTC.POS.UI.Views.Customers;

public partial class CustomersView : UserControl
{
    public CustomersView()
    {
        InitializeComponent();
        DataContext = App.GetService<ViewModels.CustomersViewModel>();
    }
}
