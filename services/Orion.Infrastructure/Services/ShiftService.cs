using Microsoft.EntityFrameworkCore;
using Orion.Domain.Aggregates.Catalogs;
using Orion.Infrastructure.Persistence;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Orion.Infrastructure.Services;

public interface IShiftService
{
    Task<Shift?> GetCurrentShiftAsync(Guid tenantId);
}

public class ShiftService : IShiftService
{
    private readonly OrionDbContext _context;

    public ShiftService(OrionDbContext context)
    {
        _context = context;
    }

    public async Task<Shift?> GetCurrentShiftAsync(Guid tenantId)
    {
        var now = DateTime.UtcNow;
        var currentTime = now.TimeOfDay;
        var currentDay = now.DayOfWeek;

        var shifts = await _context.Shifts
            .Where(s => s.TenantId == tenantId && s.IsActive)
            .ToListAsync();

        foreach (var shift in shifts)
        {
            if (!IsDayActive(shift, currentDay)) continue;

            if (shift.StartTime <= shift.EndTime)
            {
                if (currentTime >= shift.StartTime && currentTime <= shift.EndTime)
                    return shift;
            }
            else
            {
                // Overnight shift (e.g. 22:00 to 06:00)
                if (currentTime >= shift.StartTime || currentTime <= shift.EndTime)
                    return shift;
            }
        }

        return null;
    }

    private bool IsDayActive(Shift shift, DayOfWeek day)
    {
        return day switch
        {
            DayOfWeek.Monday => shift.Monday,
            DayOfWeek.Tuesday => shift.Tuesday,
            DayOfWeek.Wednesday => shift.Wednesday,
            DayOfWeek.Thursday => shift.Thursday,
            DayOfWeek.Friday => shift.Friday,
            DayOfWeek.Saturday => shift.Saturday,
            DayOfWeek.Sunday => shift.Sunday,
            _ => false
        };
    }
}
