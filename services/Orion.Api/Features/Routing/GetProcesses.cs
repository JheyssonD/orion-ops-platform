using MediatR;
using Microsoft.EntityFrameworkCore;
using Orion.Domain.Common;
using Orion.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Orion.Api.Features.Routing;

public record GetProcessesQuery() : IRequest<Result<List<ProcessResponse>>>;

public record ProcessResponse(Guid Id, string Name, string Code, int CurrentVersion);

public class GetProcessesHandler : IRequestHandler<GetProcessesQuery, Result<List<ProcessResponse>>>
{
    private readonly OrionDbContext _context;

    public GetProcessesHandler(OrionDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<ProcessResponse>>> Handle(GetProcessesQuery request, CancellationToken cancellationToken)
    {
        var result = await _context.Processes
            .Where(p => p.PlantId == _context.CurrentPlantId)
            .Include(p => p.Versions)
            .Select(p => new ProcessResponse(
                p.Id, 
                p.Name, 
                p.Code, 
                p.Versions.Where(v => v.IsActive).Select(v => v.VersionNumber).FirstOrDefault()))
            .ToListAsync(cancellationToken);

        return Result<List<ProcessResponse>>.Success(result);
    }
}
