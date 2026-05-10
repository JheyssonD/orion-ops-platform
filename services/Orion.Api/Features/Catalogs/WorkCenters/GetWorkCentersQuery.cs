using MediatR;
using Microsoft.EntityFrameworkCore;
using Orion.Domain.Abstractions;
using Orion.Domain.Common;
using Orion.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Orion.Api.Features.Catalogs.WorkCenters;

public record GetWorkCentersQuery() : IRequest<Result<IEnumerable<WorkCenterResponse>>>;

public record WorkCenterResponse(Guid Id, string Name, string? Description);

public class GetWorkCentersHandler : IRequestHandler<GetWorkCentersQuery, Result<IEnumerable<WorkCenterResponse>>>
{
    private readonly OrionDbContext _context;

    public GetWorkCentersHandler(OrionDbContext context)
    {
        _context = context;
    }

    public async Task<Result<IEnumerable<WorkCenterResponse>>> Handle(GetWorkCentersQuery request, CancellationToken cancellationToken)
    {
        var workCenters = await _context.WorkCenters
            .Where(w => w.PlantId == _context.CurrentPlantId)
            .Select(w => new WorkCenterResponse(w.Id, w.Name, w.Description))
            .ToListAsync(cancellationToken);

        return Result.Success(workCenters.AsEnumerable());
    }
}
