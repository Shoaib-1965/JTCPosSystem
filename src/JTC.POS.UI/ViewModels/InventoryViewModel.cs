using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using JTC.POS.Core.Interfaces;
using JTC.POS.Models.Entities;

namespace JTC.POS.UI.ViewModels;

/// <summary>
/// Inventory ViewModel - Stock management, adjustments, and movement history
/// </summary>
public partial class InventoryViewModel : ViewModelBase
{
    private readonly IProductService _productService;

    [ObservableProperty]
    private ObservableCollection<Product> _allProducts = new();

    [ObservableProperty]
    private ObservableCollection<Product> _lowStockProducts = new();

    [ObservableProperty]
    private ObservableCollection<StockMovement> _recentMovements = new();

    [ObservableProperty]
    private Product? _selectedProduct;

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private bool _showOnlyLowStock;

    [ObservableProperty]
    private int _adjustmentQuantity;

    [ObservableProperty]
    private string _adjustmentReason = string.Empty;

    [ObservableProperty]
    private string _selectedView = "All Stock";

    public ObservableCollection<string> ViewOptions { get; } = new()
    {
        "All Stock", "Low Stock", "Movement History"
    };

    public InventoryViewModel(IProductService productService)
    {
        _productService = productService;
    }

    [RelayCommand]
    private async Task LoadDataAsync()
    {
        try
        {
            IsLoading = true;
            ClearMessages();

            var products = await _productService.GetAllProductsAsync();

            // Apply search filter
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                var term = SearchText.ToLower();
                products = products.Where(p =>
                    p.SKU.ToLower().Contains(term) ||
                    p.DisplayName.ToLower().Contains(term) ||
                    (p.Barcode != null && p.Barcode.Contains(term))
                ).ToList();
            }

            AllProducts = new ObservableCollection<Product>(products);

            var lowStock = products.Where(p => p.StockQuantity <= p.ReorderLevel).ToList();
            LowStockProducts = new ObservableCollection<Product>(lowStock);
        }
        catch (Exception ex)
        {
            ShowError($"Failed to load inventory: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        await LoadDataAsync();
    }

    [RelayCommand]
    private async Task AdjustStockAsync()
    {
        if (SelectedProduct == null)
        {
            ShowError("Please select a product");
            return;
        }

        if (AdjustmentQuantity == 0)
        {
            ShowError("Adjustment quantity cannot be zero");
            return;
        }

        if (string.IsNullOrWhiteSpace(AdjustmentReason))
        {
            ShowError("Please provide a reason for the adjustment");
            return;
        }

        try
        {
            IsLoading = true;
            await _productService.AdjustStockAsync(
                SelectedProduct.ProductId,
                AdjustmentQuantity,
                AdjustmentReason,
                1 // TODO: Get current user ID
            );

            ShowSuccess($"Stock adjusted by {AdjustmentQuantity:+#;-#;0} for {SelectedProduct.DisplayName}");
            AdjustmentQuantity = 0;
            AdjustmentReason = string.Empty;
            await LoadDataAsync();
        }
        catch (Exception ex)
        {
            ShowError($"Failed to adjust stock: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    partial void OnSearchTextChanged(string value)
    {
        _ = LoadDataAsync();
    }

    partial void OnShowOnlyLowStockChanged(bool value)
    {
        _ = LoadDataAsync();
    }

    partial void OnSelectedViewChanged(string value)
    {
        _ = LoadDataAsync();
    }
}
