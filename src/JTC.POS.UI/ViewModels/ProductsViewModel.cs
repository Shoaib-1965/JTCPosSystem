using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using JTC.POS.Core.Interfaces;
using JTC.POS.Models.Entities;

namespace JTC.POS.UI.ViewModels;

/// <summary>
/// Products ViewModel - Product management with CRUD operations
/// </summary>
public partial class ProductsViewModel : ViewModelBase
{
    private readonly IProductService _productService;

    [ObservableProperty]
    private ObservableCollection<Product> _products = new();

    [ObservableProperty]
    private ObservableCollection<Category> _categories = new();

    [ObservableProperty]
    private Product? _selectedProduct;

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private Category? _selectedCategory;

    [ObservableProperty]
    private bool _showOnlyLowStock;

    [ObservableProperty]
    private bool _isEditMode;

    [ObservableProperty]
    private Product _editingProduct = new();

    public ProductsViewModel(IProductService productService)
    {
        _productService = productService;
        _ = LoadProductsAsync();
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        await LoadProductsAsync();
    }

    [RelayCommand]
    private async Task SearchAsync()
    {
        await LoadProductsAsync();
    }

    private async Task LoadProductsAsync()
    {
        try
        {
            IsLoading = true;
            ClearMessages();

            var products = await _productService.GetAllProductsAsync(true);

            // Apply filters
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                var term = SearchText.ToLower();
                products = products.Where(p =>
                    p.SKU.ToLower().Contains(term) ||
                    p.DisplayName.ToLower().Contains(term) ||
                    (p.Barcode != null && p.Barcode.Contains(term))
                ).ToList();
            }

            if (SelectedCategory != null)
            {
                products = products.Where(p => p.CategoryId == SelectedCategory.CategoryId).ToList();
            }

            if (ShowOnlyLowStock)
            {
                products = products.Where(p => p.StockQuantity <= p.ReorderLevel).ToList();
            }

            Products = new ObservableCollection<Product>(products);
        }
        catch (Exception ex)
        {
            ShowError($"Failed to load products: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private void NewProduct()
    {
        EditingProduct = new Product
        {
            IsActive = true,
            StockQuantity = 0,
            ReorderLevel = 5
        };
        IsEditMode = true;
    }

    [RelayCommand]
    private void EditProduct(Product? product)
    {
        if (product != null) SelectedProduct = product;
        if (SelectedProduct == null) return;

        // Clone for editing
        EditingProduct = new Product
        {
            ProductId = SelectedProduct.ProductId,
            SKU = SelectedProduct.SKU,
            Barcode = SelectedProduct.Barcode,
            DisplayName = SelectedProduct.DisplayName,
            SaleName = SelectedProduct.SaleName,
            CategoryId = SelectedProduct.CategoryId,
            SupplierId = SelectedProduct.SupplierId,
            PurchasePrice = SelectedProduct.PurchasePrice,
            RetailPrice = SelectedProduct.RetailPrice,
            WholesalerPrice = SelectedProduct.WholesalerPrice,
            SalesmanPrice = SelectedProduct.SalesmanPrice,
            StockQuantity = SelectedProduct.StockQuantity,
            ReorderLevel = SelectedProduct.ReorderLevel,
            MaxStockLevel = SelectedProduct.MaxStockLevel,
            Description = SelectedProduct.Description,
            IsActive = SelectedProduct.IsActive
        };
        IsEditMode = true;
    }

    [RelayCommand]
    private async Task SaveProductAsync()
    {
        try
        {
            IsLoading = true;

            if (string.IsNullOrWhiteSpace(EditingProduct.SKU))
            {
                ShowError("SKU is required");
                return;
            }

            if (string.IsNullOrWhiteSpace(EditingProduct.DisplayName))
            {
                ShowError("Product name is required");
                return;
            }

            if (EditingProduct.RetailPrice <= 0)
            {
                ShowError("Retail price must be greater than 0");
                return;
            }

            if (EditingProduct.ProductId == 0)
            {
                // New product
                await _productService.CreateProductAsync(EditingProduct);
                ShowSuccess("Product created successfully");
            }
            else
            {
                // Update existing
                await _productService.UpdateProductAsync(EditingProduct);
                ShowSuccess("Product updated successfully");
            }

            IsEditMode = false;
            await LoadProductsAsync();
        }
        catch (Exception ex)
        {
            ShowError($"Failed to save product: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private void CancelEdit()
    {
        IsEditMode = false;
        EditingProduct = new Product();
    }

    [RelayCommand]
    private async Task DeleteProductAsync()
    {
        if (SelectedProduct == null) return;

        try
        {
            IsLoading = true;
            await _productService.DeleteProductAsync(SelectedProduct.ProductId);
            ShowSuccess("Product deleted successfully");
            await LoadProductsAsync();
        }
        catch (Exception ex)
        {
            ShowError($"Failed to delete product: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task AdjustStockAsync(int adjustment)
    {
        if (SelectedProduct == null) return;

        try
        {
            await _productService.AdjustStockAsync(
                SelectedProduct.ProductId,
                adjustment,
                "Manual adjustment",
                1 // TODO: Get current user ID
            );
            await LoadProductsAsync();
            ShowSuccess($"Stock adjusted by {adjustment}");
        }
        catch (Exception ex)
        {
            ShowError($"Failed to adjust stock: {ex.Message}");
        }
    }

    partial void OnSearchTextChanged(string value)
    {
        _ = LoadProductsAsync();
    }

    partial void OnSelectedCategoryChanged(Category? value)
    {
        _ = LoadProductsAsync();
    }

    partial void OnShowOnlyLowStockChanged(bool value)
    {
        _ = LoadProductsAsync();
    }
}
