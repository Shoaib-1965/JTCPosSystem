using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using JTC.POS.Core.Interfaces;
using JTC.POS.Data.Context;
using JTC.POS.Models.Entities;

namespace JTC.POS.Core.Services;

/// <summary>
/// Supplier management service implementation
/// </summary>
public class SupplierService : ISupplierService
{
    private readonly JtcPosDbContext _context;
    private readonly ILogger<SupplierService> _logger;

    public SupplierService(JtcPosDbContext context, ILogger<SupplierService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<Supplier>> GetAllSuppliersAsync(bool activeOnly = true)
    {
        var query = _context.Suppliers.AsQueryable();
        if (activeOnly)
            query = query.Where(s => s.IsActive);
        
        return await query.OrderBy(s => s.SupplierName).ToListAsync();
    }

    public async Task<Supplier?> GetSupplierByIdAsync(int supplierId)
    {
        return await _context.Suppliers.FindAsync(supplierId);
    }

    public async Task<int> CreateSupplierAsync(Supplier supplier)
    {
        supplier.CreatedAt = DateTime.Now;
        _context.Suppliers.Add(supplier);
        await _context.SaveChangesAsync();
        
        _logger.LogInformation("Created supplier: {SupplierName} (ID: {SupplierId})", 
            supplier.SupplierName, supplier.SupplierId);
        
        return supplier.SupplierId;
    }

    public async Task<bool> UpdateSupplierAsync(Supplier supplier)
    {
        var existing = await _context.Suppliers.FindAsync(supplier.SupplierId);
        if (existing == null)
            return false;

        existing.SupplierName = supplier.SupplierName;
        existing.ContactPerson = supplier.ContactPerson;
        existing.Phone = supplier.Phone;
        existing.Email = supplier.Email;
        existing.Address = supplier.Address;
        existing.City = supplier.City;
        existing.Notes = supplier.Notes;
        existing.IsActive = supplier.IsActive;
        existing.UpdatedAt = DateTime.Now;

        await _context.SaveChangesAsync();
        
        _logger.LogInformation("Updated supplier: {SupplierName} (ID: {SupplierId})", 
            supplier.SupplierName, supplier.SupplierId);
        
        return true;
    }

    public async Task<bool> DeleteSupplierAsync(int supplierId)
    {
        var supplier = await _context.Suppliers.FindAsync(supplierId);
        if (supplier == null)
            return false;

        // Soft delete
        supplier.IsActive = false;
        supplier.UpdatedAt = DateTime.Now;
        await _context.SaveChangesAsync();
        
        _logger.LogInformation("Deleted supplier: {SupplierName} (ID: {SupplierId})", 
            supplier.SupplierName, supplierId);
        
        return true;
    }

    // Additional methods not in interface (for ViewModel use)
    public async Task<IEnumerable<Supplier>> SearchSuppliersAsync(string searchTerm)
    {
        return await _context.Suppliers
            .Where(s => s.IsActive && 
                (s.SupplierName.Contains(searchTerm) || 
                 (s.Phone != null && s.Phone.Contains(searchTerm)) ||
                 (s.City != null && s.City.Contains(searchTerm))))
            .OrderBy(s => s.SupplierName)
            .Take(20)
            .ToListAsync();
    }
}
