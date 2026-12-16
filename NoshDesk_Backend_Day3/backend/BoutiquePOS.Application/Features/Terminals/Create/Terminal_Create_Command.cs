using BoutiquePOS.Application.Common;
using BoutiquePOS.Domain.Enums;
using MediatR;

namespace BoutiquePOS.Application.Features.Terminals.Create;

public class Terminal_Create_Command : IRequest<Result<Terminal_Create_Response>>
{
    public string Name { get; set; } = string.Empty;
    public TerminalType Type { get; set; } = TerminalType.OwnStore;
    public string? Location { get; set; }
    public string? PartnerName { get; set; }
    public DateTime? EventStartDate { get; set; }
    public DateTime? EventEndDate { get; set; }
}
