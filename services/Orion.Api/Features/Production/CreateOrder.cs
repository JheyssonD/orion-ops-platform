using MediatR;
using Microsoft.EntityFrameworkCore;
using Orion.Domain.Abstractions;
using Orion.Domain.Aggregates.Production;
using Orion.Domain.Common;
using Orion.Infrastructure.Persistence;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Orion.Api.Features.Production;

public record CreateOrderCommand(
    string OrderNumber, 
    Guid ProductId, 
    Guid ProcessId, 
    double Quantity, 
    DateTime ScheduledStartDate) : IRequest<Result<Guid>>;

public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, Result<Guid>>
{
    private readonly OrionDbContext _context;
    private readonly ITenantProvider _tenantProvider;

    public CreateOrderHandler(OrionDbContext context, ITenantProvider tenantProvider)
    {
        _context = context;
        _tenantProvider = tenantProvider;
    }

    public async Task<Result<Guid>> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantProvider.TenantId;

        // 1. Validate Product
        var product = await _context.Products.AnyAsync(p => p.Id == request.ProductId, cancellationToken);
        if (!product) return Result<Guid>.Failure(new Error("Order.ProductNotFound", "Product not found."));

        // 2. Find Active Process Version
        var routeVersion = await _context.ProcessVersions
            .Include(v => v.Steps)
            .Where(v => v.ProcessId == request.ProcessId && v.IsActive)
            .FirstOrDefaultAsync(cancellationToken);

        if (routeVersion is null) 
            return Result<Guid>.Failure(new Error("Order.NoActiveRoute", "No active route found for this process."));

        // 3. Create Order
        var order = ProductionOrder.Create(
            tenantId, 
            request.OrderNumber, 
            request.ProductId, 
            request.Quantity, 
            request.ScheduledStartDate);

        // 4. Explode Route
        order.ExplodeRoute(routeVersion);

        await _context.ProductionOrders.AddAsync(order, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(order.Id);
    }
}
