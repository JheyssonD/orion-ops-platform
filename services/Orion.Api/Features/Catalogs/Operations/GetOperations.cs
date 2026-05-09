using MediatR;
using Microsoft.EntityFrameworkCore;
using Orion.Domain.Aggregates.Catalogs;
using Orion.Infrastructure.Persistence;
using Orion.Domain.Common;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Orion.Api.Features.Catalogs.Operations;

public record GetOperationsQuery() : IRequest<Result<List<OperationDto>>>;

public record OperationDto(string Id, string Name, string Code, double StandardTimeInMinutes);

public class GetOperationsHandler : IRequestHandler<GetOperationsQuery, Result<List<OperationDto>>>
{
    private readonly OrionDbContext _context;

    public GetOperationsHandler(OrionDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<OperationDto>>> Handle(GetOperationsQuery request, CancellationToken cancellationToken)
    {
        var operations = await _context.Operations
            .Select(o => new OperationDto(
                o.Id.ToString(),
                o.Name,
                o.Code,
                o.StandardTimeInMinutes))
            .ToListAsync(cancellationToken);

        return Result.Success(operations);
    }
}
