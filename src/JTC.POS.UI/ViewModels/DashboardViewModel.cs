using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using JTC.POS.Core.Interfaces;
using JTC.POS.Models.DTOs;

namespace JTC.POS.UI.ViewModels;

/// <summary>
/// Dashboard ViewModel - Displays summary data and charts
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

    [ObservableProperty]
    private ObservableCollection<DailySalesDto> _weeklySales = new();

    public DashboardViewModel(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
        _ = LoadDashboardDataAsync();
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        await LoadDashboardDataAsync();
    }

    private async Task LoadDashboardDataAsync()
    {
        try
        {
            IsLoading = true;
            ClearMessages();

            var summary = await _dashboardService.GetDashboardSummaryAsync();

            TodaySales = summary.TodaySales;
            TodaySalesCount = summary.TodaySalesCount;
            TodayProfit = summary.TodayProfit;
            LowStockCount = summary.LowStockCount;
            PendingRepairs = summary.PendingRepairs;
            TotalReceivables = summary.TotalReceivables;

            RecentSales = new ObservableCollection<RecentSaleDto>(summary.RecentSales);
            LowStockItems = new ObservableCollection<LowStockItemDto>(summary.LowStockItems);
            WeeklySales = new ObservableCollection<DailySalesDto>(summary.WeeklySales);
        }
        catch (Exception ex)
        {
            ShowError($"Failed to load dashboard: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }
}
