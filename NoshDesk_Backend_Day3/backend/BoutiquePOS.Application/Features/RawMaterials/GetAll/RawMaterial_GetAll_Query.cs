using BoutiquePOS.Application.Common;
using MediatR;

namespace BoutiquePOS.Application.Features.RawMaterials.GetAll;

public class RawMaterial_GetAll_Query : IRequest<Result<List<RawMaterial_GetAll_Response>>>
{
    public bool? IsActive { get; set; } = true;
}
