using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using JTC.POS.Core.Interfaces;
using JTC.POS.Core.Services;
using JTC.POS.Models.Entities;

namespace JTC.POS.UI.ViewModels;

/// <summary>
/// ViewModel for Supplier Management
/// </summary>
public partial class SuppliersViewModel : ViewModelBase
{
    private readonly ISupplierService _supplierService;

    [ObservableProperty]
    private ObservableCollection<Supplier> _suppliers = new();

    [ObservableProperty]
    private Supplier? _selectedSupplier;

    [ObservableProperty]
    private Supplier? _editingSupplier;

    [ObservableProperty]
    private bool _isEditMode;

    [ObservableProperty]
    private string _searchText = string.Empty;

    public SuppliersViewModel(ISupplierService supplierService)
    {
        _supplierService = supplierService;
    }

    [RelayCommand]
    private async Task LoadSuppliersAsync()
    {
        try
        {
            IsLoading = true;
            var suppliers = await _supplierService.GetAllSuppliersAsync();
            Suppliers.Clear();
            foreach (var s in suppliers)
                Suppliers.Add(s);
        }
        catch (Exception ex)
        {
            ShowError("Failed to load suppliers: " + ex.Message);
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private void NewSupplier()
    {
        EditingSupplier = new Supplier
        {
            IsActive = true,
            Balance = 0
        };
        IsEditMode = true;
    }

    [RelayCommand]
    private void EditSupplier(Supplier? supplier)
    {
        if (supplier != null) SelectedSupplier = supplier;
        if (SelectedSupplier == null) return;

        EditingSupplier = new Supplier
        {
            SupplierId = SelectedSupplier.SupplierId,
            SupplierName = SelectedSupplier.SupplierName,
            ContactPerson = SelectedSupplier.ContactPerson,
            Phone = SelectedSupplier.Phone,
            Email = SelectedSupplier.Email,
            Address = SelectedSupplier.Address,
            City = SelectedSupplier.City,
            Balance = SelectedSupplier.Balance,
            Notes = SelectedSupplier.Notes,
            IsActive = SelectedSupplier.IsActive
        };
        IsEditMode = true;
    }

    [RelayCommand]
    private async Task SaveSupplierAsync()
    {
        if (EditingSupplier == null) return;

        if (string.IsNullOrWhiteSpace(EditingSupplier.SupplierName))
        {
            ShowError("Supplier name is required");
            return;
        }

        try
        {
            IsLoading = true;

            if (EditingSupplier.SupplierId == 0)
            {
                await _supplierService.CreateSupplierAsync(EditingSupplier);
                ShowSuccess("Supplier created successfully");
            }
            else
            {
                await _supplierService.UpdateSupplierAsync(EditingSupplier);
                ShowSuccess("Supplier updated successfully");
            }

            IsEditMode = false;
            EditingSupplier = null;
            await LoadSuppliersAsync();
        }
        catch (Exception ex)
        {
            ShowError("Failed to save supplier: " + ex.Message);
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private void CancelEdit()
    {
        EditingSupplier = null;
        IsEditMode = false;
    }

    [RelayCommand]
    private async Task DeleteSupplierAsync()
    {
        if (SelectedSupplier == null) return;

        try
        {
            IsLoading = true;
            await _supplierService.DeleteSupplierAsync(SelectedSupplier.SupplierId);
            ShowSuccess("Supplier deleted successfully");
            await LoadSuppliersAsync();
        }
        catch (Exception ex)
        {
            ShowError("Failed to delete supplier: " + ex.Message);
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
            await LoadSuppliersAsync();
            return;
        }

        try
        {
            IsLoading = true;
            // Filter locally since SearchSuppliersAsync is not in interface
            var allSuppliers = await _supplierService.GetAllSuppliersAsync();
            var filtered = allSuppliers.Where(s => 
                s.SupplierName.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                (s.Phone != null && s.Phone.Contains(SearchText)) ||
                (s.City != null && s.City.Contains(SearchText, StringComparison.OrdinalIgnoreCase)));
            
            Suppliers.Clear();
            foreach (var s in filtered)
                Suppliers.Add(s);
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
}
