using BoutiquePOS.Application.Common;
using BoutiquePOS.Domain.Enums;
using MediatR;

namespace BoutiquePOS.Application.Features.Inventory.GetInventoryLedger;

public class GetInventoryLedger_Query : IRequest<Result<List<GetInventoryLedger_Response>>>
{
    public Guid? ProductVariantId { get; set; }

    // NoshDesk Day 2 additions — optional filters for the new item types this ledger covers.
    public Guid? ProductId { get; set; }
    public Guid? RawMaterialId { get; set; }

    // NoshDesk Day 3 addition — powers the "Operations -> Inventory -> Waste Log" screen
    // (spec's left-nav target list) by filtering to just the waste movement types, without
    // needing a whole separate endpoint/query duplicating this one's join logic.
    public List<MovementType>? MovementTypes { get; set; }

    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}
