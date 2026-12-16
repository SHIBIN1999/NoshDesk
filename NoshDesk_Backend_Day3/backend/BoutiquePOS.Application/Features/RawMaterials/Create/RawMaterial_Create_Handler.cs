using BoutiquePOS.Application.Common;
using BoutiquePOS.Domain.Entities.Production;
using BoutiquePOS.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Features.RawMaterials.Create;

public class RawMaterial_Create_Handler
    : IRequestHandler<RawMaterial_Create_Command, Result<RawMaterial_Create_Response>>
{
    private readonly IAppDbContext _context;
    private readonly ITenantContext _tenantContext;

    public RawMaterial_Create_Handler(IAppDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<Result<RawMaterial_Create_Response>> Handle(
        RawMaterial_Create_Command request,
        CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;

        var exists = await _context.RawMaterials
            .AnyAsync(r => r.TenantId == tenantId && r.Name == request.Name, cancellationToken);

        if (exists)
            return Result<RawMaterial_Create_Response>.Failure(
                $"A raw material named '{request.Name}' already exists.");

        var material = new RawMaterial
        {
            TenantId = tenantId,
            Name = request.Name.Trim(),
            Category = request.Category.Trim(),
            Unit = request.Unit.Trim(),
            ReorderLevel = request.ReorderLevel,
            IsActive = true
        };

        _context.RawMaterials.Add(material);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<RawMaterial_Create_Response>.Success(new RawMaterial_Create_Response
        {
            Id = material.Id,
            Name = material.Name,
            Category = material.Category,
            Unit = material.Unit,
            ReorderLevel = material.ReorderLevel,
            IsActive = material.IsActive,
            CreatedAt = material.CreatedAt
        });
    }
}
