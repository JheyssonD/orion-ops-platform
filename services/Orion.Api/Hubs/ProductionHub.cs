using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace Orion.Api.Hubs;

[Authorize]
public class ProductionHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        var PlantId = Context.User?.FindFirst("tenant_id")?.Value;
        if (!string.IsNullOrEmpty(PlantId))
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, PlantId);
        }
        await base.OnConnectedAsync();
    }
}
