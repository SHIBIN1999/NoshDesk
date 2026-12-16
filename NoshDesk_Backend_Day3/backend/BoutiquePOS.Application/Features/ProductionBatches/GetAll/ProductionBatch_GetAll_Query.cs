using BoutiquePOS.Application.Common;
using MediatR;

namespace BoutiquePOS.Application.Features.ProductionBatches.GetAll;

public class ProductionBatch_GetAll_Query : IRequest<Result<List<ProductionBatch_GetAll_Response>>>
{
    public Guid? ProductId { get; set; }
}
