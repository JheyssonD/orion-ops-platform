using MediatR;
using Orion.Domain.Aggregates.Production;
using Orion.Domain.Aggregates.Production.Events;
using Orion.Infrastructure.Persistence;
using System.Threading;
using System.Threading.Tasks;

namespace Orion.Api.Features.Production.Events;

public class DowntimeStartedHandler : INotificationHandler<DowntimeStartedEvent>
{
    private readonly OrionDbContext _context;

    public DowntimeStartedHandler(OrionDbContext context)
    {
        _context = context;
    }

    public async Task Handle(DowntimeStartedEvent notification, CancellationToken cancellationToken)
    {
        var alert = Alert.Create(
            notification.TenantId,
            $"Máquina detenida. Se requiere atención inmediata.",
            AlertSeverity.Critical,
            notification.MachineId);

        await _context.Alerts.AddAsync(alert, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
