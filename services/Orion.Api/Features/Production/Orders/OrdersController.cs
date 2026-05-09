using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Orion.Api.Features.Production;
using System;
using System.Threading.Tasks;

namespace Orion.Api.Features.Production.Orders;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly ISender _sender;

    public OrdersController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<IActionResult> GetOrders([FromQuery] Guid? plantId = null)
    {
        var result = await _sender.Send(new GetOrdersQuery(plantId));
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderCommand command)
    {
        var result = await _sender.Send(command);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpPost("{orderId}/cancel")]
    public async Task<IActionResult> CancelOrder(Guid orderId)
    {
        var result = await _sender.Send(new CancelOrderCommand(orderId));
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpPost("{orderId}/release")]
    public async Task<IActionResult> ReleaseOrder(Guid orderId)
    {
        var result = await _sender.Send(new ReleaseOrderCommand(orderId));
        return result.IsSuccess ? NoContent() : BadRequest(result.Error);
    }

    [HttpPost("bulk-release")]
    public async Task<IActionResult> BulkRelease([FromBody] BulkReleaseOrdersCommand command)
    {
        var result = await _sender.Send(command);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpPost("bulk-cancel")]
    public async Task<IActionResult> BulkCancel([FromBody] BulkCancelOrdersCommand command)
    {
        var result = await _sender.Send(command);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }
}
