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

public record BulkReleaseOrdersCommand(IEnumerable<Guid> OrderIds) : IRequest<Result<int>>;

public class BulkReleaseOrdersHandler : IRequestHandler<BulkReleaseOrdersCommand, Result<int>>
{
    private readonly OrionDbContext _context;

    public BulkReleaseOrdersHandler(OrionDbContext context)
    {
        _context = context;
    }

    public async Task<Result<int>> Handle(BulkReleaseOrdersCommand request, CancellationToken cancellationToken)
    {
        var orders = await _context.ProductionOrders
            .Where(o => request.OrderIds.Contains(o.Id))
            .ToListAsync(cancellationToken);

        int count = 0;
        foreach (var order in orders)
        {
            try 
            {
                order.Release();
                count++;
            }
            catch (InvalidOperationException)
            {
                // Skip orders that can't be released in bulk
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(count);
    }
}
