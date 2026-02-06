using Microsoft.EntityFrameworkCore;
using JTC.POS.Models.Entities;

namespace JTC.POS.Data.Context;

/// <summary>
/// Entity Framework DbContext for JTC POS System
/// </summary>
public class JtcPosDbContext : DbContext
{
    public JtcPosDbContext(DbContextOptions<JtcPosDbContext> options) : base(options)
    {
    }

    // System Tables
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Setting> Settings => Set<Setting>();

    // Product Tables
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<PriceTier> PriceTiers => Set<PriceTier>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Product> Products => Set<Product>();

    // Sales Tables
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<SaleItem> SaleItems => Set<SaleItem>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<CreditLedger> CreditLedgers => Set<CreditLedger>();

    // Purchase Tables
    public DbSet<Purchase> Purchases => Set<Purchase>();
    public DbSet<PurchaseItem> PurchaseItems => Set<PurchaseItem>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();

    // Operations Tables
    public DbSet<Repair> Repairs => Set<Repair>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<DailySummary> DailySummaries => Set<DailySummary>();
    public DbSet<BillSequence> BillSequences => Set<BillSequence>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure unique indexes
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Username)
            .IsUnique();

        modelBuilder.Entity<Product>()
            .HasIndex(p => p.SKU)
            .IsUnique();

        modelBuilder.Entity<Product>()
            .HasIndex(p => p.Barcode);

        modelBuilder.Entity<Product>()
            .HasIndex(p => p.DisplayName);

        modelBuilder.Entity<Sale>()
            .HasIndex(s => s.SaleCode)
            .IsUnique();

        modelBuilder.Entity<Sale>()
            .HasIndex(s => s.SaleDate);

        modelBuilder.Entity<Purchase>()
            .HasIndex(p => p.PurchaseCode)
            .IsUnique();

        modelBuilder.Entity<Repair>()
            .HasIndex(r => r.RepairCode)
            .IsUnique();

        modelBuilder.Entity<Setting>()
            .HasIndex(s => s.SettingKey)
            .IsUnique();

        modelBuilder.Entity<BillSequence>()
            .HasIndex(b => b.SequenceDate)
            .IsUnique();

        modelBuilder.Entity<DailySummary>()
            .HasIndex(d => d.SummaryDate)
            .IsUnique();

        // Configure decimal precision for money fields
        modelBuilder.Entity<Product>()
            .Property(p => p.PurchasePrice)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Product>()
            .Property(p => p.RetailPrice)
            .HasPrecision(18, 2);

        // Configure cascade deletes
        modelBuilder.Entity<SaleItem>()
            .HasOne(si => si.Sale)
            .WithMany(s => s.SaleItems)
            .HasForeignKey(si => si.SaleId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PurchaseItem>()
            .HasOne(pi => pi.Purchase)
            .WithMany(p => p.PurchaseItems)
            .HasForeignKey(pi => pi.PurchaseId)
            .OnDelete(DeleteBehavior.Cascade);

        // Category self-reference
        modelBuilder.Entity<Category>()
            .HasOne(c => c.ParentCategory)
            .WithMany(c => c.SubCategories)
            .HasForeignKey(c => c.ParentCategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
