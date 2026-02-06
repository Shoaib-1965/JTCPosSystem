using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using JTC.POS.Core.Interfaces;
using JTC.POS.Data.Context;
using JTC.POS.Models.DTOs;
using JTC.POS.Models.Entities;

namespace JTC.POS.Core.Services;

/// <summary>
/// Sales service implementation with transaction support
/// </summary>
public class SalesService : ISalesService
{
    private readonly JtcPosDbContext _context;
    private readonly ILogger<SalesService> _logger;
    private readonly IAuditService _auditService;
    private readonly IAuthService _authService;

    public SalesService(JtcPosDbContext context, ILogger<SalesService> logger,
        IAuditService auditService, IAuthService authService)
    {
        _context = context;
        _logger = logger;
        _auditService = auditService;
        _authService = authService;
    }

    public async Task<string> GenerateSaleCodeAsync()
    {
        var today = DateTime.Today;
        var prefix = $"JTC#{today:yyyyMMdd}-";

        // Thread-safe sequence generation
        var sequence = await _context.BillSequences
            .FirstOrDefaultAsync(b => b.SequenceDate == today);

        if (sequence == null)
        {
            sequence = new BillSequence
            {
                SequenceDate = today,
                LastSequence = 0
            };
            _context.BillSequences.Add(sequence);
        }

        sequence.LastSequence++;
        sequence.UpdatedAt = DateTime.Now;

        await _context.SaveChangesAsync();

        return $"{prefix}{sequence.LastSequence:D4}";
    }

    public async Task<SaleResultDto> CompleteSaleAsync(SaleSessionDto session, PaymentRequestDto payment, int cashierId)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            // Generate sale code
            var saleCode = await GenerateSaleCodeAsync();

            // Get cashier info
            var cashier = await _context.Users.FindAsync(cashierId);

            // Calculate totals
            var subTotal = session.CartItems.Sum(x => x.UnitPrice * x.Quantity);
            var itemDiscounts = session.CartItems.Sum(x => x.DiscountAmount);
            var totalDiscount = itemDiscounts + session.DiscountAmount;
            var taxableAmount = subTotal - totalDiscount;
            var taxAmount = taxableAmount * (session.TaxPercent / 100);
            var netAmount = taxableAmount + taxAmount;

            // Determine payment status
            var changeAmount = payment.TenderedAmount - netAmount;
            var paymentStatus = payment.IsCredit ? "Credit" : "Paid";

            // Create sale record
            var sale = new Sale
            {
                SaleCode = saleCode,
                SaleDate = DateTime.Now,
                CustomerId = session.CustomerId,
                CustomerName = session.CustomerName ?? "Walking Customer",
                CustomerType = session.CustomerType,
                SubTotal = subTotal,
                DiscountPercent = session.DiscountPercent,
                DiscountAmount = totalDiscount,
                TaxPercent = session.TaxPercent,
                TaxAmount = taxAmount,
                NetAmount = netAmount,
                PaidAmount = payment.IsCredit ? 0 : payment.TenderedAmount,
                ChangeAmount = changeAmount > 0 ? changeAmount : 0,
                PaymentMethod = payment.PaymentMethod,
                PaymentStatus = paymentStatus,
                Status = "Completed",
                Notes = session.Notes,
                CashierId = cashierId,
                CashierName = cashier?.FullName,
                CreatedBy = cashierId,
                CreatedAt = DateTime.Now
            };

            _context.Sales.Add(sale);
            await _context.SaveChangesAsync();

            // Create sale items and update stock
            foreach (var item in session.CartItems)
            {
                var saleItem = new SaleItem
                {
                    SaleId = sale.SaleId,
                    ProductId = item.ProductId,
                    SKU = item.SKU,
                    ProductName = item.ProductName,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    DiscountPercent = item.DiscountPercent,
                    DiscountAmount = item.DiscountAmount,
                    LineTotal = item.LineTotal,
                    CreatedAt = DateTime.Now
                };

                _context.SaleItems.Add(saleItem);

                // Update stock if product exists
                if (item.ProductId.HasValue)
                {
                    var product = await _context.Products.FindAsync(item.ProductId.Value);
                    if (product != null)
                    {
                        // Create stock movement
                        var movement = new StockMovement
                        {
                            ProductId = item.ProductId.Value,
                            MovementDate = DateTime.Now,
                            MovementType = "Sale",
                            ReferenceType = "Sale",
                            ReferenceId = sale.SaleId,
                            QuantityBefore = product.StockQuantity,
                            QuantityChange = -item.Quantity,
                            QuantityAfter = product.StockQuantity - item.Quantity,
                            CreatedBy = cashierId
                        };

                        product.StockQuantity -= item.Quantity;
                        product.UpdatedAt = DateTime.Now;

                        _context.StockMovements.Add(movement);
                    }
                }
            }

            // Create payment record
            if (!payment.IsCredit && payment.TenderedAmount > 0)
            {
                var paymentRecord = new Payment
                {
                    SaleId = sale.SaleId,
                    CustomerId = session.CustomerId,
                    PaymentDate = DateTime.Now,
                    Amount = netAmount,
                    PaymentMethod = payment.PaymentMethod,
                    ReferenceNumber = payment.ReferenceNumber,
                    ReceivedBy = cashierId,
                    CreatedBy = cashierId
                };

                _context.Payments.Add(paymentRecord);
            }

