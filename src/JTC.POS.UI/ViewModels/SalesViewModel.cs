using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using JTC.POS.Core.Interfaces;
using JTC.POS.Models.DTOs;
using JTC.POS.Models.Entities;
using JTC.POS.Common.Helpers;
using JTC.POS.Common.Constants;

namespace JTC.POS.UI.ViewModels;

/// <summary>
/// Sales/POS ViewModel - Core sales functionality with multi-tab support
/// </summary>
public partial class SalesViewModel : ViewModelBase
{
    private readonly IProductService _productService;
    private readonly ISalesService _salesService;
    private readonly ICustomerService _customerService;
    private readonly IAuthService _authService;

    // Current sale session
    [ObservableProperty]
    private SaleSessionDto _currentSession = new();

    // Multi-tab support
    [ObservableProperty]
    private ObservableCollection<SaleSessionDto> _saleSessions = new();

    [ObservableProperty]
    private int _selectedSessionIndex = 0;

    // Product search
    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private ObservableCollection<ProductSearchDto> _searchResults = new();

    [ObservableProperty]
    private ProductSearchDto? _selectedSearchResult;

    // Customer selection
    [ObservableProperty]
    private ObservableCollection<CustomerListDto> _customers = new();

    [ObservableProperty]
    private CustomerListDto? _selectedCustomer;

    // Customer type tabs
    [ObservableProperty]
    private string _selectedCustomerType = AppConstants.CustomerTypes.WalkingCustomer;

    // Quick add for non-catalog items
    [ObservableProperty]
    private string _quickItemName = string.Empty;

    [ObservableProperty]
    private decimal _quickItemPrice;

    [ObservableProperty]
    private int _quickItemQty = 1;

    // Payment
    [ObservableProperty]
    private decimal _tenderedAmount;

    [ObservableProperty]
    private decimal _changeAmount;

    [ObservableProperty]
    private string _selectedPaymentMethod = AppConstants.PaymentMethods.Cash;

    // Payment methods list
    public ObservableCollection<string> PaymentMethods { get; } = new()
    {
        AppConstants.PaymentMethods.Cash,
        AppConstants.PaymentMethods.Card,
        AppConstants.PaymentMethods.Online,
        AppConstants.PaymentMethods.Credit
    };

    // Customer types list
    public ObservableCollection<string> CustomerTypes { get; } = new()
    {
        AppConstants.CustomerTypes.WalkingCustomer,
        AppConstants.CustomerTypes.Shopkeeper,
        AppConstants.CustomerTypes.Salesman
    };

    public SalesViewModel(
        IProductService productService,
        ISalesService salesService,
        ICustomerService customerService,
        IAuthService authService)
    {
        _productService = productService;
        _salesService = salesService;
        _customerService = customerService;
        _authService = authService;

        // Initialize with one session
        CreateNewSession();
    }

    #region Session Management

    [RelayCommand]
    private void CreateNewSession()
    {
        var session = new SaleSessionDto
        {
            TabName = $"Sale {SaleSessions.Count + 1}",
            CustomerType = SelectedCustomerType
        };

        SaleSessions.Add(session);
        SelectedSessionIndex = SaleSessions.Count - 1;
        CurrentSession = session;
    }

    [RelayCommand]
    private void CloseSession(SaleSessionDto session)
    {
        if (SaleSessions.Count > 1)
        {
            var index = SaleSessions.IndexOf(session);
            SaleSessions.Remove(session);

            if (SelectedSessionIndex >= SaleSessions.Count)
                SelectedSessionIndex = SaleSessions.Count - 1;

            CurrentSession = SaleSessions[SelectedSessionIndex];
        }
    }

    [RelayCommand]
    private void SwitchSession(int index)
    {
        if (index >= 0 && index < SaleSessions.Count)
        {
            SelectedSessionIndex = index;
            CurrentSession = SaleSessions[index];
            SelectedCustomerType = CurrentSession.CustomerType;
        }
    }

    #endregion

    #region Product Search

