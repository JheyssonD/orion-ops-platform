using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Orion.Api.Features.Catalogs.Operations;
using System.Threading.Tasks;

namespace Orion.Api.Features.Catalogs.Operations;

[ApiController]
[Route("api/catalogs/[controller]")]
[Authorize]
public class OperationsController : ControllerBase
{
    private readonly ISender _sender;

    public OperationsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<IActionResult> GetOperations()
    {
        var result = await _sender.Send(new GetOperationsQuery());
        return Ok(result.Value);
    }
}
