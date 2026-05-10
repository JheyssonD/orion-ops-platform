using MediatR;
using Microsoft.EntityFrameworkCore;
using Orion.Domain.Aggregates.Catalogs;
using Orion.Infrastructure.Persistence;
using Orion.Domain.Common;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Orion.Api.Features.Catalogs.Machines;

public record GetMachinesQuery() : IRequest<Result<List<MachineResponse>>>;

public record MachineResponse(Guid Id, string Name, string Code, string WorkCenterName);

public class GetMachinesHandler : IRequestHandler<GetMachinesQuery, Result<List<MachineResponse>>>
{
    private readonly OrionDbContext _context;

    public GetMachinesHandler(OrionDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<MachineResponse>>> Handle(GetMachinesQuery request, CancellationToken cancellationToken)
    {
        var machines = await _context.Machines
            .Include(m => m.WorkCenter)
            .Where(m => m.PlantId == _context.CurrentPlantId)
            .Select(m => new MachineResponse(
                m.Id,
                m.Name,
                m.Code,
                m.WorkCenter.Name
            ))
            .ToListAsync(cancellationToken);

        return Result<List<MachineResponse>>.Success(machines);
    }
}
