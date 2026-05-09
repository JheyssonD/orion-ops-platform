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

    [HttpPost("products")]
    public async Task<IActionResult> CreateProduct([FromBody] Orion.Api.Features.Catalogs.Products.CreateProductCommand command)
    {
        var result = await _sender.Send(command);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpGet("operations")]
    public async Task<IActionResult> GetOperations()
    {
        var result = await _sender.Send(new Orion.Api.Features.Catalogs.Operations.GetOperationsQuery());
        return Ok(result.Value);
    }

    [HttpGet("machines")]
    public async Task<IActionResult> GetMachines()
    {
        var result = await _sender.Send(new Orion.Api.Features.Catalogs.Machines.GetMachinesQuery());
        return Ok(result.Value);
    }
}
