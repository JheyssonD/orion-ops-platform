using Microsoft.EntityFrameworkCore;
using Orion.Domain.Aggregates.Catalogs;
using System;
using System.Threading.Tasks;

namespace Orion.Infrastructure.Persistence.Seeders;

public class DbSeeder
{
    private readonly OrionDbContext _context;

    public DbSeeder(OrionDbContext context)
    {
        _context = context;
    }

    public async Task SeedTenantDataAsync(Guid tenantId)
    {
        // Check if data already exists to avoid duplicates
        if (await _context.WorkCenters.AnyAsync()) return;

        var mainWorkCenter = WorkCenter.Create(tenantId, "Planta Principal", "Centro de trabajo primario");
        await _context.WorkCenters.AddAsync(mainWorkCenter);

        var machine1 = Machine.Create(tenantId, "Inyectora 01", "INJ-01", mainWorkCenter.Id);
        var machine2 = Machine.Create(tenantId, "Inyectora 02", "INJ-02", mainWorkCenter.Id);
        await _context.Machines.AddRangeAsync(machine1, machine2);

        var shift = Shift.Create(tenantId, "Turno Mañana", new TimeSpan(6, 0, 0), new TimeSpan(14, 0, 0));
        await _context.Shifts.AddAsync(shift);

        await _context.SaveChangesAsync();
    }
}
