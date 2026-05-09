using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Orion.Api.Features.Production;
using System;
using System.Threading.Tasks;

namespace Orion.Api.Features.Production.Downtime;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DowntimeController : ControllerBase
{
    private readonly ISender _sender;

    public DowntimeController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost("start")]
    public async Task<IActionResult> StartDowntime([FromBody] StartDowntimeCommand command)
    {
        var result = await _sender.Send(command);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpPost("{id}/end")]
    public async Task<IActionResult> EndDowntime(Guid id)
    {
        var result = await _sender.Send(new EndDowntimeCommand(id));
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }
}
