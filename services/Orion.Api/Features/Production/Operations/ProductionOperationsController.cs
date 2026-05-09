using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Orion.Api.Features.Production;
using System;
using System.Threading.Tasks;

namespace Orion.Api.Features.Production.Operations;

[ApiController]
[Route("api/production/operations")]
[Authorize]
public class ProductionOperationsController : ControllerBase
{
    private readonly ISender _sender;

    public ProductionOperationsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost("{orderId}/operations/{operationId}/start")]
    public async Task<IActionResult> StartOperation(Guid orderId, Guid operationId)
    {
        var result = await _sender.Send(new StartOperationCommand(orderId, operationId));
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpPost("{orderId}/operations/{operationId}/complete")]
    public async Task<IActionResult> CompleteOperation(Guid orderId, Guid operationId, [FromBody] CompleteOperationCommand command)
    {
        if (orderId != command.OrderId || operationId != command.OperationId) return BadRequest();
        
        var result = await _sender.Send(command);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }
}
