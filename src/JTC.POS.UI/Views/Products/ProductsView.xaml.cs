using System.Windows.Controls;

namespace JTC.POS.UI.Views.Products;

public partial class ProductsView : UserControl
{
    public ProductsView()
    {
        InitializeComponent();
        DataContext = App.GetService<ViewModels.ProductsViewModel>();
    }
}
