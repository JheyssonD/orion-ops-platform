using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Orion.Api.Features.Routing;
using System.Threading.Tasks;

namespace Orion.Api.Features.Routing;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProcessesController : ControllerBase
{
    private readonly ISender _sender;

    public ProcessesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet("processes")]
    public async Task<IActionResult> GetProcesses()
    {
        var result = await _sender.Send(new GetProcessesQuery());
        return Ok(result.Value);
    }

    [HttpPost("processes")]
    public async Task<IActionResult> CreateProcess([FromBody] CreateProcessCommand command)
    {
        var result = await _sender.Send(command);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }
}
