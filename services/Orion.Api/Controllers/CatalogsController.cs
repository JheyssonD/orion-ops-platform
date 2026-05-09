using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Orion.Api.Features.Catalogs.WorkCenters;
using System.Threading.Tasks;

namespace Orion.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CatalogsController : ControllerBase
{
    private readonly ISender _sender;

    public CatalogsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet("work-centers")]
    public async Task<IActionResult> GetWorkCenters()
    {
        var result = await _sender.Send(new GetWorkCentersQuery());
        return Ok(result.Value);
    }

    [HttpGet("products")]
    public async Task<IActionResult> GetProducts()
    {
        var result = await _sender.Send(new Orion.Api.Features.Catalogs.Products.GetProductsQuery());
        return Ok(result.Value);
    }

    [HttpPost("work-centers")]
    public async Task<IActionResult> CreateWorkCenter([FromBody] CreateWorkCenterCommand command)
    {
        var result = await _sender.Send(command);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }
}
