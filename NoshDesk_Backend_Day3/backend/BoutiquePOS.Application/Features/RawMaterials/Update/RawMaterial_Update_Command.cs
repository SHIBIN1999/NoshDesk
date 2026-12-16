using BoutiquePOS.Application.Common;
using MediatR;

namespace BoutiquePOS.Application.Features.RawMaterials.Update;

public class RawMaterial_Update_Command : IRequest<Result<bool>>
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal ReorderLevel { get; set; }
    public bool IsActive { get; set; } = true;
}
