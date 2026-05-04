using MediatR;
using Microsoft.EntityFrameworkCore;
using Orion.Domain.Common;
using Orion.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Orion.Api.Features.Catalogs.WorkCenters;

public record GetWorkCentersQuery() : IRequest<Result<List<WorkCenterResponse>>>;

public record WorkCenterResponse(Guid Id, string Name, string? Description);

public class GetWorkCentersHandler : IRequestHandler<GetWorkCentersQuery, Result<List<WorkCenterResponse>>>
{
    private readonly OrionDbContext _context;

    public GetWorkCentersHandler(OrionDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<WorkCenterResponse>>> Handle(GetWorkCentersQuery request, CancellationToken cancellationToken)
    {
        var result = await _context.WorkCenters
            .Select(wc => new WorkCenterResponse(wc.Id, wc.Name, wc.Description))
            .ToListAsync(cancellationToken);

        return Result<List<WorkCenterResponse>>.Success(result);
    }
}
