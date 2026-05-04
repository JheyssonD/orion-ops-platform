using MediatR;
using Orion.Domain.Abstractions;
using Orion.Domain.Aggregates.Catalogs;
using Orion.Domain.Common;
using Orion.Infrastructure.Persistence;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Orion.Api.Features.Catalogs.WorkCenters;

public record CreateWorkCenterCommand(string Name, string? Description) : IRequest<Result<Guid>>;

public class CreateWorkCenterHandler : IRequestHandler<CreateWorkCenterCommand, Result<Guid>>
{
    private readonly OrionDbContext _context;
    private readonly ITenantProvider _tenantProvider;

    public CreateWorkCenterHandler(OrionDbContext context, ITenantProvider tenantProvider)
    {
        _context = context;
        _tenantProvider = tenantProvider;
    }

    public async Task<Result<Guid>> Handle(CreateWorkCenterCommand request, CancellationToken cancellationToken)
    {
        var workCenter = WorkCenter.Create(_tenantProvider.TenantId, request.Name, request.Description);

        await _context.WorkCenters.AddAsync(workCenter, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(workCenter.Id);
    }
}