            // Handle credit sale
            if (payment.IsCredit && session.CustomerId.HasValue)
            {
                var customer = await _context.Customers.FindAsync(session.CustomerId.Value);
                if (customer != null)
                {
                    // Update customer balance
                    customer.CurrentBalance += netAmount;
                    customer.UpdatedAt = DateTime.Now;

                    // Create credit ledger entry
                    var ledgerEntry = new CreditLedger
                    {
                        CustomerId = session.CustomerId.Value,
                        TransactionDate = DateTime.Now,
                        TransactionType = "Sale",
                        ReferenceType = "Sale",
                        ReferenceId = sale.SaleId,
                        Description = $"Credit Sale - {saleCode}",
                        DebitAmount = netAmount,
                        CreditAmount = 0,
                        RunningBalance = customer.CurrentBalance,
                        CreatedBy = cashierId
                    };

                    _context.CreditLedgers.Add(ledgerEntry);
                }
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            await _auditService.LogAsync("SaleCompleted", "JTC_Sales", sale.SaleId.ToString());

            _logger.LogInformation("Sale completed: {SaleCode}, Amount: {Amount}", saleCode, netAmount);

            return new SaleResultDto
            {
                Success = true,
                Message = "Sale completed successfully",
                SaleId = sale.SaleId,
                SaleCode = saleCode,
                ChangeAmount = changeAmount > 0 ? changeAmount : 0
            };
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "Error completing sale");

            return new SaleResultDto
            {
                Success = false,
                Message = "Error completing sale: " + ex.Message
            };
        }
    }

    public async Task<Sale?> GetSaleByIdAsync(long saleId)
    {
        return await _context.Sales
            .Include(s => s.SaleItems)
            .Include(s => s.Customer)
            .Include(s => s.Payments)
            .FirstOrDefaultAsync(s => s.SaleId == saleId);
    }

    public async Task<Sale?> GetSaleByCodeAsync(string saleCode)
    {
        return await _context.Sales
            .Include(s => s.SaleItems)
            .Include(s => s.Customer)
            .FirstOrDefaultAsync(s => s.SaleCode == saleCode);
    }

    public async Task<List<Sale>> GetSalesByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _context.Sales
            .Include(s => s.SaleItems)
            .Where(s => s.SaleDate >= startDate && s.SaleDate <= endDate)
            .OrderByDescending(s => s.SaleDate)
            .ToListAsync();
    }

    public async Task<List<Sale>> GetTodaySalesAsync()
    {
        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);

        return await _context.Sales
            .Include(s => s.SaleItems)
            .Where(s => s.SaleDate >= today && s.SaleDate < tomorrow)
            .OrderByDescending(s => s.SaleDate)
            .ToListAsync();
    }

    public async Task<bool> VoidSaleAsync(long saleId, string reason, int userId)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var sale = await _context.Sales
                .Include(s => s.SaleItems)
                .FirstOrDefaultAsync(s => s.SaleId == saleId);

            if (sale == null || sale.Status == "Voided")
                return false;

            // Reverse stock for each item
            foreach (var item in sale.SaleItems)
            {
                if (item.ProductId.HasValue)
                {
                    var product = await _context.Products.FindAsync(item.ProductId.Value);
                    if (product != null)
                    {
                        var movement = new StockMovement
                        {
                            ProductId = item.ProductId.Value,
                            MovementDate = DateTime.Now,
                            MovementType = "VoidReversal",
                            ReferenceType = "Sale",
                            ReferenceId = saleId,
                            QuantityBefore = product.StockQuantity,
                            QuantityChange = item.Quantity,
                            QuantityAfter = product.StockQuantity + item.Quantity,
                            Notes = $"Void reversal: {reason}",
                            CreatedBy = userId
                        };

                        product.StockQuantity += item.Quantity;
                        _context.StockMovements.Add(movement);
                    }
                }
            }

            // Reverse credit if applicable
            if (sale.PaymentStatus == "Credit" && sale.CustomerId.HasValue)
            {
                var customer = await _context.Customers.FindAsync(sale.CustomerId.Value);
                if (customer != null)
                {
                    customer.CurrentBalance -= sale.NetAmount;

                    var ledgerEntry = new CreditLedger
                    {
                        CustomerId = sale.CustomerId.Value,
                        TransactionDate = DateTime.Now,
                        TransactionType = "VoidReversal",
                        ReferenceType = "Sale",
                        ReferenceId = saleId,
                        Description = $"Void Reversal - {sale.SaleCode}",
                        DebitAmount = 0,
                        CreditAmount = sale.NetAmount,
                        RunningBalance = customer.CurrentBalance,
                        CreatedBy = userId
                    };

                    _context.CreditLedgers.Add(ledgerEntry);
                }
            }

            sale.Status = "Voided";
            sale.Notes = $"{sale.Notes}\n[VOIDED: {reason}]";
            sale.UpdatedAt = DateTime.Now;
            sale.UpdatedBy = userId;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            await _auditService.LogAsync("SaleVoided", "JTC_Sales", saleId.ToString(), null, reason);

            return true;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "Error voiding sale {SaleId}", saleId);
            return false;
        }
    }
}
