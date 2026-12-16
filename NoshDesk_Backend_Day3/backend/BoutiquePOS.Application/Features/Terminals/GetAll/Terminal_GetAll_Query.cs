using BoutiquePOS.Application.Common;
using MediatR;

namespace BoutiquePOS.Application.Features.Terminals.GetAll;

public class Terminal_GetAll_Query : IRequest<Result<List<Terminal_GetAll_Response>>>
{
    public bool? IsActive { get; set; } = true;
}
