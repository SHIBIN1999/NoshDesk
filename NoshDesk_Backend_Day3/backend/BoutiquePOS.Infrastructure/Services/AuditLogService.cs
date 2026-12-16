using BoutiquePOS.Domain.Entities.Audit;
using BoutiquePOS.Domain.Enums;
using BoutiquePOS.Domain.Interfaces;
using BoutiquePOS.Infrastructure.Persistence;
using Microsoft.AspNetCore.Http;

namespace BoutiquePOS.Infrastructure.Services;

public class AuditLogService : IAuditLogService
{
    private readonly BoutiqueDbContext    _db;
    private readonly ITenantContext       _tenant;
    private readonly ICurrentUserContext  _user;
    private readonly IHttpContextAccessor _http;

    public AuditLogService(
        BoutiqueDbContext db, ITenantContext tenant,
        ICurrentUserContext user, IHttpContextAccessor http)
    {
        _db = db; _tenant = tenant; _user = user; _http = http;
    }

    public async Task LogAsync(
        AuditAction action, string entityType, string description,
        Guid? entityId = null, CancellationToken cancellationToken = default)
    {
        var entry = new AuditLog
        {
            TenantId    = _tenant.TenantId,
            UserId      = _user.UserId,
            UserRole    = _user.Role,
            Action      = action,
            EntityType  = entityType,
            EntityId    = entityId,
            Description = description,
            OccurredAt  = DateTime.UtcNow,
            IpAddress   = _http.HttpContext?.Connection?.RemoteIpAddress?.ToString(),
        };

        _db.AuditLogs.Add(entry);

        try { await _db.SaveChangesAsync(cancellationToken); }
        catch { /* audit must never break the main flow */ }
    }
}
