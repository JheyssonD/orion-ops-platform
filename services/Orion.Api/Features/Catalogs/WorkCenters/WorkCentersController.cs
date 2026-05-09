using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Orion.Api.Features.Catalogs.WorkCenters;
using System.Threading.Tasks;

namespace Orion.Api.Features.Catalogs.WorkCenters;

[ApiController]
[Route("api/[controller]")]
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
        return Ok(result.Value);
    }
}
