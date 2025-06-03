using Microsoft.AspNetCore.SignalR;

namespace FrontalService.Communication.SignalR
{
    public class ClientNotificationService<THub, TMessage> : IClientNotificationService<TMessage> where THub : Hub
    {
        private readonly IHubContext<THub> hubContext;
        public ClientNotificationService(IHubContext<THub> hubContext)
        {
            this.hubContext = hubContext;
        }

        public async Task NotifyClientsAsync(string methodName, TMessage message)
        {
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
}
