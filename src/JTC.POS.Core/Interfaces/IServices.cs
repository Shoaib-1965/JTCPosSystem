using JTC.POS.Models.DTOs;
using JTC.POS.Models.Entities;

namespace JTC.POS.Core.Interfaces;

/// <summary>
/// Authentication service interface
/// </summary>
public interface IAuthService
{
    Task<LoginResult> LoginAsync(LoginRequest request);
    Task<bool> LogoutAsync();
    Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword);
    Task<bool> ResetPasswordAsync(int userId, string newPassword);
    UserSession? GetCurrentSession();
    bool IsLoggedIn { get; }
}

/// <summary>
/// Product service interface
/// </summary>
public interface IProductService
{
    Task<List<ProductSearchDto>> SearchProductsAsync(string searchTerm, int limit = 20);
    Task<Product?> GetProductByIdAsync(int productId);
    Task<Product?> GetProductBySKUAsync(string sku);
    Task<Product?> GetProductByBarcodeAsync(string barcode);
    Task<List<Product>> GetAllProductsAsync(bool activeOnly = true);
    Task<List<Product>> GetLowStockProductsAsync();
    Task<int> CreateProductAsync(Product product);
    Task<bool> UpdateProductAsync(Product product);
    Task<bool> DeleteProductAsync(int productId);
    Task<bool> AdjustStockAsync(int productId, int quantityChange, string reason, int userId);
}

/// <summary>
/// Sales service interface
/// </summary>
public interface ISalesService
{
    Task<string> GenerateSaleCodeAsync();
    Task<SaleResultDto> CompleteSaleAsync(SaleSessionDto session, PaymentRequestDto payment, int cashierId);
    Task<Sale?> GetSaleByIdAsync(long saleId);
    Task<Sale?> GetSaleByCodeAsync(string saleCode);
    Task<List<Sale>> GetSalesByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<List<Sale>> GetTodaySalesAsync();
    Task<bool> VoidSaleAsync(long saleId, string reason, int userId);
}

/// <summary>
/// Customer service interface
/// </summary>
public interface ICustomerService
{
    Task<List<CustomerListDto>> GetAllCustomersAsync(bool activeOnly = true);
    Task<Customer?> GetCustomerByIdAsync(int customerId);
    Task<int> CreateCustomerAsync(Customer customer);
    Task<bool> UpdateCustomerAsync(Customer customer);
    Task<bool> UpdateBalanceAsync(int customerId, decimal amount, string transactionType, string description);
    Task<List<CreditLedger>> GetCustomerLedgerAsync(int customerId);
}

/// <summary>
/// Dashboard service interface
/// </summary>
public interface IDashboardService
{
    Task<DashboardSummaryDto> GetDashboardSummaryAsync();
    Task<decimal> GetTodayTotalSalesAsync();
    Task<int> GetTodaySalesCountAsync();
    Task<List<RecentSaleDto>> GetRecentSalesAsync(int count = 10);
    Task<List<LowStockItemDto>> GetLowStockItemsAsync(int count = 10);
}

/// <summary>
/// Settings service interface
/// </summary>
public interface ISettingsService
{
    Task<string?> GetSettingAsync(string key);
    Task<T?> GetSettingAsync<T>(string key);
    Task<bool> SetSettingAsync(string key, string value);
    Task<Dictionary<string, string>> GetAllSettingsAsync();
}

/// <summary>
/// Category service interface
/// </summary>
public interface ICategoryService
{
    Task<List<Category>> GetAllCategoriesAsync(bool activeOnly = true);
    Task<Category?> GetCategoryByIdAsync(int categoryId);
    Task<int> CreateCategoryAsync(Category category);
    Task<bool> UpdateCategoryAsync(Category category);
    Task<bool> DeleteCategoryAsync(int categoryId);
}

/// <summary>
/// Supplier service interface
/// </summary>
public interface ISupplierService
{
    Task<List<Supplier>> GetAllSuppliersAsync(bool activeOnly = true);
    Task<Supplier?> GetSupplierByIdAsync(int supplierId);
    Task<int> CreateSupplierAsync(Supplier supplier);
    Task<bool> UpdateSupplierAsync(Supplier supplier);
    Task<bool> DeleteSupplierAsync(int supplierId);
}

/// <summary>
/// Repair service interface
/// </summary>
public interface IRepairService
{
    Task<string> GenerateRepairCodeAsync();
    Task<int> CreateRepairAsync(Repair repair);
    Task<bool> UpdateRepairAsync(Repair repair);
    Task<Repair?> GetRepairByIdAsync(int repairId);
    Task<List<Repair>> GetPendingRepairsAsync();
    Task<List<Repair>> GetRepairsByStatusAsync(string status);
    Task<bool> UpdateRepairStatusAsync(int repairId, string newStatus, int userId);
}

/// <summary>
/// Purchase service interface
/// </summary>
public interface IPurchaseService
{
    Task<string> GeneratePurchaseCodeAsync();
    Task<int> CreatePurchaseAsync(Purchase purchase);
    Task<bool> UpdatePurchaseAsync(Purchase purchase);
    Task<Purchase?> GetPurchaseByIdAsync(int purchaseId);
    Task<List<Purchase>> GetAllPurchasesAsync(DateTime? fromDate = null, DateTime? toDate = null);
    Task<List<Purchase>> GetPurchasesBySupplierAsync(int supplierId);
    Task<bool> ReceiveStockAsync(int purchaseId, int userId);
    Task<bool> DeletePurchaseAsync(int purchaseId);
}

/// <summary>
/// Audit logging interface
/// </summary>
public interface IAuditService
{
    Task LogAsync(string action, string? tableName = null, string? recordId = null, 
        string? oldValues = null, string? newValues = null);
}
