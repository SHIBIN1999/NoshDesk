using BoutiquePOS.Application.Common;
using BoutiquePOS.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Features.RawMaterials.Update;

public class RawMaterial_Update_Handler : IRequestHandler<RawMaterial_Update_Command, Result<bool>>
{
    private readonly IAppDbContext _context;
    private readonly ITenantContext _tenantContext;

    public RawMaterial_Update_Handler(IAppDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<Result<bool>> Handle(RawMaterial_Update_Command request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;

        var material = await _context.RawMaterials
            .FirstOrDefaultAsync(r => r.Id == request.Id && r.TenantId == tenantId, cancellationToken);

        if (material is null)
            return Result<bool>.Failure("Raw material not found.");

        material.Name = request.Name.Trim();
        material.Category = request.Category.Trim();
        material.Unit = request.Unit.Trim();
        material.ReorderLevel = request.ReorderLevel;
        material.IsActive = request.IsActive;
        material.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return Result<bool>.Success(true);
    }
}