    [RelayCommand]
    private async Task SearchProductsAsync()
    {
        if (string.IsNullOrWhiteSpace(SearchText))
        {
            SearchResults.Clear();
            return;
        }

        try
        {
            var results = await _productService.SearchProductsAsync(SearchText, 15);
            SearchResults.Clear();
            foreach (var r in results)
                SearchResults.Add(r);
        }
        catch (Exception ex)
        {
            ShowError("Search failed: " + ex.Message);
        }
    }

    partial void OnSearchTextChanged(string value)
    {
        // Trigger search on text change (debounced in real implementation)
        if (!string.IsNullOrWhiteSpace(value) && value.Length >= 2)
        {
            _ = SearchProductsAsync();
        }
    }

    partial void OnSelectedSearchResultChanged(ProductSearchDto? value)
    {
        // Auto-add product to cart when selected from search results
        if (value != null)
        {
            _ = AddProductToCartAsync(value);
            SelectedSearchResult = null; // Reset for next selection
        }
    }

    #endregion

    #region Cart Operations

    [RelayCommand]
    private async Task AddProductToCartAsync(ProductSearchDto? product)
    {
        if (product == null) return;

        // Get price based on customer type
        var price = SelectedCustomerType switch
        {
            AppConstants.CustomerTypes.Shopkeeper => product.WholesalerPrice ?? product.RetailPrice,
            AppConstants.CustomerTypes.Salesman => product.SalesmanPrice ?? product.WholesalerPrice ?? product.RetailPrice,
            _ => product.RetailPrice
        };

        // Check if item already in cart
        var existing = CurrentSession.CartItems.FirstOrDefault(x => x.ProductId == product.ProductId);
        if (existing != null)
        {
            existing.Quantity++;
        }
        else
        {
            CurrentSession.CartItems.Add(new CartItemDto
            {
                ProductId = product.ProductId,
                SKU = product.SKU,
                ProductName = product.DisplayName,
                Quantity = 1,
                UnitPrice = price,
                AvailableStock = product.StockQuantity
            });
        }

        // Play sound feedback
        SoundHelper.PlayItemAddedSound();

        // Clear search
        SearchText = string.Empty;
        SearchResults.Clear();

        // Notify totals changed
        OnPropertyChanged(nameof(CurrentSession));
    }

    [RelayCommand]
    private void AddQuickItem()
    {
        if (string.IsNullOrWhiteSpace(QuickItemName) || QuickItemPrice <= 0)
        {
            ShowError("Please enter item name and price");
            return;
        }

        CurrentSession.CartItems.Add(new CartItemDto
        {
            ProductId = null,
            SKU = "CUSTOM",
            ProductName = QuickItemName,
            Quantity = QuickItemQty,
            UnitPrice = QuickItemPrice,
            IsCustomItem = true
        });

        SoundHelper.PlayItemAddedSound();

        // Clear quick add fields
        QuickItemName = string.Empty;
        QuickItemPrice = 0;
        QuickItemQty = 1;

        OnPropertyChanged(nameof(CurrentSession));
    }

    [RelayCommand]
    private void RemoveCartItem(CartItemDto item)
    {
        CurrentSession.CartItems.Remove(item);
        OnPropertyChanged(nameof(CurrentSession));
    }

    [RelayCommand]
    private void UpdateQuantity(CartItemDto item)
    {
        if (item.Quantity <= 0)
        {
            CurrentSession.CartItems.Remove(item);
        }
        OnPropertyChanged(nameof(CurrentSession));
    }

    [RelayCommand]
    private void ClearCart()
    {
        CurrentSession.CartItems.Clear();
        CurrentSession.DiscountAmount = 0;
        CurrentSession.DiscountPercent = 0;
        SelectedCustomer = null;
        OnPropertyChanged(nameof(CurrentSession));
    }

    #endregion

    #region Customer Type & Pricing

    partial void OnSelectedCustomerTypeChanged(string value)
    {
        CurrentSession.CustomerType = value;

        // Update prices for all items
        foreach (var item in CurrentSession.CartItems)
        {
            if (item.ProductId.HasValue)
            {
                // Re-fetch price based on new type - simplified for now
                // In real implementation, would lookup product and update price
            }
        }

        OnPropertyChanged(nameof(CurrentSession));
    }

