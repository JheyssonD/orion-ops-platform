using MediatR;
using Microsoft.EntityFrameworkCore;
using Orion.Domain.Common;
using Orion.Infrastructure.Persistence;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Orion.Api.Features.Queries.Plants.GetPlants;

public class GetPlantsHandler : IRequestHandler<GetPlantsQuery, Result<List<PlantResponse>>>
{
    private readonly OrionDbContext _context;

    public GetPlantsHandler(OrionDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<PlantResponse>>> Handle(GetPlantsQuery request, CancellationToken cancellationToken)
    {
        var plants = await _context.Plants
            .Include(p => p.Features)
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new PlantResponse(
                p.Id,
                p.Name,
                p.Identifier,
                p.IsActive,
                p.Features.Select(f => f.FeatureId).ToList()
            ))
            .ToListAsync(cancellationToken);

        return Result<List<PlantResponse>>.Success(plants);
    }
}
