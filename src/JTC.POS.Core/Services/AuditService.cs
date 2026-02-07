using Microsoft.Extensions.Logging;
using JTC.POS.Core.Interfaces;
using JTC.POS.Data.Context;
using JTC.POS.Models.Entities;

namespace JTC.POS.Core.Services;

/// <summary>
/// Audit logging service implementation
/// </summary>
public class AuditService : IAuditService
{
    private readonly JtcPosDbContext _context;
    private readonly ILogger<AuditService> _logger;

    public AuditService(JtcPosDbContext context, ILogger<AuditService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task LogAsync(string action, string? tableName = null, string? recordId = null,
        string? oldValues = null, string? newValues = null)
    {
        try
        {
            var auditLog = new AuditLog
            {
                Action = action,
                TableName = tableName ?? string.Empty,
                RecordId = recordId ?? string.Empty,
                OldValues = oldValues,
                NewValues = newValues,
                CreatedAt = DateTime.Now,
                IpAddress = "localhost"  // In a real app, this would be from HttpContext
            };

            _context.AuditLogs.Add(auditLog);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Audit: {Action} on {Table} record {RecordId}", action, tableName, recordId);
        }
        catch (Exception ex)
        {
            // Don't let audit failures crash the app - just log them
            _logger.LogError(ex, "Failed to log audit event: {Action}", action);
        }
    }
}
