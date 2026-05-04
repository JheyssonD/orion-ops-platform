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

public record StartDowntimeCommand(Guid MachineId, Guid ReasonId) : IRequest<Result<Guid>>;

public class StartDowntimeHandler : IRequestHandler<StartDowntimeCommand, Result<Guid>>
{
    private readonly OrionDbContext _context;
    private readonly ITenantProvider _tenantProvider;

    public StartDowntimeHandler(OrionDbContext context, ITenantProvider tenantProvider)
    {
        _context = context;
        _tenantProvider = tenantProvider;
    }

    public async Task<Result<Guid>> Handle(StartDowntimeCommand request, CancellationToken cancellationToken)
    {
        // 1. Check if machine is already in downtime
        var activeDowntime = await _context.DowntimeEvents
            .AnyAsync(d => d.MachineId == request.MachineId && d.EndTime == null, cancellationToken);

        if (activeDowntime) 
            return Result<Guid>.Failure(new Error("Downtime.AlreadyActive", "Machine is already in downtime."));

        var downtime = DowntimeEvent.Create(_tenantProvider.TenantId, request.MachineId, request.ReasonId);

        await _context.DowntimeEvents.AddAsync(downtime, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(downtime.Id);
    }
}
