using MediatR;
using Microsoft.AspNetCore.Mvc;
using Orion.Api.Features.Commands.Plants.CreatePlant;
using Orion.Api.Features.Queries.Plants.GetPlants;
using System.Threading.Tasks;

namespace Orion.Api.Controllers;

[ApiController]
[Route("api/admin/[controller]")]
public class PlantsController : ControllerBase
{
    private readonly ISender _sender;

    public PlantsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _sender.Send(new GetPlantsQuery());

        return result.IsSuccess 
            ? Ok(result.Value) 
            : BadRequest(result.Error);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePlantCommand command)
    {
        var result = await _sender.Send(command);

        return result.IsSuccess 
            ? Ok(new { PlantId = result.Value }) 
            : BadRequest(result.Error);
    }
}
