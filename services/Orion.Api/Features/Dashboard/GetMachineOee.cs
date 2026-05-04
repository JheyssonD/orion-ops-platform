using MediatR;
using Microsoft.EntityFrameworkCore;
using Orion.Domain.Aggregates.Production;
using Orion.Domain.Common;
using Orion.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Orion.Api.Features.Dashboard;

public record GetMachineOeeQuery(Guid MachineId, DateTime From, DateTime To) : IRequest<Result<OeeResponse>>;

public record OeeResponse(
    double Availability, 
    double Performance, 
    double Quality, 
    double Oee,
    TimeSpan TotalTime,
    TimeSpan Downtime,
    double TotalProduced,
    double TotalScrap);

public class GetMachineOeeHandler : IRequestHandler<GetMachineOeeQuery, Result<OeeResponse>>
{
    private readonly OrionDbContext _context;

    public GetMachineOeeHandler(OrionDbContext context)
    {
        _context = context;
    }

    public async Task<Result<OeeResponse>> Handle(GetMachineOeeQuery request, CancellationToken cancellationToken)
    {
        // 1. Fetch Downtime
        var downtimeEvents = await _context.DowntimeEvents
            .Include(d => d.DowntimeReasonId) // Need to join to know if planned or not, but let's simplify for now
            .Where(d => d.MachineId == request.MachineId && d.StartTime >= request.From && d.StartTime <= request.To)
            .ToListAsync(cancellationToken);

        // Calculate total downtime (only unplanned for OEE Availability)
        // For simplicity in this slice, we assume all reported downtime is Unplanned loss
        var totalDowntimeMinutes = downtimeEvents.Sum(d => d.DurationInMinutes ?? 0);
        var totalDowntime = TimeSpan.FromMinutes(totalDowntimeMinutes);

        // 2. Fetch Production
        var operations = await _context.OrderOperations
            .Where(o => o.WorkCenterId == request.MachineId && o.ActualStartTime >= request.From && o.ActualStartTime <= request.To)
            .ToListAsync(cancellationToken);

        var totalProduced = operations.Sum(o => o.QuantityOk + o.QuantityScrap);
        var totalScrap = operations.Sum(o => o.QuantityScrap);
        var totalOk = operations.Sum(o => o.QuantityOk);

        // 3. OEE Math
        var totalTime = request.To - request.From;
        var totalTimeMinutes = totalTime.TotalMinutes;

        // Availability = (Total Time - Downtime) / Total Time
        var availability = totalTimeMinutes > 0 ? (totalTimeMinutes - totalDowntimeMinutes) / totalTimeMinutes : 0;

        // Quality = Pieces OK / Total Produced
        var quality = totalProduced > 0 ? totalOk / totalProduced : 0;

        // Performance = (Total Produced * Std Time) / (Total Time - Downtime)
        var totalIdealTimeMinutes = operations.Sum(o => (o.QuantityOk + o.QuantityScrap) * o.StandardTime);
        var operatingTimeMinutes = totalTimeMinutes - totalDowntimeMinutes;
        var performance = operatingTimeMinutes > 0 ? totalIdealTimeMinutes / operatingTimeMinutes : 0;

        // Cap performance at 1.0 (some workers are faster than std, but OEE capped at 100% usually for simple dashboards)
        if (performance > 1.0) performance = 1.0;

        var oee = availability * performance * quality;

        return Result<OeeResponse>.Success(new OeeResponse(
            availability * 100,
            performance * 100,
            quality * 100,
            oee * 100,
            totalTime,
            totalDowntime,
            totalProduced,
            totalScrap));
    }
}
