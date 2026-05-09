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

    [HttpGet("orders")]
    public async Task<IActionResult> GetOrders([FromQuery] Guid? plantId = null)
    {
        var result = await _sender.Send(new GetOrdersQuery(plantId));
        return Ok(result);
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

    [HttpPost("orders/{orderId}/cancel")]
    public async Task<IActionResult> CancelOrder(Guid orderId)
    {
        var result = await _sender.Send(new CancelOrderCommand(orderId));
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpPost("orders/{orderId}/release")]
    public async Task<IActionResult> ReleaseOrder(Guid orderId)
    {
        var result = await _sender.Send(new ReleaseOrderCommand(orderId));
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpPost("orders/bulk-release")]
    public async Task<IActionResult> BulkRelease([FromBody] BulkReleaseOrdersCommand command)
    {
        var result = await _sender.Send(command);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpPost("orders/bulk-cancel")]
    public async Task<IActionResult> BulkCancel([FromBody] BulkCancelOrdersCommand command)
    {
        var result = await _sender.Send(command);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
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
