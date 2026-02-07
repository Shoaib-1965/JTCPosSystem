using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using JTC.POS.Core.Interfaces;
using JTC.POS.Models.Entities;

namespace JTC.POS.UI.ViewModels;

/// <summary>
/// Inventory ViewModel - Stock management and purchase orders
/// </summary>
public partial class InventoryViewModel : ViewModelBase
{
    private readonly IProductService _productService;

    [ObservableProperty]
    private ObservableCollection<Product> _lowStockProducts = new();

    [ObservableProperty]
    private ObservableCollection<StockMovement> _recentMovements = new();

    public InventoryViewModel(IProductService productService)
    {
        _productService = productService;
        _ = LoadDataAsync();
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        try
        {
            IsLoading = true;
            var lowStock = await _productService.GetLowStockProductsAsync();
            LowStockProducts = new ObservableCollection<Product>(lowStock);
        }
        catch
        {
            // Handle error
        }
        finally
        {
            IsLoading = false;
        }
    }
}
