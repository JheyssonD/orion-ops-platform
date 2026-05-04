using Orion.Domain.Common;
using System;

namespace Orion.Domain.Aggregates.Production.Events;

public record DowntimeStartedEvent(Guid TenantId, Guid MachineId, Guid ReasonId) : IDomainEvent;
