using BoutiquePOS.Application.Common;
using MediatR;

namespace BoutiquePOS.Application.Features.RawMaterials.Create;

public class RawMaterial_Create_Command : IRequest<Result<RawMaterial_Create_Response>>
{
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal ReorderLevel { get; set; }
}
