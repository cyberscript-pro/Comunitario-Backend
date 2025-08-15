using Microsoft.AspNetCore.SignalR;

namespace Comunitario.Infrastructure.Common;

public class AlertHub : Hub
{
    public async Task SendAlert(string title, string message)
    {
        await Clients.All.SendAsync("ReceiveAlert",  title, message);
    }

    public async Task SendAlertGroup(string title, string message, string groupName)
    {
        await Clients.Group(groupName).SendAsync("ReceiveAlert",  title, message);
    }

    public override async Task OnConnectedAsync()
    {
        Console.WriteLine($"Cliente conectado: {Context.ConnectionId}");
        await base.OnConnectedAsync();
    }
}