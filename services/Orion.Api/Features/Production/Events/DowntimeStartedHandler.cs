using MediatR;
using Microsoft.AspNetCore.SignalR;
using Orion.Api.Hubs;
using Orion.Domain.Aggregates.Production;
using Orion.Domain.Aggregates.Production.Events;
using Orion.Infrastructure.Persistence;
using System.Threading;
using System.Threading.Tasks;

namespace Orion.Api.Features.Production.Events;

public class DowntimeStartedHandler : INotificationHandler<DowntimeStartedEvent>
{
    private readonly OrionDbContext _context;
    private readonly IHubContext<ProductionHub> _hubContext;

    public DowntimeStartedHandler(OrionDbContext context, IHubContext<ProductionHub> hubContext)
    {
        _context = context;
        _hubContext = hubContext;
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

        // Broadcast to Tenant Group
        await _hubContext.Clients.Group(notification.TenantId.ToString())
            .SendAsync("NewAlert", new { alert.Id, alert.Message, alert.Severity, alert.MachineId }, cancellationToken);
    }
}
