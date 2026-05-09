using MediatR;
using Microsoft.EntityFrameworkCore;
using Orion.Domain.Common;
using Orion.Infrastructure.Persistence;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Orion.Api.Features.Production;

public record ReleaseOrderCommand(Guid OrderId) : IRequest<Result<bool>>;

public class ReleaseOrderHandler : IRequestHandler<ReleaseOrderCommand, Result<bool>>
{
    private readonly OrionDbContext _context;

    public ReleaseOrderHandler(OrionDbContext context)
    {
        _context = context;
    }

    public async Task<Result<bool>> Handle(ReleaseOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _context.ProductionOrders
            .FirstOrDefaultAsync(o => o.Id == request.OrderId, cancellationToken);

        if (order is null)
            return Result<bool>.Failure(new Error("Order.NotFound", "Order not found."));

        try 
        {
            order.Release();
            await _context.SaveChangesAsync(cancellationToken);
            return Result<bool>.Success(true);
        }
        catch (InvalidOperationException ex)
        {
            return Result<bool>.Failure(new Error("Order.InvalidState", ex.Message));
        }
    }
}
