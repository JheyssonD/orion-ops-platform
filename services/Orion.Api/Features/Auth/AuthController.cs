using MediatR;
using Microsoft.AspNetCore.Mvc;
using Orion.Api.Features.Auth.Login;
using Orion.Api.Features.Auth.Register;
using System.Threading.Tasks;

namespace Orion.Api.Features.Auth;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ISender _sender;

    public AuthController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginCommand command)
    {
        var result = await _sender.Send(command);

        return result.IsSuccess 
            ? Ok(new { Token = result.Value }) 
            : BadRequest(result.Error);
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterCommand command)
    {
        var result = await _sender.Send(command);

        return result.IsSuccess 
            ? Ok(new { UserId = result.Value }) 
            : BadRequest(result.Error);
    }
}
