using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using JTC.POS.Core.Interfaces;
using JTC.POS.Models.DTOs;
using JTC.POS.Models.Entities;

namespace JTC.POS.UI.ViewModels;

/// <summary>
/// Reports ViewModel - Sales, inventory, and credit reports with date range filtering
/// </summary>
public partial class ReportsViewModel : ViewModelBase
{
    private readonly IDashboardService _dashboardService;
    private readonly ISalesService _salesService;
    private readonly IProductService _productService;
    private readonly ICustomerService _customerService;

    [ObservableProperty]
    private DateTime _startDate = DateTime.Today.AddDays(-30);

    [ObservableProperty]
    private DateTime _endDate = DateTime.Today;

    [ObservableProperty]
    private string _selectedReportType = "Daily Sales";

    [ObservableProperty]
    private decimal _totalSales;

    [ObservableProperty]
    private int _totalTransactions;

    [ObservableProperty]
    private decimal _totalProfit;

    // Sales report data
    [ObservableProperty]
    private ObservableCollection<Sale> _salesData = new();

    // Inventory report data
    [ObservableProperty]
    private ObservableCollection<Product> _inventoryData = new();

    [ObservableProperty]
    private int _totalProducts;

    [ObservableProperty]
    private int _lowStockCount;

    [ObservableProperty]
    private decimal _totalStockValue;

    // Credit report data
    [ObservableProperty]
    private ObservableCollection<CustomerListDto> _creditData = new();

    [ObservableProperty]
    private decimal _totalOutstanding;

    [ObservableProperty]
    private int _customersWithBalance;

    public ObservableCollection<string> ReportTypes { get; } = new()
    {
        "Daily Sales", "Inventory Status", "Credit/Outstanding", "Low Stock"
    };

    public ReportsViewModel(IDashboardService dashboardService, ISalesService salesService,
        IProductService productService, ICustomerService customerService)
    {
        _dashboardService = dashboardService;
        _salesService = salesService;
        _productService = productService;
        _customerService = customerService;
    }

    [RelayCommand]
    private async Task GenerateReportAsync()
    {
        try
        {
            IsLoading = true;
            ClearMessages();

            switch (SelectedReportType)
            {
                case "Daily Sales":
                    await GenerateSalesReportAsync();
                    break;
                case "Inventory Status":
                    await GenerateInventoryReportAsync();
                    break;
                case "Credit/Outstanding":
                    await GenerateCreditReportAsync();
                    break;
                case "Low Stock":
                    await GenerateLowStockReportAsync();
                    break;
            }

            ShowSuccess($"{SelectedReportType} report generated successfully");
        }
        catch (Exception ex)
        {
            ShowError($"Failed to generate report: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task GenerateSalesReportAsync()
    {
        var sales = await _salesService.GetSalesByDateRangeAsync(StartDate, EndDate);

        SalesData = new ObservableCollection<Sale>(sales);
        TotalTransactions = sales.Count;
        TotalSales = sales.Where(s => s.Status != "Voided").Sum(s => s.NetAmount);
        TotalProfit = sales.Where(s => s.Status != "Voided").Sum(s => s.NetAmount - s.SubTotal + s.DiscountAmount);
    }

    private async Task GenerateInventoryReportAsync()
    {
        var products = await _productService.GetAllProductsAsync();

        InventoryData = new ObservableCollection<Product>(products);
        TotalProducts = products.Count;
        LowStockCount = products.Count(p => p.StockQuantity <= p.ReorderLevel);
        TotalStockValue = products.Sum(p => p.PurchasePrice * p.StockQuantity);
    }

    private async Task GenerateCreditReportAsync()
    {
        var customers = await _customerService.GetAllCustomersAsync();
        var withBalance = customers.Where(c => c.CurrentBalance > 0).ToList();

        CreditData = new ObservableCollection<CustomerListDto>(withBalance);
        TotalOutstanding = withBalance.Sum(c => c.CurrentBalance);
        CustomersWithBalance = withBalance.Count;
    }

    private async Task GenerateLowStockReportAsync()
    {
        var products = await _productService.GetLowStockProductsAsync();

        InventoryData = new ObservableCollection<Product>(products);
        LowStockCount = products.Count;
        TotalStockValue = products.Sum(p => p.PurchasePrice * p.StockQuantity);
        TotalProducts = products.Count;
    }
}
