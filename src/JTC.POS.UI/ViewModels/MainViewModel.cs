using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using JTC.POS.Core.Interfaces;
using JTC.POS.Models.DTOs;

namespace JTC.POS.UI.ViewModels;

/// <summary>
/// Main window ViewModel with navigation
/// </summary>
public partial class MainViewModel : ViewModelBase
{
    private readonly IAuthService _authService;

    [ObservableProperty]
    private string _currentViewName = "Dashboard";

    [ObservableProperty]
    private object? _currentView;

    [ObservableProperty]
    private bool _isDrawerOpen = true;

    [ObservableProperty]
    private string _userName = string.Empty;

    [ObservableProperty]
    private string _userRole = string.Empty;

    [ObservableProperty]
    private DateTime _currentDateTime = DateTime.Now;

    public MainViewModel(IAuthService authService)
    {
        _authService = authService;

        var session = _authService.GetCurrentSession();
        if (session != null)
        {
            UserName = session.FullName;
            UserRole = session.RoleName;
        }

        // Start timer for clock update
        StartClockTimer();
    }

    private void StartClockTimer()
    {
        var timer = new System.Windows.Threading.DispatcherTimer();
        timer.Interval = TimeSpan.FromSeconds(1);
        timer.Tick += (s, e) => CurrentDateTime = DateTime.Now;
        timer.Start();
    }

    [RelayCommand]
    private void ToggleDrawer()
    {
        IsDrawerOpen = !IsDrawerOpen;
    }

    [RelayCommand]
    private void NavigateTo(string viewName)
    {
        CurrentViewName = viewName;
        // View switching is handled in XAML via ContentControl and DataTriggers
    }

    [RelayCommand]
    private async Task LogoutAsync()
    {
        await _authService.LogoutAsync();

        // Open login window
        var loginWindow = new Views.LoginView();
        loginWindow.Show();

        // Close main window
        System.Windows.Application.Current.Windows
            .OfType<Views.MainWindow>()
            .FirstOrDefault()?.Close();
    }
}

/// <summary>
/// Dashboard ViewModel
/// </summary>
public partial class DashboardViewModel : ViewModelBase
{
    private readonly IDashboardService _dashboardService;

    [ObservableProperty]
    private decimal _todaySales;

    [ObservableProperty]
    private int _todaySalesCount;

    [ObservableProperty]
    private decimal _todayProfit;

    [ObservableProperty]
    private int _lowStockCount;

    [ObservableProperty]
    private int _pendingRepairs;

    [ObservableProperty]
    private decimal _totalReceivables;

    [ObservableProperty]
    private ObservableCollection<RecentSaleDto> _recentSales = new();

    [ObservableProperty]
    private ObservableCollection<LowStockItemDto> _lowStockItems = new();

    public DashboardViewModel(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [RelayCommand]
    public async Task LoadDataAsync()
    {
        IsLoading = true;

        try
        {
            var summary = await _dashboardService.GetDashboardSummaryAsync();

            TodaySales = summary.TodaySales;
            TodaySalesCount = summary.TodaySalesCount;
            TodayProfit = summary.TodayProfit;
            LowStockCount = summary.LowStockCount;
            PendingRepairs = summary.PendingRepairs;
            TotalReceivables = summary.TotalReceivables;

            RecentSales.Clear();
            foreach (var sale in summary.RecentSales)
                RecentSales.Add(sale);

            LowStockItems.Clear();
            foreach (var item in summary.LowStockItems)
                LowStockItems.Add(item);
        }
        catch (Exception ex)
        {
            ShowError("Failed to load dashboard: " + ex.Message);
        }
        finally
        {
            IsLoading = false;
        }
    }
}

/// <summary>
/// Products ViewModel stub
/// </summary>
public partial class ProductsViewModel : ViewModelBase
{
    private readonly IProductService _productService;

    [ObservableProperty]
    private ObservableCollection<JTC.POS.Models.Entities.Product> _products = new();

    [ObservableProperty]
    private string _searchText = string.Empty;

    public ProductsViewModel(IProductService productService)
    {
        _productService = productService;
    }

    [RelayCommand]
    public async Task LoadProductsAsync()
    {
        IsLoading = true;
        try
        {
            var products = await _productService.GetAllProductsAsync();
            Products.Clear();
            foreach (var p in products)
                Products.Add(p);
        }
        finally
        {
            IsLoading = false;
        }
    }
}

/// <summary>
/// Customers ViewModel stub
/// </summary>
public partial class CustomersViewModel : ViewModelBase
{
    private readonly ICustomerService _customerService;

    [ObservableProperty]
    private ObservableCollection<CustomerListDto> _customers = new();

    public CustomersViewModel(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    [RelayCommand]
    public async Task LoadCustomersAsync()
    {
        IsLoading = true;
        try
        {
            var customers = await _customerService.GetAllCustomersAsync();
            Customers.Clear();
            foreach (var c in customers)
                Customers.Add(c);
        }
        finally
        {
            IsLoading = false;
        }
    }
}

/// <summary>
/// Inventory ViewModel stub
/// </summary>
public partial class InventoryViewModel : ViewModelBase
{
    public InventoryViewModel() { }
}

/// <summary>
/// Reports ViewModel stub
/// </summary>
public partial class ReportsViewModel : ViewModelBase
{
    public ReportsViewModel() { }
}

/// <summary>
/// Settings ViewModel stub
/// </summary>
public partial class SettingsViewModel : ViewModelBase
{
    private readonly ISettingsService _settingsService;

    public SettingsViewModel(ISettingsService settingsService)
    {
        _settingsService = settingsService;
    }
}
