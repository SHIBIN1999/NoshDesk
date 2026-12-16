using BoutiquePOS.Domain.Enums;

namespace BoutiquePOS.Domain.Interfaces;

public interface IAuditLogService
{
    Task LogAsync(
        AuditAction action,
        string entityType,
        string description,
        Guid? entityId = null,
        CancellationToken cancellationToken = default);
}
