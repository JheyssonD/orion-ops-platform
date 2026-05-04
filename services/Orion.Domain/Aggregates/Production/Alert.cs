using Orion.Domain.Common;
using System;

namespace Orion.Domain.Aggregates.Production;

public enum AlertSeverity
{
    Info = 0,
    Warning = 1,
    Critical = 2
}

public class Alert : AggregateRoot
{
    private Alert(
        Guid id, 
        Guid tenantId, 
        string message, 
        AlertSeverity severity, 
        Guid machineId, 
        Guid? productionOrderId) 
        : base(id, tenantId)
    {
        Message = message;
        Severity = severity;
        MachineId = machineId;
        ProductionOrderId = productionOrderId;
        Timestamp = DateTime.UtcNow;
        IsAcknowledged = false;
    }

    private Alert() { }

    public string Message { get; private set; } = null!;
    public AlertSeverity Severity { get; private set; }
    public Guid MachineId { get; private set; }
    public Guid? ProductionOrderId { get; private set; }
    public DateTime Timestamp { get; private set; }
    public bool IsAcknowledged { get; private set; }
    public DateTime? AcknowledgedAt { get; private set; }
    public string? AcknowledgedBy { get; private set; }

    public static Alert Create(
        Guid tenantId, 
        string message, 
        AlertSeverity severity, 
        Guid machineId, 
        Guid? productionOrderId = null)
    {
        return new Alert(Guid.NewGuid(), tenantId, message, severity, machineId, productionOrderId);
    }

    public void Acknowledge(string user)
    {
        if (IsAcknowledged) return;
        IsAcknowledged = true;
        AcknowledgedAt = DateTime.UtcNow;
        AcknowledgedBy = user;
    }
}
