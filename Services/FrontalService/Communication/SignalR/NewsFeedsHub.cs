using Microsoft.AspNetCore.SignalR;
using Models.Resources.AlphaVantage;

namespace FrontalService.Communication.SignalR
{
    public class NotificationHub : Hub
    {
        private readonly ILogger<NotificationHub> logger;

        public NotificationHub(ILogger<NotificationHub> logger)
        {
            this.logger = logger;
        }
        public override Task OnConnectedAsync()
        {
            logger.LogInformation($"Client connected: {Context.ConnectionId}");
            return base.OnConnectedAsync();
        }

        public override Task OnDisconnectedAsync(Exception? exception)
        {
            logger.LogWarning(exception, $"Client disconnected: {Context.ConnectionId}");
            return base.OnDisconnectedAsync(exception);
        }
    }
}
