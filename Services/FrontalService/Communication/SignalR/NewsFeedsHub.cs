using Microsoft.AspNetCore.SignalR;
using Models.Resources.AlphaVantage;

namespace FrontalService.Communication.SignalR
{
    public class NotificationHub : Hub
    {
        public async Task SendNewsFeedUpdate(NewsSentimentFeedResource newFeed)
        {
            await Clients.All.SendAsync("ReceiveNewsFeedUpdate", newFeed);
        }

        public override Task OnConnectedAsync()
        {
            Console.WriteLine($"Client connected: {Context.ConnectionId}");
            return base.OnConnectedAsync();
        }

        public override Task OnDisconnectedAsync(Exception? exception)
        {
            Console.WriteLine($"Client disconnected: {Context.ConnectionId}");
            return base.OnDisconnectedAsync(exception);
        }
    }
}
