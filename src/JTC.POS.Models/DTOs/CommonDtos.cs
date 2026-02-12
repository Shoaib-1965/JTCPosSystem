namespace JTC.POS.Models.DTOs;

/// <summary>
/// Login request DTO
/// </summary>
public class LoginRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

/// <summary>
/// Login result DTO
/// </summary>
public class LoginResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public UserSession? Session { get; set; }
}

/// <summary>
/// User session information
/// </summary>
public class UserSession
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
    public int RoleId { get; set; }
    public DateTime LoginTime { get; set; }
    public DateTime ExpiresAt { get; set; }
}

/// <summary>
/// Dashboard summary data
/// </summary>
public class DashboardSummaryDto
{
    public decimal TodaySales { get; set; }
    public int TodaySalesCount { get; set; }
    public decimal TodayProfit { get; set; }
    public int LowStockCount { get; set; }
    public int PendingRepairs { get; set; }
    public decimal TotalReceivables { get; set; }
    public List<RecentSaleDto> RecentSales { get; set; } = new();
    public List<LowStockItemDto> LowStockItems { get; set; } = new();
    public List<DailySalesDto> WeeklySales { get; set; } = new();
}

/// <summary>
/// Recent sale for dashboard
/// </summary>
public class RecentSaleDto
{
    public long SaleId { get; set; }
    public string SaleCode { get; set; } = string.Empty;
    public DateTime SaleDate { get; set; }
    public string? CustomerName { get; set; }
    public decimal NetAmount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
}

/// <summary>
/// Low stock item for dashboard
/// </summary>
public class LowStockItemDto
{
    public int ProductId { get; set; }
    public string SKU { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public int StockQuantity { get; set; }
    public int ReorderLevel { get; set; }
}

/// <summary>
/// Daily sales for chart
/// </summary>
public class DailySalesDto
{
    public DateTime Date { get; set; }
    public decimal TotalSales { get; set; }
    public int SalesCount { get; set; }
}

/// <summary>
/// Product search result
/// </summary>
public class ProductSearchDto
{
    public int ProductId { get; set; }
    public string SKU { get; set; } = string.Empty;
    public string? Barcode { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public decimal RetailPrice { get; set; }
    public decimal? WholesalerPrice { get; set; }
    public decimal? SalesmanPrice { get; set; }
    public int StockQuantity { get; set; }
    public string? CategoryName { get; set; }
}

/// <summary>
/// Cart item for sales
/// </summary>
public class CartItemDto
{
    public int? ProductId { get; set; }
    public string SKU { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; } = 1;
    public decimal UnitPrice { get; set; }
    public decimal DiscountPercent { get; set; } = 0;
    public decimal DiscountAmount { get; set; } = 0;
    public decimal LineTotal => (UnitPrice * Quantity) - DiscountAmount;
    public int AvailableStock { get; set; }
    public bool IsCustomItem { get; set; } = false;
}

/// <summary>
/// Sale session for multi-tab support
/// </summary>
public class SaleSessionDto
{
    public Guid SessionId { get; set; } = Guid.NewGuid();
    public string TabName { get; set; } = "New Sale";
    public string CustomerType { get; set; } = "WalkingCustomer";
    public int? CustomerId { get; set; }
    public string? CustomerName { get; set; }
    public List<CartItemDto> CartItems { get; set; } = new();
    public decimal SubTotal => CartItems.Sum(x => x.UnitPrice * x.Quantity);
    public decimal TotalDiscount => CartItems.Sum(x => x.DiscountAmount);
    public decimal DiscountPercent { get; set; } = 0;
    public decimal DiscountAmount { get; set; } = 0;
    public decimal TaxPercent { get; set; } = 0;
    public decimal TaxAmount => (SubTotal - TotalDiscount - DiscountAmount) * (TaxPercent / 100);
    public decimal NetAmount => SubTotal - TotalDiscount - DiscountAmount + TaxAmount;
    public string? Notes { get; set; }
    public bool IsOnHold { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

/// <summary>
/// Payment request
/// </summary>
public class PaymentRequestDto
{
    public string PaymentMethod { get; set; } = "Cash";
    public decimal TenderedAmount { get; set; }
    public string? ReferenceNumber { get; set; }
    public bool IsCredit { get; set; } = false;
}

/// <summary>
/// Sale completion result
/// </summary>
public class SaleResultDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public long? SaleId { get; set; }
    public string? SaleCode { get; set; }
    public decimal ChangeAmount { get; set; }
}

/// <summary>
/// Customer dropdown item
/// </summary>
public class CustomerListDto
{
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? TierName { get; set; }
    public decimal CreditLimit { get; set; }
    public decimal CurrentBalance { get; set; }
}

/// <summary>
/// Repair job list item
/// </summary>
public class RepairListDto
{
    public int RepairId { get; set; }
    public string RepairCode { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string DeviceType { get; set; } = string.Empty;
    public string DeviceModel { get; set; } = string.Empty;
    public string ProblemDescription { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime ReceivedDate { get; set; }
    public DateTime? CompletedDate { get; set; }
    public decimal EstimatedCost { get; set; }
    public decimal PaidAmount { get; set; }
}

