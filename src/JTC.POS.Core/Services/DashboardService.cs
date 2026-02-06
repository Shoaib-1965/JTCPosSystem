using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using JTC.POS.Core.Interfaces;
using JTC.POS.Data.Context;
using JTC.POS.Models.DTOs;
using JTC.POS.Models.Entities;

namespace JTC.POS.Core.Services;

/// <summary>
/// Dashboard service for summary data
/// </summary>
public class DashboardService : IDashboardService
{
    private readonly JtcPosDbContext _context;
    private readonly ILogger<DashboardService> _logger;

    public DashboardService(JtcPosDbContext context, ILogger<DashboardService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<DashboardSummaryDto> GetDashboardSummaryAsync()
    {
        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);
        var weekAgo = today.AddDays(-7);

        var summary = new DashboardSummaryDto();

        // Today's sales
        var todaySales = await _context.Sales
            .Where(s => s.SaleDate >= today && s.SaleDate < tomorrow && s.Status == "Completed")
            .ToListAsync();

        summary.TodaySales = todaySales.Sum(s => s.NetAmount);
        summary.TodaySalesCount = todaySales.Count;

        // Calculate profit (NetAmount - cost of goods)
        var todaySaleIds = todaySales.Select(s => s.SaleId).ToList();
        var todayItems = await _context.SaleItems
            .Include(si => si.Product)
            .Where(si => todaySaleIds.Contains(si.SaleId))
            .ToListAsync();

        var costOfGoods = todayItems
            .Where(si => si.Product != null)
            .Sum(si => si.Product!.PurchasePrice * si.Quantity);

        summary.TodayProfit = summary.TodaySales - costOfGoods;

        // Low stock count
        summary.LowStockCount = await _context.Products
            .Where(p => p.IsActive && p.StockQuantity <= p.ReorderLevel)
            .CountAsync();

        // Pending repairs
        summary.PendingRepairs = await _context.Repairs
            .Where(r => r.Status != "Completed" && r.Status != "Delivered")
            .CountAsync();

        // Total receivables
        summary.TotalReceivables = await _context.Customers
            .Where(c => c.IsActive && c.CurrentBalance > 0)
            .SumAsync(c => c.CurrentBalance);

        // Recent sales
        summary.RecentSales = await GetRecentSalesAsync(10);

        // Low stock items
        summary.LowStockItems = await GetLowStockItemsAsync(10);

        // Weekly sales for chart
        summary.WeeklySales = await _context.Sales
            .Where(s => s.SaleDate >= weekAgo && s.Status == "Completed")
            .GroupBy(s => s.SaleDate.Date)
            .Select(g => new DailySalesDto
            {
                Date = g.Key,
                TotalSales = g.Sum(s => s.NetAmount),
                SalesCount = g.Count()
            })
            .OrderBy(d => d.Date)
            .ToListAsync();

        return summary;
    }

    public async Task<decimal> GetTodayTotalSalesAsync()
    {
        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);

        return await _context.Sales
            .Where(s => s.SaleDate >= today && s.SaleDate < tomorrow && s.Status == "Completed")
            .SumAsync(s => s.NetAmount);
    }

    public async Task<int> GetTodaySalesCountAsync()
    {
        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);

        return await _context.Sales
            .Where(s => s.SaleDate >= today && s.SaleDate < tomorrow && s.Status == "Completed")
            .CountAsync();
    }

    public async Task<List<RecentSaleDto>> GetRecentSalesAsync(int count = 10)
    {
        return await _context.Sales
            .Where(s => s.Status == "Completed")
            .OrderByDescending(s => s.SaleDate)
            .Take(count)
            .Select(s => new RecentSaleDto
            {
                SaleId = s.SaleId,
                SaleCode = s.SaleCode,
                SaleDate = s.SaleDate,
                CustomerName = s.CustomerName,
                NetAmount = s.NetAmount,
                PaymentMethod = s.PaymentMethod
            })
            .ToListAsync();
    }

    public async Task<List<LowStockItemDto>> GetLowStockItemsAsync(int count = 10)
    {
        return await _context.Products
            .Where(p => p.IsActive && p.StockQuantity <= p.ReorderLevel)
            .OrderBy(p => p.StockQuantity)
            .Take(count)
            .Select(p => new LowStockItemDto
            {
                ProductId = p.ProductId,
                SKU = p.SKU,
                DisplayName = p.DisplayName,
                StockQuantity = p.StockQuantity,
                ReorderLevel = p.ReorderLevel
            })
            .ToListAsync();
    }
}

/// <summary>
/// Audit logging service
/// </summary>
public class AuditService : IAuditService
{
    private readonly JtcPosDbContext _context;
    private readonly IAuthService _authService;

    public AuditService(JtcPosDbContext context, IAuthService authService)
    {
        _context = context;
        _authService = authService;
    }

    public async Task LogAsync(string action, string? tableName = null, string? recordId = null,
        string? oldValues = null, string? newValues = null)
    {
        var session = _authService.GetCurrentSession();

        var log = new AuditLog
        {
            UserId = session?.UserId,
            Username = session?.Username,
            Action = action,
            TableName = tableName,
            RecordId = recordId,
            OldValues = oldValues,
            NewValues = newValues,
            MachineName = Environment.MachineName,
            CreatedAt = DateTime.Now
        };

        _context.AuditLogs.Add(log);
        await _context.SaveChangesAsync();
    }
}

/// <summary>
/// Settings service for application configuration
/// </summary>
public class SettingsService : ISettingsService
{
    private readonly JtcPosDbContext _context;
    private readonly ILogger<SettingsService> _logger;
    private Dictionary<string, string>? _cache;

