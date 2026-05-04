using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Orion.Api.Features.Users.GetUsers;
using Orion.Api.Features.Users.UpdateUser;
using System;
using System.Threading.Tasks;

namespace Orion.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] // Admin only usually, but let's keep it simple for Phase 1
public class UsersController : ControllerBase
{
    private readonly ISender _sender;

    public UsersController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<IActionResult> GetUsers()
    {
        var result = await _sender.Send(new GetUsersQuery());
        return Ok(result.Value);
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] Features.Users.CreateUser.CreateUserCommand command)
    {
        var result = await _sender.Send(command);
        return result.IsSuccess ? CreatedAtAction(nameof(GetUsers), new { id = result.Value }, result.Value) : BadRequest(result.Error);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUser(Guid id, [FromBody] UpdateUserCommand command)
    {
        if (id != command.Id) return BadRequest();
        
        var result = await _sender.Send(command);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }
}
