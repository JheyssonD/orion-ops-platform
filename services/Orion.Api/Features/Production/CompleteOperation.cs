using MediatR;
using Microsoft.EntityFrameworkCore;
using Orion.Domain.Common;
using Orion.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Orion.Api.Features.Production;

public record CompleteOperationCommand(
    Guid OrderId, 
    Guid OperationId, 
    double QuantityOk, 
    List<ScrapItemRequest> ScrapItems) : IRequest<Result>;

public record ScrapItemRequest(Guid DefectId, double Qty, string? Notes);

public class CompleteOperationHandler : IRequestHandler<CompleteOperationCommand, Result>
{
    private readonly OrionDbContext _context;

    public CompleteOperationHandler(OrionDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(CompleteOperationCommand request, CancellationToken cancellationToken)
    {
        var order = await _context.ProductionOrders
            .Include(o => o.Operations)
            .FirstOrDefaultAsync(o => o.Id == request.OrderId, cancellationToken);

        if (order is null) return Result.Failure(new Error("Order.NotFound", "Order not found."));

        try 
        {
            var scrapItems = request.ScrapItems
                .Select(s => (s.DefectId, s.Qty, s.Notes))
                .ToList();

            order.CompleteOperation(request.OperationId, request.QuantityOk, scrapItems);
            
            await _context.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception ex)
        {
            return Result.Failure(new Error("Execution.Error", ex.Message));
        }
    }
}
