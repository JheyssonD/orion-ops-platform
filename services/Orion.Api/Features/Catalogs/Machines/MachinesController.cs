using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Orion.Api.Features.Catalogs.Machines;
using Orion.Api.Features.Dashboard;
using System;
using System.Threading.Tasks;

namespace Orion.Api.Features.Catalogs.Machines;

[ApiController]
[Route("api/catalogs/[controller]")]
[Authorize]
public class MachinesController : ControllerBase
{
    private readonly ISender _sender;

    public MachinesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<IActionResult> GetMachines()
    {
        var result = await _sender.Send(new GetMachinesQuery());
        return Ok(result.Value);
    }

    [HttpPost]
    public async Task<IActionResult> CreateMachine([FromBody] CreateMachineCommand command)
    {
        var result = await _sender.Send(command);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpGet("{machineId}/oee")]
    public async Task<IActionResult> GetMachineOee(Guid machineId, [FromQuery] DateTime from, [FromQuery] DateTime to)
    {
        var result = await _sender.Send(new GetMachineOeeQuery(machineId, from, to));
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }
}
