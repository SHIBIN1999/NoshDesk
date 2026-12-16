using BoutiquePOS.Application.Features.Auth.Login;
using BoutiquePOS.Application.Features.Auth.Register;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BoutiquePOS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] Auth_Register_Command command)
    {
        var result = await _mediator.Send(command);
        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });
        return Ok(result.Data);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] Auth_Login_Query query)
    {
        var result = await _mediator.Send(query);
        if (!result.IsSuccess)
            return Unauthorized(new { error = result.Error });
        return Ok(result.Data);
    }
}
