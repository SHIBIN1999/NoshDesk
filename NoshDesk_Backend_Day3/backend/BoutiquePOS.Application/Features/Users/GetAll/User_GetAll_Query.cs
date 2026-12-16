using BoutiquePOS.Application.Common;
using MediatR;

namespace BoutiquePOS.Application.Features.Users.GetAll;

public class User_GetAll_Query : IRequest<Result<List<User_GetAll_Response>>>
{
    public bool? IsActive { get; set; }
}
