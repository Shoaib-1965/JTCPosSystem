using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JTC.POS.Models.Entities;

/// <summary>
/// Purchase order headers
/// </summary>
[Table("JTC_Purchases")]
public class Purchase
{
    [Key]
    public int PurchaseId { get; set; }

    [Required]
    [MaxLength(50)]
    public string PurchaseCode { get; set; } = string.Empty;

    public DateTime PurchaseDate { get; set; } = DateTime.Now;

    public int? SupplierId { get; set; }

    [MaxLength(200)]
    public string? SupplierName { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal SubTotal { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    public decimal DiscountAmount { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    public decimal TaxAmount { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    public decimal NetAmount { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    public decimal PaidAmount { get; set; } = 0;

    [MaxLength(50)]
    public string Status { get; set; } = "Pending";

    public string? Notes { get; set; }

    public int? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public int? UpdatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // Navigation
    [ForeignKey("SupplierId")]
    public virtual Supplier? Supplier { get; set; }

    public virtual ICollection<PurchaseItem> PurchaseItems { get; set; } = new List<PurchaseItem>();
}

/// <summary>
/// Purchase line items
/// </summary>
[Table("JTC_PurchaseItems")]
public class PurchaseItem
{
    [Key]
    public int PurchaseItemId { get; set; }

    public int PurchaseId { get; set; }

    public int? ProductId { get; set; }

    [MaxLength(100)]
    public string? SKU { get; set; }

    [Required]
    [MaxLength(300)]
    public string ProductName { get; set; } = string.Empty;

    public int Quantity { get; set; } = 1;

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitCost { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal LineTotal { get; set; }

    public int ReceivedQuantity { get; set; } = 0;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Navigation
    [ForeignKey("PurchaseId")]
    public virtual Purchase Purchase { get; set; } = null!;

    [ForeignKey("ProductId")]
    public virtual Product? Product { get; set; }
}

/// <summary>
/// Inventory movement tracking
/// </summary>
[Table("JTC_StockMovements")]
public class StockMovement
{
    [Key]
    public long MovementId { get; set; }

    public int ProductId { get; set; }

    public DateTime MovementDate { get; set; } = DateTime.Now;

    [Required]
    [MaxLength(50)]
    public string MovementType { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? ReferenceType { get; set; }

    public long? ReferenceId { get; set; }

    public int QuantityBefore { get; set; }
    public int QuantityChange { get; set; }
    public int QuantityAfter { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    public int? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Navigation
    [ForeignKey("ProductId")]
    public virtual Product Product { get; set; } = null!;
}
