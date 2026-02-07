using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using JTC.POS.Core.Interfaces;

namespace JTC.POS.UI.ViewModels;

/// <summary>
/// Reports ViewModel - Report generation and viewing
/// </summary>
public partial class ReportsViewModel : ViewModelBase
{
    private readonly IDashboardService _dashboardService;

    [ObservableProperty]
    private DateTime _startDate = DateTime.Today.AddDays(-30);

    [ObservableProperty]
    private DateTime _endDate = DateTime.Today;

    [ObservableProperty]
    private string _selectedReportType = "DailySales";

    [ObservableProperty]
    private decimal _totalSales;

    [ObservableProperty]
    private int _totalTransactions;

    public ReportsViewModel(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [RelayCommand]
    private async Task GenerateReportAsync()
    {
        try
        {
            IsLoading = true;
            // TODO: Implement report generation
            var summary = await _dashboardService.GetDashboardSummaryAsync();
            TotalSales = summary.TodaySales;
            TotalTransactions = summary.TodaySalesCount;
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
}
