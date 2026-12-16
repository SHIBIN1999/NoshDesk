using BoutiquePOS.Application.Common;
using MediatR;

namespace BoutiquePOS.Application.Features.PurchaseLots.GetAll;

public class PurchaseLot_GetAll_Query : IRequest<Result<List<PurchaseLot_GetAll_Response>>> { }
