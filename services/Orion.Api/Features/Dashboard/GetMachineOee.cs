using MediatR;
using Microsoft.EntityFrameworkCore;
using Orion.Domain.Abstractions;
using Orion.Domain.Aggregates.Production;
using Orion.Domain.Common;
using Orion.Infrastructure.Persistence;
using Orion.Infrastructure.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Orion.Api.Features.Dashboard;

public record GetMachineOeeQuery(Guid MachineId, DateTime? From = null, DateTime? To = null) : IRequest<Result<OeeResponse>>;

public record ParetoItem(string Name, double Value);

public record OeeResponse(
    string MachineName,
    string CurrentShiftName,
    double Availability, 
    double Performance, 
    double Quality, 
    double Oee,
    TimeSpan TotalTime,
    TimeSpan Downtime,
    double TotalProduced,
    double TotalScrap,
    List<ParetoItem> TopDowntimeReasons,
    List<ParetoItem> TopDefects,
    string Status);

public class GetMachineOeeHandler : IRequestHandler<GetMachineOeeQuery, Result<OeeResponse>>
{
    private readonly OrionDbContext _context;
    private readonly IShiftService _shiftService;
    private readonly ITenantProvider _tenantProvider;

    public GetMachineOeeHandler(OrionDbContext context, IShiftService shiftService, ITenantProvider tenantProvider)
    {
        _context = context;
        _shiftService = shiftService;
        _tenantProvider = tenantProvider;
    }

    public async Task<Result<OeeResponse>> Handle(GetMachineOeeQuery request, CancellationToken cancellationToken)
    {
        var from = request.From;
        var to = request.To;
        string shiftName = "Rango Manual";

        // 1. Smart Shift Detection
        if (!from.HasValue || !to.HasValue)
        {
            var currentShift = await _shiftService.GetCurrentShiftAsync(_tenantProvider.TenantId);
            if (currentShift != null)
            {
                shiftName = currentShift.Name;
                var now = DateTime.UtcNow.Date;
                from = now.Add(currentShift.StartTime);
                to = now.Add(currentShift.EndTime);
                if (to < from) to = to.Value.AddDays(1); // Overnight
            }
            else
            {
                from = DateTime.UtcNow.AddHours(-8);
                to = DateTime.UtcNow;
            }
        }

        var machine = await _context.Machines.FindAsync(new object[] { request.MachineId }, cancellationToken);
        if (machine == null) return Result<OeeResponse>.Failure(new Error("Machine.NotFound", "Machine not found."));

        // 2. Fetch Data
        var downtimeEvents = await _context.DowntimeEvents
            .Where(d => d.MachineId == request.MachineId && d.StartTime >= from && d.StartTime <= to)
            .ToListAsync(cancellationToken);

        var operations = await _context.OrderOperations
            .Where(o => o.WorkCenterId == request.MachineId && o.ActualStartTime >= from && o.ActualStartTime <= to)
            .ToListAsync(cancellationToken);

        // 3. Paretos
        var downtimeReasons = await _context.DowntimeReasons.ToDictionaryAsync(r => r.Id, r => r.Name, cancellationToken);
        var topDowntime = downtimeEvents
            .GroupBy(d => d.DowntimeReasonId)
            .Select(g => new ParetoItem(downtimeReasons.GetValueOrDefault(g.Key, "Desconocido"), g.Sum(x => x.DurationInMinutes ?? 0)))
            .OrderByDescending(x => x.Value)
            .Take(5)
            .ToList();

        var defectCodes = await _context.DefectCodes.ToDictionaryAsync(d => d.Id, d => d.Name, cancellationToken);
        var scrapReports = await _context.ScrapReports
            .Where(s => operations.Select(o => o.Id).Contains(s.OrderOperationId))
            .ToListAsync(cancellationToken);

        var topDefects = scrapReports
            .GroupBy(s => s.DefectCodeId)
            .Select(g => new ParetoItem(defectCodes.GetValueOrDefault(g.Key, "Desconocido"), g.Sum(x => x.Quantity)))
            .OrderByDescending(x => x.Value)
            .Take(5)
            .ToList();

        // 4. OEE Math
        var totalDowntimeMinutes = downtimeEvents.Sum(d => d.DurationInMinutes ?? 0);
        var totalProduced = operations.Sum(o => o.QuantityOk + o.QuantityScrap);
        var totalOk = operations.Sum(o => o.QuantityOk);
        var totalTimeMinutes = (to.Value - from.Value).TotalMinutes;

        var availability = totalTimeMinutes > 0 ? (totalTimeMinutes - totalDowntimeMinutes) / totalTimeMinutes : 0;
        var quality = totalProduced > 0 ? totalOk / totalProduced : 0;
        
        var totalIdealTimeMinutes = operations.Sum(o => (o.QuantityOk + o.QuantityScrap) * o.StandardTime);
        var operatingTimeMinutes = totalTimeMinutes - totalDowntimeMinutes;
        var performance = operatingTimeMinutes > 0 ? totalIdealTimeMinutes / operatingTimeMinutes : 0;
        if (performance > 1.0) performance = 1.0;

        var oee = availability * performance * quality;

        // 5. Live Status
        var isDown = await _context.DowntimeEvents.AnyAsync(d => d.MachineId == request.MachineId && d.EndTime == null, cancellationToken);
        var status = isDown ? "Down" : (operations.Any(o => o.Status == OperationStatus.InProgress) ? "Running" : "Idle");

        return Result<OeeResponse>.Success(new OeeResponse(
            machine.Name,
            shiftName,
            Math.Round(availability * 100, 2),
            Math.Round(performance * 100, 2),
            Math.Round(quality * 100, 2),
            Math.Round(oee * 100, 2),
            TimeSpan.FromMinutes(totalTimeMinutes),
            TimeSpan.FromMinutes(totalDowntimeMinutes),
            totalProduced,
            totalProduced - totalOk,
            topDowntime,
            topDefects,
            status));
    }
}
