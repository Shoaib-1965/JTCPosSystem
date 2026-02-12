using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using JTC.POS.Core.Interfaces;
using JTC.POS.Data.Context;
using JTC.POS.Models.Entities;
using JTC.POS.Models.DTOs;

namespace JTC.POS.Core.Services;

/// <summary>
/// Repair service implementation for mobile repair tracking
/// </summary>
public class RepairService : IRepairService
{
    private readonly JtcPosDbContext _context;
    private readonly ILogger<RepairService> _logger;

    public RepairService(JtcPosDbContext context, ILogger<RepairService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<string> GenerateRepairCodeAsync()
    {
        var today = DateTime.Today;
        var todayCount = await _context.Repairs
            .CountAsync(r => r.ReceivedDate.Date == today);
        
        return $"REP#{today:yyyyMMdd}-{(todayCount + 1):D4}";
    }

    public async Task<int> CreateRepairAsync(Repair repair)
    {
        repair.RepairCode = await GenerateRepairCodeAsync();
        repair.ReceivedDate = DateTime.Now;
        repair.Status = "Received";
        repair.CreatedAt = DateTime.Now;
        
        _context.Repairs.Add(repair);
        await _context.SaveChangesAsync();
        
        _logger.LogInformation("Created repair: {RepairCode} for {DeviceType}", 
            repair.RepairCode, repair.DeviceType);
        
        return repair.RepairId;
    }

    public async Task<bool> UpdateRepairAsync(Repair repair)
    {
        var existing = await _context.Repairs.FindAsync(repair.RepairId);
        if (existing == null)
            return false;

        existing.DeviceType = repair.DeviceType;
        existing.DeviceModel = repair.DeviceModel;
        existing.DeviceIMEI = repair.DeviceIMEI;
        existing.ProblemDescription = repair.ProblemDescription;
        existing.DiagnosisNotes = repair.DiagnosisNotes;
        existing.EstimatedCost = repair.EstimatedCost;
        existing.TotalCost = repair.TotalCost;
        existing.RepairNotes = repair.RepairNotes;
        existing.UpdatedAt = DateTime.Now;

        await _context.SaveChangesAsync();
        
        _logger.LogInformation("Updated repair: {RepairCode}", existing.RepairCode);
        
        return true;
    }

    public async Task<Repair?> GetRepairByIdAsync(int repairId)
    {
        return await _context.Repairs
            .Include(r => r.Customer)
            .FirstOrDefaultAsync(r => r.RepairId == repairId);
    }

    public async Task<List<Repair>> GetPendingRepairsAsync()
    {
        return await _context.Repairs
            .Include(r => r.Customer)
            .Where(r => r.Status != "Delivered" && r.Status != "Cancelled")
            .OrderByDescending(r => r.ReceivedDate)
            .ToListAsync();
    }

    public async Task<List<Repair>> GetRepairsByStatusAsync(string status)
    {
        return await _context.Repairs
            .Include(r => r.Customer)
            .Where(r => r.Status == status)
            .OrderByDescending(r => r.ReceivedDate)
            .ToListAsync();
    }

    public async Task<bool> UpdateRepairStatusAsync(int repairId, string newStatus, int userId)
    {
        var repair = await _context.Repairs.FindAsync(repairId);
        if (repair == null)
            return false;

        var oldStatus = repair.Status;
        repair.Status = newStatus;
        repair.UpdatedBy = userId;
        repair.UpdatedAt = DateTime.Now;

        // Set completion date if status is Completed or Delivered
        if (newStatus == "Completed" || newStatus == "Delivered")
        {
            repair.CompletedDate = DateTime.Now;
        }
        if (newStatus == "Delivered")
        {
            repair.DeliveredDate = DateTime.Now;
        }

        await _context.SaveChangesAsync();
        
        _logger.LogInformation("Repair {RepairCode} status changed: {OldStatus} → {NewStatus}", 
            repair.RepairCode, oldStatus, newStatus);
        
        return true;
    }
}
