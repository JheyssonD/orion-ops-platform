using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Orion.Domain.Abstractions;
using Orion.Domain.Aggregates.Production;
using Orion.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Orion.Api.Features.Production;

// DTO de respuesta para la lista de órdenes
public record OrderOperationDto(
    Guid Id,
    int Sequence,
    string OperationId,
    string WorkCenterId,
    double StandardTime,
    int Status,
    DateTime? ActualStartTime,
    DateTime? ActualEndTime,
    double QuantityOk,
    double QuantityScrap);

public record ProductionOrderDto(
    Guid Id,
    Guid PlantId,
    string OrderNumber,
    Guid ProductId,
    double TargetQuantity,
    DateTime ScheduledStartDate,
    int State,
    IReadOnlyList<OrderOperationDto> Operations);

// Query
public record GetOrdersQuery(Guid? PlantId = null) : IRequest<List<ProductionOrderDto>>;

public class GetOrdersHandler : IRequestHandler<GetOrdersQuery, List<ProductionOrderDto>>
{
    private readonly OrionDbContext _context;
    private readonly IPlantProvider _plantProvider;

    public GetOrdersHandler(OrionDbContext context, IPlantProvider plantProvider)
    {
        _context = context;
        _plantProvider = plantProvider;
    }

    public async Task<List<ProductionOrderDto>> Handle(GetOrdersQuery request, CancellationToken cancellationToken)
    {
        // El filtrado por PlantId viene del header X-Plant-Id vía IPlantProvider
        // Si el PlantId del proveedor es vacío (SystemAdmin sin contexto de planta), se devuelven todas
        var effectivePlantId = _plantProvider.PlantId != Guid.Empty
            ? _plantProvider.PlantId
            : request.PlantId;

        var query = _context.ProductionOrders
            .Include(o => o.Operations)
            .AsNoTracking();

        if (effectivePlantId.HasValue && effectivePlantId != Guid.Empty)
        {
            query = query.Where(o => o.PlantId == effectivePlantId);
        }

        var orders = await query
            .OrderByDescending(o => o.ScheduledStartDate)
            .Take(200) // límite razonable para el cliente
            .ToListAsync(cancellationToken);

        return orders.Select(o => new ProductionOrderDto(
            o.Id,
            o.PlantId,
            o.OrderNumber,
            o.ProductId,
            o.TargetQuantity,
            o.ScheduledStartDate,
            (int)o.State,
            o.Operations
                .OrderBy(op => op.Sequence)
                .Select(op => new OrderOperationDto(
                    op.Id,
                    op.Sequence,
                    op.OperationId.ToString(),
                    op.WorkCenterId.ToString(),
                    op.StandardTime,
                    (int)op.Status,
                    op.ActualStartTime,
                    op.ActualEndTime,
                    op.QuantityOk,
                    op.QuantityScrap))
                .ToList()
        )).ToList();
    }
}
