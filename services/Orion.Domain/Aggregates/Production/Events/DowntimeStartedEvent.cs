using Orion.Domain.Common;
using System;

namespace Orion.Domain.Aggregates.Production.Events;

public record DowntimeStartedEvent(Guid PlantId, Guid MachineId, Guid ReasonId) : IDomainEvent;