    public SettingsService(JtcPosDbContext context, ILogger<SettingsService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<string?> GetSettingAsync(string key)
    {
        var setting = await _context.Settings.FirstOrDefaultAsync(s => s.SettingKey == key);
        return setting?.SettingValue;
    }

    public async Task<T?> GetSettingAsync<T>(string key)
    {
        var value = await GetSettingAsync(key);
        if (value == null) return default;

        try
        {
            if (typeof(T) == typeof(bool))
                return (T)(object)(value == "1" || value.ToLower() == "true");
            
            if (typeof(T) == typeof(int))
                return (T)(object)int.Parse(value);
            
            if (typeof(T) == typeof(decimal))
                return (T)(object)decimal.Parse(value);

            return (T)(object)value;
        }
        catch
        {
            return default;
        }
    }

    public async Task<bool> SetSettingAsync(string key, string value)
    {
        var setting = await _context.Settings.FirstOrDefaultAsync(s => s.SettingKey == key);
        
        if (setting == null)
        {
            setting = new Setting
            {
                SettingKey = key,
                SettingValue = value,
                CreatedAt = DateTime.Now
            };
            _context.Settings.Add(setting);
        }
        else
        {
            setting.SettingValue = value;
            setting.UpdatedAt = DateTime.Now;
        }

        await _context.SaveChangesAsync();
        _cache = null; // Invalidate cache

        return true;
    }

    public async Task<Dictionary<string, string>> GetAllSettingsAsync()
    {
        if (_cache != null) return _cache;

        _cache = await _context.Settings
            .ToDictionaryAsync(s => s.SettingKey, s => s.SettingValue ?? "");

        return _cache;
    }
}

/// <summary>
/// Customer service implementation
/// </summary>
public class CustomerService : ICustomerService
{
    private readonly JtcPosDbContext _context;
    private readonly ILogger<CustomerService> _logger;
    private readonly IAuditService _auditService;
    private readonly IAuthService _authService;

    public CustomerService(JtcPosDbContext context, ILogger<CustomerService> logger,
        IAuditService auditService, IAuthService authService)
    {
        _context = context;
        _logger = logger;
        _auditService = auditService;
        _authService = authService;
    }

    public async Task<List<CustomerListDto>> GetAllCustomersAsync(bool activeOnly = true)
    {
        var query = _context.Customers
            .Include(c => c.PriceTier)
            .AsQueryable();

        if (activeOnly)
            query = query.Where(c => c.IsActive);

        return await query
            .OrderBy(c => c.CustomerName)
            .Select(c => new CustomerListDto
            {
                CustomerId = c.CustomerId,
                CustomerName = c.CustomerName,
                Phone = c.Phone,
                TierName = c.PriceTier != null ? c.PriceTier.DisplayName : null,
                CurrentBalance = c.CurrentBalance
            })
            .ToListAsync();
    }

    public async Task<Customer?> GetCustomerByIdAsync(int customerId)
    {
        return await _context.Customers
            .Include(c => c.PriceTier)
            .FirstOrDefaultAsync(c => c.CustomerId == customerId);
    }

    public async Task<int> CreateCustomerAsync(Customer customer)
    {
        customer.CreatedAt = DateTime.Now;
        customer.CreatedBy = _authService.GetCurrentSession()?.UserId;

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        await _auditService.LogAsync("CustomerCreated", "JTC_Customers", customer.CustomerId.ToString());

        return customer.CustomerId;
    }

    public async Task<bool> UpdateCustomerAsync(Customer customer)
    {
        var existing = await _context.Customers.FindAsync(customer.CustomerId);
        if (existing == null) return false;

        existing.CustomerName = customer.CustomerName;
        existing.Phone = customer.Phone;
        existing.Email = customer.Email;
        existing.Address = customer.Address;
        existing.City = customer.City;
        existing.PriceTierId = customer.PriceTierId;
        existing.CreditLimit = customer.CreditLimit;
        existing.Notes = customer.Notes;
        existing.IsActive = customer.IsActive;
        existing.UpdatedAt = DateTime.Now;
        existing.UpdatedBy = _authService.GetCurrentSession()?.UserId;

        await _context.SaveChangesAsync();
        await _auditService.LogAsync("CustomerUpdated", "JTC_Customers", customer.CustomerId.ToString());

        return true;
    }

    public async Task<bool> UpdateBalanceAsync(int customerId, decimal amount, string transactionType, string description)
    {
        var customer = await _context.Customers.FindAsync(customerId);
        if (customer == null) return false;

        var isDebit = transactionType == "Sale" || transactionType == "Debit";
        
        customer.CurrentBalance += isDebit ? amount : -amount;
        customer.UpdatedAt = DateTime.Now;

        var ledger = new CreditLedger
        {
            CustomerId = customerId,
            TransactionDate = DateTime.Now,
            TransactionType = transactionType,
            Description = description,
            DebitAmount = isDebit ? amount : 0,
            CreditAmount = isDebit ? 0 : amount,
            RunningBalance = customer.CurrentBalance,
            CreatedBy = _authService.GetCurrentSession()?.UserId
        };

        _context.CreditLedgers.Add(ledger);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<List<CreditLedger>> GetCustomerLedgerAsync(int customerId)
    {
        return await _context.CreditLedgers
            .Where(l => l.CustomerId == customerId)
            .OrderByDescending(l => l.TransactionDate)
            .ToListAsync();
    }
}
