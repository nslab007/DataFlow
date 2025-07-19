using Microsoft.AspNetCore.SignalR;
namespace FrontalService.Communication.SignalR;
public class ClientNotificationService<THub> : IClientNotificationService where THub : Hub
{
    private readonly IHubContext<THub> hubContext;
    private readonly IClientNotificationsHolder clientNotificationsHolder;

    public ClientNotificationService(
        IHubContext<THub> hubContext, 
        IClientNotificationsHolder clientNotificationsHolder)
    {
        this.hubContext = hubContext;
        this.clientNotificationsHolder = clientNotificationsHolder;
    }

    public async Task NotifyClientAsync<TMessage>(TMessage message)
    {
        var methodName = clientNotificationsHolder.Resolve(message);
        if (message == null)
        {
            await hubContext.Clients.All.SendAsync(methodName);
        }
        else
        {
            await hubContext.Clients.All.SendAsync(methodName, message);
        }
    }   
}

