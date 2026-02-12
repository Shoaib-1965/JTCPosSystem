using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using JTC.POS.Core.Interfaces;
using JTC.POS.Data.Context;
using JTC.POS.Models.Entities;

namespace JTC.POS.Core.Services;

/// <summary>
/// Purchase service implementation for purchase order management
/// </summary>
public class PurchaseService : IPurchaseService
{
    private readonly JtcPosDbContext _context;
    private readonly ILogger<PurchaseService> _logger;

    public PurchaseService(JtcPosDbContext context, ILogger<PurchaseService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<string> GeneratePurchaseCodeAsync()
    {
        var today = DateTime.Today;
        var todayCount = await _context.Purchases
            .CountAsync(p => p.PurchaseDate.Date == today);

        return $"PUR#{today:yyyyMMdd}-{(todayCount + 1):D4}";
    }

    public async Task<int> CreatePurchaseAsync(Purchase purchase)
    {
        purchase.PurchaseCode = await GeneratePurchaseCodeAsync();
        purchase.PurchaseDate = DateTime.Now;
        purchase.Status = "Pending";
        purchase.CreatedAt = DateTime.Now;

        // Calculate totals from items
        purchase.SubTotal = purchase.PurchaseItems.Sum(i => i.LineTotal);
        purchase.NetAmount = purchase.SubTotal - purchase.DiscountAmount + purchase.TaxAmount;

        _context.Purchases.Add(purchase);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Created purchase order: {PurchaseCode} from {Supplier}",
            purchase.PurchaseCode, purchase.SupplierName);

        return purchase.PurchaseId;
    }

    public async Task<bool> UpdatePurchaseAsync(Purchase purchase)
    {
        var existing = await _context.Purchases
            .Include(p => p.PurchaseItems)
            .FirstOrDefaultAsync(p => p.PurchaseId == purchase.PurchaseId);

        if (existing == null || existing.Status == "Received")
            return false;

        existing.SupplierId = purchase.SupplierId;
        existing.SupplierName = purchase.SupplierName;
        existing.DiscountAmount = purchase.DiscountAmount;
        existing.TaxAmount = purchase.TaxAmount;
        existing.PaidAmount = purchase.PaidAmount;
        existing.Notes = purchase.Notes;
        existing.UpdatedAt = DateTime.Now;
        existing.UpdatedBy = purchase.UpdatedBy;

        // Replace items
        _context.RemoveRange(existing.PurchaseItems);
        foreach (var item in purchase.PurchaseItems)
        {
            item.PurchaseId = existing.PurchaseId;
            _context.Add(item);
        }

        existing.SubTotal = purchase.PurchaseItems.Sum(i => i.LineTotal);
        existing.NetAmount = existing.SubTotal - existing.DiscountAmount + existing.TaxAmount;

        await _context.SaveChangesAsync();
        _logger.LogInformation("Updated purchase order: {PurchaseCode}", existing.PurchaseCode);
        return true;
    }

    public async Task<Purchase?> GetPurchaseByIdAsync(int purchaseId)
    {
        return await _context.Purchases
            .Include(p => p.Supplier)
            .Include(p => p.PurchaseItems)
            .FirstOrDefaultAsync(p => p.PurchaseId == purchaseId);
    }

    public async Task<List<Purchase>> GetAllPurchasesAsync(DateTime? fromDate = null, DateTime? toDate = null)
    {
        var query = _context.Purchases
            .Include(p => p.Supplier)
            .AsQueryable();

        if (fromDate.HasValue)
            query = query.Where(p => p.PurchaseDate >= fromDate.Value);
        if (toDate.HasValue)
            query = query.Where(p => p.PurchaseDate <= toDate.Value.AddDays(1));

        return await query
            .OrderByDescending(p => p.PurchaseDate)
            .ToListAsync();
    }

    public async Task<List<Purchase>> GetPurchasesBySupplierAsync(int supplierId)
    {
        return await _context.Purchases
            .Include(p => p.PurchaseItems)
            .Where(p => p.SupplierId == supplierId)
            .OrderByDescending(p => p.PurchaseDate)
            .ToListAsync();
    }

    public async Task<bool> ReceiveStockAsync(int purchaseId, int userId)
    {
        var purchase = await _context.Purchases
            .Include(p => p.PurchaseItems)
            .FirstOrDefaultAsync(p => p.PurchaseId == purchaseId);

        if (purchase == null || purchase.Status == "Received")
            return false;

        foreach (var item in purchase.PurchaseItems)
        {
            if (item.ProductId.HasValue)
            {
                var product = await _context.Products.FindAsync(item.ProductId.Value);
                if (product != null)
                {
                    var qtyBefore = product.StockQuantity;
                    product.StockQuantity += item.Quantity;
                    item.ReceivedQuantity = item.Quantity;

                    // Log stock movement
                    _context.StockMovements.Add(new StockMovement
                    {
                        ProductId = product.ProductId,
                        MovementType = "Purchase",
                        ReferenceType = "Purchase",
                        ReferenceId = purchase.PurchaseId,
                        QuantityBefore = qtyBefore,
                        QuantityChange = item.Quantity,
                        QuantityAfter = product.StockQuantity,
                        Notes = $"Purchase {purchase.PurchaseCode}",
                        CreatedBy = userId
                    });
                }
            }
        }

        purchase.Status = "Received";
        purchase.UpdatedAt = DateTime.Now;
        purchase.UpdatedBy = userId;

        await _context.SaveChangesAsync();
        _logger.LogInformation("Stock received for purchase: {PurchaseCode}", purchase.PurchaseCode);
        return true;
    }

    public async Task<bool> DeletePurchaseAsync(int purchaseId)
    {
        var purchase = await _context.Purchases
            .Include(p => p.PurchaseItems)
            .FirstOrDefaultAsync(p => p.PurchaseId == purchaseId);

        if (purchase == null || purchase.Status == "Received")
            return false;

        _context.RemoveRange(purchase.PurchaseItems);
        _context.Purchases.Remove(purchase);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Deleted purchase order: {PurchaseCode}", purchase.PurchaseCode);
        return true;
    }
}
