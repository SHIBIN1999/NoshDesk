using BoutiquePOS.Application.Common;
using MediatR;

namespace BoutiquePOS.Application.Features.Inventory.GetCentralProductStock;

/// <summary>NoshDesk Day 2 — "Operations -> Inventory -> Products" operational stock view
/// (distinct from the Business Setup -> Products master-data screen).</summary>
public class GetCentralProductStock_Query : IRequest<Result<List<GetCentralProductStock_Response>>> { }
