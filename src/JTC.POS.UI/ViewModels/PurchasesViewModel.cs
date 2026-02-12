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
/// ViewModel for Purchase Order Management
/// </summary>
public partial class PurchasesViewModel : ViewModelBase
{
    private readonly IPurchaseService _purchaseService;
    private readonly ISupplierService _supplierService;
    private readonly IProductService _productService;

    [ObservableProperty]
    private ObservableCollection<Purchase> _purchases = new();

    [ObservableProperty]
    private ObservableCollection<Supplier> _suppliers = new();

    [ObservableProperty]
    private ObservableCollection<Product> _products = new();

    [ObservableProperty]
    private Purchase? _selectedPurchase;

    [ObservableProperty]
    private bool _isEditMode;

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private string _selectedStatusFilter = "All";

    // Editing fields
    [ObservableProperty]
    private Supplier? _selectedSupplier;

    [ObservableProperty]
    private ObservableCollection<PurchaseItem> _editingItems = new();

    [ObservableProperty]
    private decimal _editDiscountAmount;

    [ObservableProperty]
    private decimal _editPaidAmount;

    [ObservableProperty]
    private string _editNotes = string.Empty;

    // New item fields
    [ObservableProperty]
    private Product? _selectedProduct;

    [ObservableProperty]
    private int _newItemQuantity = 1;

    [ObservableProperty]
    private decimal _newItemUnitCost;

    [ObservableProperty]
    private DateTime _filterFromDate = DateTime.Today.AddDays(-30);

    [ObservableProperty]
    private DateTime _filterToDate = DateTime.Today;

    public ObservableCollection<string> StatusOptions { get; } = new()
    {
        "All", "Pending", "Received"
    };

    public PurchasesViewModel(IPurchaseService purchaseService, ISupplierService supplierService, IProductService productService)
    {
        _purchaseService = purchaseService;
        _supplierService = supplierService;
        _productService = productService;
    }

    [RelayCommand]
    private async Task LoadPurchasesAsync()
    {
        try
        {
            IsLoading = true;
            var purchases = await _purchaseService.GetAllPurchasesAsync(FilterFromDate, FilterToDate);

            if (SelectedStatusFilter != "All")
                purchases = purchases.Where(p => p.Status == SelectedStatusFilter).ToList();

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                var term = SearchText.ToLower();
                purchases = purchases.Where(p =>
                    p.PurchaseCode.ToLower().Contains(term) ||
                    (p.SupplierName != null && p.SupplierName.ToLower().Contains(term))
                ).ToList();
            }

            Purchases.Clear();
            foreach (var p in purchases)
                Purchases.Add(p);
        }
        catch (Exception ex)
        {
            ShowError("Failed to load purchases: " + ex.Message);
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task LoadSuppliersAsync()
    {
        try
        {
            var suppliers = await _supplierService.GetAllSuppliersAsync();
            Suppliers.Clear();
            foreach (var s in suppliers)
                Suppliers.Add(s);
        }
        catch (Exception ex)
        {
            ShowError("Failed to load suppliers: " + ex.Message);
        }
    }

    [RelayCommand]
    private async Task LoadProductsAsync()
    {
        try
        {
            var products = await _productService.GetAllProductsAsync();
            Products.Clear();
            foreach (var p in products)
                Products.Add(p);
        }
        catch (Exception ex)
        {
            ShowError("Failed to load products: " + ex.Message);
        }
    }

    [RelayCommand]
    private void NewPurchase()
    {
        SelectedSupplier = null;
        EditingItems.Clear();
        EditDiscountAmount = 0;
        EditPaidAmount = 0;
        EditNotes = string.Empty;
        SelectedProduct = null;
        NewItemQuantity = 1;
        NewItemUnitCost = 0;
        SelectedPurchase = null;
        IsEditMode = true;
        _ = LoadSuppliersAsync();
        _ = LoadProductsAsync();
    }

    [RelayCommand]
    private void AddItem()
    {
        if (SelectedProduct == null || NewItemQuantity <= 0 || NewItemUnitCost <= 0)
        {
            ShowError("Select a product, enter quantity and unit cost");
            return;
        }

        var item = new PurchaseItem
        {
            ProductId = SelectedProduct.ProductId,
            SKU = SelectedProduct.SKU,
            ProductName = SelectedProduct.DisplayName,
            Quantity = NewItemQuantity,
            UnitCost = NewItemUnitCost,
            LineTotal = NewItemQuantity * NewItemUnitCost
        };

        EditingItems.Add(item);
        SelectedProduct = null;
        NewItemQuantity = 1;
        NewItemUnitCost = 0;
    }

    [RelayCommand]
    private void RemoveItem(PurchaseItem? item)
    {
        if (item != null)
            EditingItems.Remove(item);
    }

    [RelayCommand]
    private async Task SavePurchaseAsync()
    {
        if (SelectedSupplier == null)
        {
            ShowError("Please select a supplier");
            return;
        }

        if (!EditingItems.Any())
        {
            ShowError("Please add at least one item");
            return;
        }

        try
        {
            IsLoading = true;

            var purchase = new Purchase
            {
                SupplierId = SelectedSupplier.SupplierId,
                SupplierName = SelectedSupplier.SupplierName,
                DiscountAmount = EditDiscountAmount,
                PaidAmount = EditPaidAmount,
                Notes = EditNotes,
                PurchaseItems = EditingItems.ToList()
            };

            if (SelectedPurchase != null && SelectedPurchase.PurchaseId > 0)
            {
                purchase.PurchaseId = SelectedPurchase.PurchaseId;
                await _purchaseService.UpdatePurchaseAsync(purchase);
                ShowSuccess("Purchase order updated");
            }
            else
            {
                await _purchaseService.CreatePurchaseAsync(purchase);
                ShowSuccess("Purchase order created");
            }

            IsEditMode = false;
            await LoadPurchasesAsync();
        }
        catch (Exception ex)
        {
            ShowError("Failed to save purchase: " + ex.Message);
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
        EditingItems.Clear();
    }

    [RelayCommand]
    private async Task ReceiveStockAsync()
    {
        if (SelectedPurchase == null) return;

        if (SelectedPurchase.Status == "Received")
        {
            ShowError("Stock already received for this purchase");
            return;
        }

        try
        {
            IsLoading = true;
            await _purchaseService.ReceiveStockAsync(SelectedPurchase.PurchaseId, 1); // TODO: actual user ID
            ShowSuccess($"Stock received for {SelectedPurchase.PurchaseCode}");
            await LoadPurchasesAsync();
        }
        catch (Exception ex)
        {
            ShowError("Failed to receive stock: " + ex.Message);
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task DeletePurchaseAsync()
    {
        if (SelectedPurchase == null) return;

        try
        {
            IsLoading = true;
            var result = await _purchaseService.DeletePurchaseAsync(SelectedPurchase.PurchaseId);
            if (result)
            {
                ShowSuccess("Purchase order deleted");
                await LoadPurchasesAsync();
            }
            else
            {
                ShowError("Cannot delete a received purchase order");
            }
        }
        catch (Exception ex)
        {
            ShowError("Failed to delete purchase: " + ex.Message);
        }
        finally
        {
            IsLoading = false;
        }
    }

    partial void OnSelectedStatusFilterChanged(string value)
    {
        _ = LoadPurchasesAsync();
    }
}
