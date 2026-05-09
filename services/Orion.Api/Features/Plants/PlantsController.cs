using MediatR;
using Microsoft.AspNetCore.Mvc;
using Orion.Api.Features.Commands.Plants.CreatePlant;
using Orion.Api.Features.Queries.Plants.GetPlants;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Orion.Api.Features.Plants;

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
    public async Task<IActionResult> GetPlants()
    {
        var result = await _sender.Send(new GetPlantsQuery());
        return Ok(result.Value);
    }

    [HttpPatch("{id}/features")]
    public async Task<IActionResult> UpdateFeatures(Guid id, [FromBody] List<string> featureIds)
    {
        var result = await _sender.Send(new Commands.Plants.UpdatePlantFeatures.UpdatePlantFeaturesCommand(id, featureIds));
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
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
