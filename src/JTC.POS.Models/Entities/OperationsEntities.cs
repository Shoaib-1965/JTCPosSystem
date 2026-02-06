using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JTC.POS.Models.Entities;

/// <summary>
/// Repair job management
/// </summary>
[Table("JTC_Repairs")]
public class Repair
{
    [Key]
    public int RepairId { get; set; }

    [Required]
    [MaxLength(50)]
    public string RepairCode { get; set; } = string.Empty;

    public int? CustomerId { get; set; }

    [Required]
    [MaxLength(200)]
    public string CustomerName { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? CustomerPhone { get; set; }

    [Required]
    [MaxLength(100)]
    public string DeviceType { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? DeviceModel { get; set; }

    [MaxLength(50)]
    public string? DeviceIMEI { get; set; }

    public string? ProblemDescription { get; set; }

    public DateTime ReceivedDate { get; set; } = DateTime.Now;
    public DateTime? EstimatedCompletionDate { get; set; }
    public DateTime? CompletedDate { get; set; }
    public DateTime? DeliveredDate { get; set; }

    public string? DiagnosisNotes { get; set; }
    public string? RepairNotes { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal EstimatedCost { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    public decimal PartsCost { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    public decimal LaborCost { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalCost { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    public decimal PaidAmount { get; set; } = 0;

    [MaxLength(50)]
    public string Status { get; set; } = "Received";

    [MaxLength(20)]
    public string Priority { get; set; } = "Normal";

    public int? AssignedTo { get; set; }

    public int? CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public int? UpdatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // Navigation
    [ForeignKey("CustomerId")]
    public virtual Customer? Customer { get; set; }

    [ForeignKey("AssignedTo")]
    public virtual User? AssignedUser { get; set; }
}

/// <summary>
/// System notifications
/// </summary>
[Table("JTC_Notifications")]
public class Notification
{
    [Key]
    public int NotificationId { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    public string? Message { get; set; }

    [Required]
    [MaxLength(50)]
    public string NotificationType { get; set; } = string.Empty;

    [MaxLength(20)]
    public string Priority { get; set; } = "Normal";

    public bool IsRead { get; set; } = false;
    public bool IsDismissed { get; set; } = false;

    public int? UserId { get; set; }

    [MaxLength(50)]
    public string? ReferenceType { get; set; }

    public int? ReferenceId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? ReadAt { get; set; }

    // Navigation
    [ForeignKey("UserId")]
    public virtual User? User { get; set; }
}

/// <summary>
/// Comprehensive audit trail
/// </summary>
[Table("JTC_AuditLogs")]
public class AuditLog
{
    [Key]
    public long AuditId { get; set; }

    public int? UserId { get; set; }

    [MaxLength(100)]
    public string? Username { get; set; }

    [Required]
    [MaxLength(100)]
    public string Action { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? TableName { get; set; }

    [MaxLength(50)]
    public string? RecordId { get; set; }

    public string? OldValues { get; set; }
    public string? NewValues { get; set; }

    [MaxLength(50)]
    public string? IpAddress { get; set; }

    [MaxLength(100)]
    public string? MachineName { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

/// <summary>
/// Pre-calculated daily summaries
/// </summary>
[Table("JTC_DailySummary")]
public class DailySummary
{
    [Key]
    public int SummaryId { get; set; }

    [Column(TypeName = "date")]
    public DateTime SummaryDate { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalSales { get; set; } = 0;

    public int TotalSalesCount { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalCashSales { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalCreditSales { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalDiscounts { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalPurchases { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalExpenses { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalCreditCollected { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    public decimal OpeningCash { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    public decimal ClosingCash { get; set; } = 0;

    public string? Notes { get; set; }

    public bool IsFinalized { get; set; } = false;
    public int? FinalizedBy { get; set; }
    public DateTime? FinalizedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? UpdatedAt { get; set; }
}

/// <summary>
/// Bill sequence for thread-safe bill generation
/// </summary>
[Table("JTC_BillSequence")]
public class BillSequence
{
    [Key]
    public int SequenceId { get; set; }

    [Column(TypeName = "date")]
    public DateTime SequenceDate { get; set; }

    public int LastSequence { get; set; } = 0;

    public DateTime UpdatedAt { get; set; } = DateTime.Now;
}
