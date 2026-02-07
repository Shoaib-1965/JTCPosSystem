using System;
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
/// Customers ViewModel - Customer management and credit tracking
/// </summary>
public partial class CustomersViewModel : ViewModelBase
{
    private readonly ICustomerService _customerService;

    [ObservableProperty]
    private ObservableCollection<CustomerListDto> _customers = new();

    [ObservableProperty]
    private CustomerListDto? _selectedCustomer;

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private bool _showOnlyWithBalance;

    [ObservableProperty]
    private bool _isEditMode;

    [ObservableProperty]
    private Customer _editingCustomer = new();

    [ObservableProperty]
    private decimal _paymentAmount;

    public CustomersViewModel(ICustomerService customerService)
    {
        _customerService = customerService;
        _ = LoadCustomersAsync();
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        await LoadCustomersAsync();
    }

    private async Task LoadCustomersAsync()
    {
        try
        {
            IsLoading = true;
            ClearMessages();

            var customers = await _customerService.GetAllCustomersAsync();

            // Apply filters
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                var term = SearchText.ToLower();
                customers = customers.Where(c =>
                    c.CustomerName.ToLower().Contains(term) ||
                    (c.Phone != null && c.Phone.Contains(term))
                ).ToList();
            }

            if (ShowOnlyWithBalance)
            {
                customers = customers.Where(c => c.CurrentBalance > 0).ToList();
            }

            Customers = new ObservableCollection<CustomerListDto>(customers);
        }
        catch (Exception ex)
        {
            ShowError($"Failed to load customers: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private void NewCustomer()
    {
        EditingCustomer = new Customer
        {
            IsActive = true,
            CreditLimit = 0,
            CurrentBalance = 0
        };
        IsEditMode = true;
    }

    [RelayCommand]
    private async Task EditCustomerAsync(CustomerListDto? customer)
    {
        if (customer != null) SelectedCustomer = customer;
        if (SelectedCustomer == null) return;

        try
        {
            IsLoading = true;
            var fullCustomer = await _customerService.GetCustomerByIdAsync(SelectedCustomer.CustomerId);
            
            if (fullCustomer != null)
            {
                EditingCustomer = new Customer
                {
                    CustomerId = fullCustomer.CustomerId,
                    CustomerName = fullCustomer.CustomerName,
                    Phone = fullCustomer.Phone,
                    Email = fullCustomer.Email,
                    Address = fullCustomer.Address,
                    City = fullCustomer.City,
                    PriceTierId = fullCustomer.PriceTierId,
                    CreditLimit = fullCustomer.CreditLimit,
                    CurrentBalance = fullCustomer.CurrentBalance,
                    Notes = fullCustomer.Notes,
                    IsActive = fullCustomer.IsActive
                };
                IsEditMode = true;
            }
            else
            {
                ShowError("Failed to load customer details");
            }
        }
        catch (Exception ex)
        {
            ShowError($"Error loading customer: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task SaveCustomerAsync()
    {
        try
        {
            IsLoading = true;

            if (string.IsNullOrWhiteSpace(EditingCustomer.CustomerName))
            {
                ShowError("Customer name is required");
                return;
            }

            if (EditingCustomer.CustomerId == 0)
            {
                await _customerService.CreateCustomerAsync(EditingCustomer);
                ShowSuccess("Customer created successfully");
            }
            else
            {
                await _customerService.UpdateCustomerAsync(EditingCustomer);
                ShowSuccess("Customer updated successfully");
            }

            IsEditMode = false;
            await LoadCustomersAsync();
        }
        catch (Exception ex)
        {
            ShowError($"Failed to save customer: {ex.Message}");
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
        EditingCustomer = new Customer();
    }

    [RelayCommand]
    private async Task ReceivePaymentAsync()
    {
        if (SelectedCustomer == null || PaymentAmount <= 0) return;

        try
        {
            IsLoading = true;
            await _customerService.UpdateBalanceAsync(
                SelectedCustomer.CustomerId,
                -PaymentAmount, // Negative to reduce balance
                "Payment",
                "Payment received"
            );
            PaymentAmount = 0;
            await LoadCustomersAsync();
            ShowSuccess("Payment recorded successfully");
        }
        catch (Exception ex)
        {
            ShowError($"Failed to record payment: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private void ViewLedger(CustomerListDto? customer)
    {
        if (customer == null) return;
        ShowSuccess($"Ledger for {customer.CustomerName} coming soon!");
    }

    partial void OnSearchTextChanged(string value)
    {
        _ = LoadCustomersAsync();
    }

    partial void OnShowOnlyWithBalanceChanged(bool value)
    {
        _ = LoadCustomersAsync();
    }
}
