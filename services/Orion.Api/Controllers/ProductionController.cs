using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Orion.Api.Features.Production;
using System.Threading.Tasks;

namespace Orion.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProductionController : ControllerBase
{
    private readonly ISender _sender;

    public ProductionController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost("orders")]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderCommand command)
    {
        var result = await _sender.Send(command);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpPost("orders/{orderId}/operations/{operationId}/start")]
    public async Task<IActionResult> StartOperation(Guid orderId, Guid operationId)
    {
        var result = await _sender.Send(new StartOperationCommand(orderId, operationId));
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpPost("orders/{orderId}/operations/{operationId}/complete")]
    public async Task<IActionResult> CompleteOperation(Guid orderId, Guid operationId, [FromBody] CompleteOperationCommand command)
    {
        if (orderId != command.OrderId || operationId != command.OperationId) return BadRequest();
        
        var result = await _sender.Send(command);
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpPost("downtime/start")]
    public async Task<IActionResult> StartDowntime([FromBody] StartDowntimeCommand command)
    {
        var result = await _sender.Send(command);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpPost("downtime/{id}/end")]
    public async Task<IActionResult> EndDowntime(Guid id)
    {
        var result = await _sender.Send(new EndDowntimeCommand(id));
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }
}