    [RelayCommand]
    private async Task LoadCustomersAsync()
    {
        try
        {
            var customers = await _customerService.GetAllCustomersAsync();
            Customers.Clear();
            foreach (var c in customers)
                Customers.Add(c);
        }
        catch (Exception ex)
        {
            ShowError("Failed to load customers: " + ex.Message);
        }
    }

    partial void OnSelectedCustomerChanged(CustomerListDto? value)
    {
        if (value != null)
        {
            CurrentSession.CustomerId = value.CustomerId;
            CurrentSession.CustomerName = value.CustomerName;
        }
        else
        {
            CurrentSession.CustomerId = null;
            CurrentSession.CustomerName = null;
        }
    }

    #endregion

    #region Discount

    [RelayCommand]
    private void ApplyPercentDiscount(decimal percent)
    {
        CurrentSession.DiscountPercent = percent;
        CurrentSession.DiscountAmount = CurrentSession.SubTotal * (percent / 100);
        OnPropertyChanged(nameof(CurrentSession));
    }

    [RelayCommand]
    private void ApplyFixedDiscount(decimal amount)
    {
        CurrentSession.DiscountAmount = amount;
        CurrentSession.DiscountPercent = 0;
        OnPropertyChanged(nameof(CurrentSession));
    }

    #endregion

    #region Payment & Completion

    partial void OnTenderedAmountChanged(decimal value)
    {
        ChangeAmount = CalculationHelper.CalculateChange(CurrentSession.NetAmount, value);
    }

    [RelayCommand]
    private async Task CompleteSaleAsync()
    {
        if (!CurrentSession.CartItems.Any())
        {
            ShowError("Cart is empty");
            return;
        }

        // Validate credit sale has customer
        if (SelectedPaymentMethod == AppConstants.PaymentMethods.Credit && !CurrentSession.CustomerId.HasValue)
        {
            ShowError("Credit sales require a customer selection");
            return;
        }

        // Validate tendered amount for cash
        if (SelectedPaymentMethod == AppConstants.PaymentMethods.Cash && TenderedAmount < CurrentSession.NetAmount)
        {
            ShowError("Insufficient payment amount");
            return;
        }

        IsLoading = true;

        try
        {
            var session = _authService.GetCurrentSession();
            if (session == null)
            {
                ShowError("Session expired. Please login again.");
                return;
            }

            var payment = new PaymentRequestDto
            {
                PaymentMethod = SelectedPaymentMethod,
                TenderedAmount = TenderedAmount,
                IsCredit = SelectedPaymentMethod == AppConstants.PaymentMethods.Credit
            };

            var result = await _salesService.CompleteSaleAsync(CurrentSession, payment, session.UserId);

            if (result.Success)
            {
                SoundHelper.PlaySuccessSound();
                ShowSuccess($"Sale completed! Bill: {result.SaleCode}");

                // Show printable receipt
                var cashierName = session?.FullName ?? "Cashier";
                var receiptWindow = new Views.Receipt.ReceiptWindow();
                receiptWindow.LoadReceipt(CurrentSession, result, SelectedPaymentMethod, TenderedAmount, cashierName);

                // Reset session before showing receipt (so user can start new sale)
                var sessionCopy = CurrentSession;
                ClearCart();
                TenderedAmount = 0;
                ChangeAmount = result.ChangeAmount;

                receiptWindow.Owner = System.Windows.Application.Current.MainWindow;
                receiptWindow.ShowDialog();
            }
            else
            {
                ShowError(result.Message);
            }
        }
        catch (Exception ex)
        {
            ShowError("Sale failed: " + ex.Message);
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private void HoldSale()
    {
        CurrentSession.IsOnHold = true;
        CurrentSession.TabName = $"[HOLD] {CurrentSession.TabName}";

        // Create new session
        CreateNewSession();

        ShowSuccess("Sale put on hold");
    }

    #endregion
}
