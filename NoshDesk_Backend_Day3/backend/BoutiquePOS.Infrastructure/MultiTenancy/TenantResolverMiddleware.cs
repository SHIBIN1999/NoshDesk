using BoutiquePOS.Infrastructure.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Infrastructure.MultiTenancy;

public class TenantResolverMiddleware
{
    private readonly RequestDelegate _next;

    public TenantResolverMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, BoutiqueDbContext dbContext, TenantContext tenantContext)
    {
        var slug = context.Request.Headers["X-Tenant-Slug"].FirstOrDefault();

        if (!string.IsNullOrEmpty(slug))
        {
            var tenant = await dbContext.Tenants
                .FirstOrDefaultAsync(t => t.Slug == slug && t.IsActive);

            if (tenant != null)
            {
                tenantContext.SetTenant(tenant.Id, tenant.Slug);
            }
        }

        await _next(context);
    }
}
