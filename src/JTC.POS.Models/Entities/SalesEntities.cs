using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JTC.POS.Models.Entities;

/// <summary>
/// Sales transaction headers
/// </summary>
[Table("JTC_Sales")]
public class Sale
{
    [Key]
    public long SaleId { get; set; }

    [Required]
    [MaxLength(50)]
    public string SaleCode { get; set; } = string.Empty;

    public DateTime SaleDate { get; set; } = DateTime.Now;

    public int? CustomerId { get; set; }

    [MaxLength(200)]
    public string? CustomerName { get; set; }

    [MaxLength(50)]
    public string CustomerType { get; set; } = "WalkingCustomer";

    // Amounts
    [Column(TypeName = "decimal(18,2)")]
    public decimal SubTotal { get; set; } = 0;

    [Column(TypeName = "decimal(5,2)")]
    public decimal DiscountPercent { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    public decimal DiscountAmount { get; set; } = 0;

    [Column(TypeName = "decimal(5,2)")]
    public decimal TaxPercent { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    public decimal TaxAmount { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    public decimal NetAmount { get; set; } = 0;

    // Payment
    [Column(TypeName = "decimal(18,2)")]
    public decimal PaidAmount { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    public decimal ChangeAmount { get; set; } = 0;

    [MaxLength(50)]
    public string PaymentMethod { get; set; } = "Cash";

    [MaxLength(50)]
    public string PaymentStatus { get; set; } = "Paid";

    // Status
    [MaxLength(50)]
    public string Status { get; set; } = "Completed";

    public string? Notes { get; set; }

    // User info
    public int? CashierId { get; set; }

    [MaxLength(100)]
    public string? CashierName { get; set; }

    public int? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public int? UpdatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // Navigation
    [ForeignKey("CustomerId")]
    public virtual Customer? Customer { get; set; }

    [ForeignKey("CashierId")]
    public virtual User? Cashier { get; set; }

    public virtual ICollection<SaleItem> SaleItems { get; set; } = new List<SaleItem>();
    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
}

/// <summary>
/// Individual line items in sales
/// </summary>
[Table("JTC_SaleItems")]
public class SaleItem
{
    [Key]
    public long SaleItemId { get; set; }

    public long SaleId { get; set; }

    public int? ProductId { get; set; }

    [MaxLength(100)]
    public string? SKU { get; set; }

    [Required]
    [MaxLength(300)]
    public string ProductName { get; set; } = string.Empty;

    public int Quantity { get; set; } = 1;

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    [Column(TypeName = "decimal(5,2)")]
    public decimal DiscountPercent { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    public decimal DiscountAmount { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    public decimal LineTotal { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Navigation
    [ForeignKey("SaleId")]
    public virtual Sale Sale { get; set; } = null!;

    [ForeignKey("ProductId")]
    public virtual Product? Product { get; set; }
}

/// <summary>
/// Payment records
/// </summary>
[Table("JTC_Payments")]
public class Payment
{
    [Key]
    public long PaymentId { get; set; }

    public long? SaleId { get; set; }

    public int? CustomerId { get; set; }

    public DateTime PaymentDate { get; set; } = DateTime.Now;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    [Required]
    [MaxLength(50)]
    public string PaymentMethod { get; set; } = "Cash";

    [MaxLength(100)]
    public string? ReferenceNumber { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    public int? ReceivedBy { get; set; }
    public int? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Navigation
    [ForeignKey("SaleId")]
    public virtual Sale? Sale { get; set; }

    [ForeignKey("CustomerId")]
    public virtual Customer? Customer { get; set; }
}

/// <summary>
/// Customer credit/debit log
/// </summary>
[Table("JTC_CreditLedger")]
public class CreditLedger
{
    [Key]
    public long LedgerId { get; set; }

    public int CustomerId { get; set; }

    public DateTime TransactionDate { get; set; } = DateTime.Now;

    [Required]
    [MaxLength(50)]
    public string TransactionType { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? ReferenceType { get; set; }

    public long? ReferenceId { get; set; }

    [MaxLength(300)]
    public string? Description { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal DebitAmount { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    public decimal CreditAmount { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    public decimal RunningBalance { get; set; } = 0;

    public int? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Navigation
    [ForeignKey("CustomerId")]
    public virtual Customer Customer { get; set; } = null!;
}
