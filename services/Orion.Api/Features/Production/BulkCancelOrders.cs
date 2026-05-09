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

public record BulkCancelOrdersCommand(IEnumerable<Guid> OrderIds) : IRequest<Result<int>>;

public class BulkCancelOrdersHandler : IRequestHandler<BulkCancelOrdersCommand, Result<int>>
{
    private readonly OrionDbContext _context;

    public BulkCancelOrdersHandler(OrionDbContext context)
    {
        _context = context;
    }

    public async Task<Result<int>> Handle(BulkCancelOrdersCommand request, CancellationToken cancellationToken)
    {
        var orders = await _context.ProductionOrders
            .Where(o => request.OrderIds.Contains(o.Id))
            .ToListAsync(cancellationToken);

        int count = 0;
        foreach (var order in orders)
        {
            try 
            {
                order.Cancel();
                count++;
            }
            catch (InvalidOperationException)
            {
                // Skip orders that can't be cancelled (e.g. already completed)
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(count);
    }
}
