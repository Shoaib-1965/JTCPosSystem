using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using JTC.POS.Core.Interfaces;
using JTC.POS.Models.Entities;
using JTC.POS.Models.DTOs;

namespace JTC.POS.UI.ViewModels;

/// <summary>
/// ViewModel for Repair Management (Repair Lab)
/// </summary>
public partial class RepairsViewModel : ViewModelBase
{
    private readonly IRepairService _repairService;
    private readonly ICustomerService _customerService;

    [ObservableProperty]
    private ObservableCollection<Repair> _repairs = new();

    [ObservableProperty]
    private ObservableCollection<CustomerListDto> _customers = new();

    [ObservableProperty]
    private Repair? _selectedRepair;

    [ObservableProperty]
    private Repair? _editingRepair;

    [ObservableProperty]
    private bool _isEditMode;

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private string _selectedStatusFilter = "All";

    public ObservableCollection<string> StatusOptions { get; } = new()
    {
        "All", "Received", "Diagnosed", "In Progress", "Waiting for Parts", "Completed", "Delivered"
    };

    public RepairsViewModel(IRepairService repairService, ICustomerService customerService)
    {
        _repairService = repairService;
        _customerService = customerService;
    }

    [RelayCommand]
    private async Task LoadRepairsAsync()
    {
        try
        {
            IsLoading = true;
            
            List<Repair> repairs;
            if (SelectedStatusFilter == "All")
            {
                repairs = await _repairService.GetPendingRepairsAsync();
            }
            else
            {
                repairs = await _repairService.GetRepairsByStatusAsync(SelectedStatusFilter);
            }
            
            Repairs.Clear();
            foreach (var r in repairs)
                Repairs.Add(r);
        }
        catch (Exception ex)
        {
            ShowError("Failed to load repairs: " + ex.Message);
        }
        finally
        {
            IsLoading = false;
        }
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

    [RelayCommand]
    private void NewRepair()
    {
        EditingRepair = new Repair
        {
            Status = "Received",
            ReceivedDate = DateTime.Now,
            DeviceType = "",
            ProblemDescription = ""
        };
        IsEditMode = true;
    }

    [RelayCommand]
    private async Task EditRepairAsync(Repair? repair)
    {
        if (repair != null) SelectedRepair = repair;
        if (SelectedRepair == null) return;

        try
        {
            IsLoading = true;
            EditingRepair = await _repairService.GetRepairByIdAsync(SelectedRepair.RepairId);
            if (EditingRepair != null)
                IsEditMode = true;
        }
        catch (Exception ex)
        {
            ShowError("Failed to load repair details: " + ex.Message);
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task SaveRepairAsync()
    {
        if (EditingRepair == null) return;

        if (string.IsNullOrWhiteSpace(EditingRepair.DeviceType))
        {
            ShowError("Device type is required");
            return;
        }

        if (string.IsNullOrWhiteSpace(EditingRepair.ProblemDescription))
        {
            ShowError("Problem description is required");
            return;
        }

        try
        {
            IsLoading = true;

            if (EditingRepair.RepairId == 0)
            {
                await _repairService.CreateRepairAsync(EditingRepair);
                ShowSuccess("Repair job created successfully");
            }
            else
            {
                await _repairService.UpdateRepairAsync(EditingRepair);
                ShowSuccess("Repair job updated successfully");
            }

            IsEditMode = false;
            EditingRepair = null;
            await LoadRepairsAsync();
        }
        catch (Exception ex)
        {
            ShowError("Failed to save repair: " + ex.Message);
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private void CancelEdit()
    {
        EditingRepair = null;
        IsEditMode = false;
    }

    [RelayCommand]
    private async Task UpdateStatusAsync(string newStatus)
    {
        if (SelectedRepair == null) return;

        try
        {
            IsLoading = true;
            await _repairService.UpdateRepairStatusAsync(SelectedRepair.RepairId, newStatus, 1); // TODO: Use actual user ID
            ShowSuccess($"Status updated to '{newStatus}'");
            await LoadRepairsAsync();
        }
        catch (Exception ex)
        {
            ShowError("Failed to update status: " + ex.Message);
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task SearchAsync()
    {
        if (string.IsNullOrWhiteSpace(SearchText))
        {
            await LoadRepairsAsync();
            return;
        }

        try
        {
            IsLoading = true;
            // Filter locally since search is not in interface
            var allRepairs = await _repairService.GetPendingRepairsAsync();
            var filtered = allRepairs.Where(r =>
                r.RepairCode.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                r.CustomerName.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                (r.DeviceModel != null && r.DeviceModel.Contains(SearchText, StringComparison.OrdinalIgnoreCase)));
            
            Repairs.Clear();
            foreach (var r in filtered)
                Repairs.Add(r);
        }
        catch (Exception ex)
        {
            ShowError("Search failed: " + ex.Message);
        }
        finally
        {
            IsLoading = false;
        }
    }

    partial void OnSelectedStatusFilterChanged(string value)
    {
        _ = LoadRepairsAsync();
    }
}
