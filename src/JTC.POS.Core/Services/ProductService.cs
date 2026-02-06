using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using JTC.POS.Core.Interfaces;
using JTC.POS.Data.Context;
using JTC.POS.Models.DTOs;
using JTC.POS.Models.Entities;

namespace JTC.POS.Core.Services;

/// <summary>
/// Product service implementation
/// </summary>
public class ProductService : IProductService
{
    private readonly JtcPosDbContext _context;
    private readonly ILogger<ProductService> _logger;
    private readonly IAuditService _auditService;
    private readonly IAuthService _authService;

    public ProductService(JtcPosDbContext context, ILogger<ProductService> logger, 
        IAuditService auditService, IAuthService authService)
    {
        _context = context;
        _logger = logger;
        _auditService = auditService;
        _authService = authService;
    }

    public async Task<List<ProductSearchDto>> SearchProductsAsync(string searchTerm, int limit = 20)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return new List<ProductSearchDto>();

        var term = searchTerm.ToLower().Trim();

        return await _context.Products
            .Include(p => p.Category)
            .Where(p => p.IsActive && !p.IsDiscontinued)
            .Where(p => p.SKU.ToLower().Contains(term) ||
                       p.DisplayName.ToLower().Contains(term) ||
                       (p.Barcode != null && p.Barcode.Contains(term)) ||
                       (p.SaleName != null && p.SaleName.ToLower().Contains(term)))
            .OrderBy(p => p.DisplayName)
            .Take(limit)
            .Select(p => new ProductSearchDto
            {
                ProductId = p.ProductId,
                SKU = p.SKU,
                Barcode = p.Barcode,
                DisplayName = p.DisplayName,
                RetailPrice = p.RetailPrice,
                WholesalerPrice = p.WholesalerPrice,
                SalesmanPrice = p.SalesmanPrice,
                StockQuantity = p.StockQuantity,
                CategoryName = p.Category != null ? p.Category.CategoryName : null
            })
            .ToListAsync();
    }

    public async Task<Product?> GetProductByIdAsync(int productId)
    {
        return await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Supplier)
            .FirstOrDefaultAsync(p => p.ProductId == productId);
    }

    public async Task<Product?> GetProductBySKUAsync(string sku)
    {
        return await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.SKU.ToLower() == sku.ToLower());
    }

    public async Task<Product?> GetProductByBarcodeAsync(string barcode)
    {
        return await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Barcode == barcode);
    }

    public async Task<List<Product>> GetAllProductsAsync(bool activeOnly = true)
    {
        var query = _context.Products
            .Include(p => p.Category)
            .Include(p => p.Supplier)
            .AsQueryable();

        if (activeOnly)
            query = query.Where(p => p.IsActive);

        return await query.OrderBy(p => p.DisplayName).ToListAsync();
    }

    public async Task<List<Product>> GetLowStockProductsAsync()
    {
        return await _context.Products
            .Include(p => p.Category)
            .Where(p => p.IsActive && p.StockQuantity <= p.ReorderLevel)
            .OrderBy(p => p.StockQuantity)
            .ToListAsync();
    }

    public async Task<int> CreateProductAsync(Product product)
    {
        product.CreatedAt = DateTime.Now;
        product.CreatedBy = _authService.GetCurrentSession()?.UserId;

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        await _auditService.LogAsync("ProductCreated", "JTC_Products", product.ProductId.ToString());

        _logger.LogInformation("Product created: {SKU} - {Name}", product.SKU, product.DisplayName);

        return product.ProductId;
    }

    public async Task<bool> UpdateProductAsync(Product product)
    {
        var existing = await _context.Products.FindAsync(product.ProductId);
        if (existing == null) return false;

        existing.SKU = product.SKU;
        existing.Barcode = product.Barcode;
        existing.DisplayName = product.DisplayName;
        existing.SaleName = product.SaleName;
        existing.CategoryId = product.CategoryId;
        existing.SupplierId = product.SupplierId;
        existing.PurchasePrice = product.PurchasePrice;
        existing.RetailPrice = product.RetailPrice;
        existing.WholesalerPrice = product.WholesalerPrice;
        existing.SalesmanPrice = product.SalesmanPrice;
        existing.ReorderLevel = product.ReorderLevel;
        existing.MaxStockLevel = product.MaxStockLevel;
        existing.Description = product.Description;
        existing.Specifications = product.Specifications;
        existing.ImagePath = product.ImagePath;
        existing.IsActive = product.IsActive;
        existing.IsFeatured = product.IsFeatured;
        existing.IsDiscontinued = product.IsDiscontinued;
        existing.UpdatedAt = DateTime.Now;
        existing.UpdatedBy = _authService.GetCurrentSession()?.UserId;

        await _context.SaveChangesAsync();
        await _auditService.LogAsync("ProductUpdated", "JTC_Products", product.ProductId.ToString());

        return true;
    }

    public async Task<bool> DeleteProductAsync(int productId)
    {
        var product = await _context.Products.FindAsync(productId);
        if (product == null) return false;

        // Soft delete
        product.IsActive = false;
        product.IsDiscontinued = true;
        product.UpdatedAt = DateTime.Now;
        product.UpdatedBy = _authService.GetCurrentSession()?.UserId;

        await _context.SaveChangesAsync();
        await _auditService.LogAsync("ProductDeleted", "JTC_Products", productId.ToString());

        return true;
    }

    public async Task<bool> AdjustStockAsync(int productId, int quantityChange, string reason, int userId)
    {
        var product = await _context.Products.FindAsync(productId);
        if (product == null) return false;

        var movement = new StockMovement
        {
            ProductId = productId,
            MovementDate = DateTime.Now,
            MovementType = quantityChange > 0 ? "Adjustment-In" : "Adjustment-Out",
            QuantityBefore = product.StockQuantity,
            QuantityChange = quantityChange,
            QuantityAfter = product.StockQuantity + quantityChange,
            Notes = reason,
            CreatedBy = userId,
            CreatedAt = DateTime.Now
        };

        product.StockQuantity += quantityChange;
        product.UpdatedAt = DateTime.Now;
        product.UpdatedBy = userId;

        _context.StockMovements.Add(movement);
        await _context.SaveChangesAsync();

        await _auditService.LogAsync("StockAdjusted", "JTC_Products", productId.ToString(),
            null, $"Qty: {quantityChange}, Reason: {reason}");

        _logger.LogInformation("Stock adjusted for {ProductId}: {Change} units, Reason: {Reason}",
            productId, quantityChange, reason);

        return true;
    }
}
