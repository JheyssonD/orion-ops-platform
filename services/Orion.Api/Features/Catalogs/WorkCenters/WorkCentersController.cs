using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Orion.Api.Features.Catalogs.WorkCenters;

[ApiController]
[Route("api/catalogs/work-centers")]
[Authorize]
public class WorkCentersController : ControllerBase
{
    private readonly ISender _sender;

    public WorkCentersController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<IActionResult> GetWorkCenters()
    {
        var result = await _sender.Send(new GetWorkCentersQuery());
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpPost]
    public async Task<IActionResult> CreateWorkCenter([FromBody] CreateWorkCenterCommand command)
    {
        var result = await _sender.Send(command);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateWorkCenter(Guid id, UpdateWorkCenterCommand command)
    {
        if (id != command.Id) return BadRequest();
        var result = await _sender.Send(command);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteWorkCenter(Guid id)
    {
        var result = await _sender.Send(new DeleteWorkCenterCommand(id));
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }
}
