using Orion.Domain.Common;
using System;

namespace Orion.Domain.Aggregates.Production;

public enum DowntimeCategory
{
    Planned = 0,
    Unplanned = 1
}

public class DowntimeReason : BaseEntity
{
    private DowntimeReason(Guid id, Guid PlantId, string name, string code, DowntimeCategory category) 
        : base(id, PlantId)
    {
        Name = name;
        Code = code;
        Category = category;
    }

    private DowntimeReason() { }

    public string Name { get; private set; } = null!;
    public string Code { get; private set; } = null!;
    public DowntimeCategory Category { get; private set; }

    public static DowntimeReason Create(Guid PlantId, string name, string code, DowntimeCategory category)
    {
        return new DowntimeReason(Guid.NewGuid(), PlantId, name, code, category);
    }
}

public class DowntimeEvent : AggregateRoot
{
    private DowntimeEvent(Guid id, Guid PlantId, Guid machineId, Guid downtimeReasonId, DateTime startTime) 
        : base(id, PlantId)
    {
        MachineId = machineId;
        DowntimeReasonId = downtimeReasonId;
        StartTime = startTime;
    }

    private DowntimeEvent() { }

    public Guid MachineId { get; private set; }
    public Guid DowntimeReasonId { get; private set; }
    public DateTime StartTime { get; private set; }
    public DateTime? EndTime { get; private set; }
    public double? DurationInMinutes => EndTime.HasValue ? (EndTime.Value - StartTime).TotalMinutes : null;

    public static DowntimeEvent Create(Guid PlantId, Guid machineId, Guid downtimeReasonId)
    {
        var downtime = new DowntimeEvent(Guid.NewGuid(), PlantId, machineId, downtimeReasonId, DateTime.UtcNow);
        downtime.AddDomainEvent(new Events.DowntimeStartedEvent(PlantId, machineId, downtimeReasonId));
        return downtime;
    }

    public void End()
    {
        if (EndTime.HasValue) throw new InvalidOperationException("Downtime event already ended.");
        EndTime = DateTime.UtcNow;
    }
}
