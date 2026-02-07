using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using JTC.POS.Core.Interfaces;

namespace JTC.POS.UI.ViewModels;

/// <summary>
/// Settings ViewModel - Application configuration management
/// </summary>
public partial class SettingsViewModel : ViewModelBase
{
    private readonly ISettingsService _settingsService;

    [ObservableProperty]
    private string _shopName = string.Empty;

    [ObservableProperty]
    private string _shopNameUrdu = string.Empty;

    [ObservableProperty]
    private string _phone1 = string.Empty;

    [ObservableProperty]
    private string _phone2 = string.Empty;

    [ObservableProperty]
    private string _address = string.Empty;

    [ObservableProperty]
    private decimal _taxPercent;

    [ObservableProperty]
    private bool _lowStockWarning = true;

    [ObservableProperty]
    private bool _printReceiptOnSale = true;

    [ObservableProperty]
    private bool _allowNegativeStock;

    [ObservableProperty]
    private int _sessionTimeoutMinutes = 30;

    public SettingsViewModel(ISettingsService settingsService)
    {
        _settingsService = settingsService;
        _ = LoadSettingsAsync();
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        await LoadSettingsAsync();
    }

    private async Task LoadSettingsAsync()
    {
        try
        {
            IsLoading = true;
            ClearMessages();

            // Load individual settings with defaults
            ShopName = await _settingsService.GetSettingAsync("ShopName") ?? "JUNAID TELECOM";
            ShopNameUrdu = await _settingsService.GetSettingAsync("ShopNameUrdu") ?? "جوناید ٹیلی کام";
            Phone1 = await _settingsService.GetSettingAsync("Phone1") ?? "03457701965";
            Phone2 = await _settingsService.GetSettingAsync("Phone2") ?? "03488651965";
            Address = await _settingsService.GetSettingAsync("Address") ?? "";
            
            var taxStr = await _settingsService.GetSettingAsync("TaxPercent");
            TaxPercent = decimal.TryParse(taxStr, out var tax) ? tax : 0m;
            
            var lowStock = await _settingsService.GetSettingAsync("LowStockWarning");
            LowStockWarning = lowStock == "1" || lowStock?.ToLower() == "true";
            
            var printReceipt = await _settingsService.GetSettingAsync("PrintReceiptOnSale");
            PrintReceiptOnSale = printReceipt == "1" || printReceipt?.ToLower() == "true";
            
            var negStock = await _settingsService.GetSettingAsync("AllowNegativeStock");
            AllowNegativeStock = negStock == "1" || negStock?.ToLower() == "true";
            
            var timeout = await _settingsService.GetSettingAsync("SessionTimeoutMinutes");
            SessionTimeoutMinutes = int.TryParse(timeout, out var mins) ? mins : 30;
        }
        catch (Exception ex)
        {
            ShowError($"Failed to load settings: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task SaveSettingsAsync()
    {
        try
        {
            IsLoading = true;

            await _settingsService.SetSettingAsync("ShopName", ShopName);
            await _settingsService.SetSettingAsync("ShopNameUrdu", ShopNameUrdu);
            await _settingsService.SetSettingAsync("Phone1", Phone1);
            await _settingsService.SetSettingAsync("Phone2", Phone2);
            await _settingsService.SetSettingAsync("Address", Address);
            await _settingsService.SetSettingAsync("TaxPercent", TaxPercent.ToString());
            await _settingsService.SetSettingAsync("LowStockWarning", LowStockWarning ? "1" : "0");
            await _settingsService.SetSettingAsync("PrintReceiptOnSale", PrintReceiptOnSale ? "1" : "0");
            await _settingsService.SetSettingAsync("AllowNegativeStock", AllowNegativeStock ? "1" : "0");
            await _settingsService.SetSettingAsync("SessionTimeoutMinutes", SessionTimeoutMinutes.ToString());

            ShowSuccess("Settings saved successfully");
        }
        catch (Exception ex)
        {
            ShowError($"Failed to save settings: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }
}
