using MediatR;
using Microsoft.EntityFrameworkCore;
using Orion.Domain.Common;
using Orion.Infrastructure.Persistence;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Orion.Api.Features.Production;

public record StartOperationCommand(Guid OrderId, Guid OperationId) : IRequest<Result>;

public class StartOperationHandler : IRequestHandler<StartOperationCommand, Result>
{
    private readonly OrionDbContext _context;

    public StartOperationHandler(OrionDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(StartOperationCommand request, CancellationToken cancellationToken)
    {
        var order = await _context.ProductionOrders
            .Include(o => o.Operations)
            .FirstOrDefaultAsync(o => o.Id == request.OrderId, cancellationToken);

        if (order is null) return Result.Failure(new Error("Order.NotFound", "Order not found."));

        try 
        {
            order.StartOperation(request.OperationId);
            await _context.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception ex)
        {
            return Result.Failure(new Error("Execution.Error", ex.Message));
        }
    }
}
