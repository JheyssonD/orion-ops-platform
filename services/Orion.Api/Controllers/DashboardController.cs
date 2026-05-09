using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Orion.Api.Features.Dashboard;
using System;
using System.Threading.Tasks;

namespace Orion.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly ISender _sender;

    public DashboardController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet("machine/{machineId}/oee")]
    public async Task<IActionResult> GetMachineOee(Guid machineId, [FromQuery] DateTime from, [FromQuery] DateTime to)
    {
        var result = await _sender.Send(new GetMachineOeeQuery(machineId, from, to));
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }
}
