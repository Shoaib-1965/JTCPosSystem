using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JTC.POS.Models.Entities;

/// <summary>
/// Product categories (hierarchical)
/// </summary>
[Table("JTC_Categories")]
public class Category
{
    [Key]
    public int CategoryId { get; set; }

    [Required]
    [MaxLength(100)]
    public string CategoryName { get; set; } = string.Empty;

    public int? ParentCategoryId { get; set; }

    [MaxLength(300)]
    public string? Description { get; set; }

    public int DisplayOrder { get; set; } = 0;

    public bool IsActive { get; set; } = true;

    public int? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public int? UpdatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // Navigation
    [ForeignKey("ParentCategoryId")]
    public virtual Category? ParentCategory { get; set; }
    public virtual ICollection<Category> SubCategories { get; set; } = new List<Category>();
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}

/// <summary>
/// Supplier/vendor management
/// </summary>
[Table("JTC_Suppliers")]
public class Supplier
{
    [Key]
    public int SupplierId { get; set; }

    [Required]
    [MaxLength(200)]
    public string SupplierName { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? ContactPerson { get; set; }

    [MaxLength(50)]
    public string? Phone { get; set; }

    [MaxLength(200)]
    public string? Email { get; set; }

    [MaxLength(500)]
    public string? Address { get; set; }

    [MaxLength(100)]
    public string? City { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Balance { get; set; } = 0;

    public string? Notes { get; set; }

    public bool IsActive { get; set; } = true;

    public int? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public int? UpdatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // Navigation
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    public virtual ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
}

/// <summary>
/// Customer pricing tiers
/// </summary>
[Table("JTC_PriceTiers")]
public class PriceTier
{
    [Key]
    public int PriceTierId { get; set; }

    [Required]
    [MaxLength(50)]
    public string TierName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string DisplayName { get; set; } = string.Empty;

    [Column(TypeName = "decimal(5,2)")]
    public decimal DiscountPercent { get; set; } = 0;

    [MaxLength(200)]
    public string? Description { get; set; }

    public bool IsDefault { get; set; } = false;
    public bool IsActive { get; set; } = true;

    public int? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public int? UpdatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // Navigation
    public virtual ICollection<Customer> Customers { get; set; } = new List<Customer>();
}

/// <summary>
/// Customer records and balances
/// </summary>
[Table("JTC_Customers")]
public class Customer
{
    [Key]
    public int CustomerId { get; set; }

    [Required]
    [MaxLength(200)]
    public string CustomerName { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? Phone { get; set; }

    [MaxLength(200)]
    public string? Email { get; set; }

    [MaxLength(500)]
    public string? Address { get; set; }

    [MaxLength(100)]
    public string? City { get; set; }

    public int? PriceTierId { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal CreditLimit { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    public decimal CurrentBalance { get; set; } = 0;

    public string? Notes { get; set; }

    public bool IsActive { get; set; } = true;

    public int? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public int? UpdatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // Navigation
    [ForeignKey("PriceTierId")]
    public virtual PriceTier? PriceTier { get; set; }
    public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();
    public virtual ICollection<CreditLedger> CreditLedgerEntries { get; set; } = new List<CreditLedger>();
    public virtual ICollection<Repair> Repairs { get; set; } = new List<Repair>();
}

/// <summary>
/// Product catalog with multi-tier pricing
/// </summary>
[Table("JTC_Products")]
public class Product
{
    [Key]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    public string SKU { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Barcode { get; set; }

    [Required]
    [MaxLength(300)]
    public string DisplayName { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? SaleName { get; set; }

    public int? CategoryId { get; set; }
    public int? SupplierId { get; set; }

    // Multi-tier Pricing
    [Column(TypeName = "decimal(18,2)")]
    public decimal PurchasePrice { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    public decimal RetailPrice { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? WholesalerPrice { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? SalesmanPrice { get; set; }

    // Inventory
    public int StockQuantity { get; set; } = 0;
    public int ReorderLevel { get; set; } = 0;
    public int? MaxStockLevel { get; set; }

    // Details
    public string? Description { get; set; }
    public string? Specifications { get; set; }

    [MaxLength(500)]
    public string? ImagePath { get; set; }

    // Status
    public bool IsActive { get; set; } = true;
    public bool IsFeatured { get; set; } = false;
    public bool IsDiscontinued { get; set; } = false;

    public int? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public int? UpdatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // Navigation
    [ForeignKey("CategoryId")]
    public virtual Category? Category { get; set; }

    [ForeignKey("SupplierId")]
    public virtual Supplier? Supplier { get; set; }

    public virtual ICollection<SaleItem> SaleItems { get; set; } = new List<SaleItem>();
    public virtual ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();

    /// <summary>
    /// Gets the price for a specific customer type
    /// </summary>
    public decimal GetPriceForType(string customerType)
    {
        return customerType switch
        {
            "Shopkeeper" => WholesalerPrice ?? RetailPrice,
            "Salesman" => SalesmanPrice ?? WholesalerPrice ?? RetailPrice,
            _ => RetailPrice
        };
    }
}
