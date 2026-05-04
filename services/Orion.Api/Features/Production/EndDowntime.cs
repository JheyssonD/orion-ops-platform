using MediatR;
using Microsoft.EntityFrameworkCore;
using Orion.Domain.Common;
using Orion.Infrastructure.Persistence;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Orion.Api.Features.Production;

public record EndDowntimeCommand(Guid DowntimeId) : IRequest<Result>;

public class EndDowntimeHandler : IRequestHandler<EndDowntimeCommand, Result>
{
    private readonly OrionDbContext _context;

    public EndDowntimeHandler(OrionDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(EndDowntimeCommand request, CancellationToken cancellationToken)
    {
        var downtime = await _context.DowntimeEvents.FindAsync(new object[] { request.DowntimeId }, cancellationToken);

        if (downtime is null) return Result.Failure(new Error("Downtime.NotFound", "Downtime event not found."));

        try 
        {
            downtime.End();
            await _context.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (Exception ex)
        {
            return Result.Failure(new Error("Downtime.Error", ex.Message));
        }
    }
}
