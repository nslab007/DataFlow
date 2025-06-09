using Microsoft.AspNetCore.SignalR;

namespace FrontalService.Communication.SignalR
{
    public class ClientNotificationService<THub> : IClientNotificationService where THub : Hub
    {
        const string NEW_FEED_UPDATE_METHOD = "ReceiveNewsFeedUpdate";
        const string FEEDS_COUNTER_UPDATE_METHOD = "ReceiveStatisticsCounterUpdate";

        private readonly IHubContext<THub> hubContext;
        public ClientNotificationService(IHubContext<THub> hubContext)
        {
            this.hubContext = hubContext;
        }

        public async Task NotifyForNewsSentimentNewFeedAsync<TMessage>(TMessage message)
        {
            if (message == null)
            {
                await hubContext.Clients.All.SendAsync(NEW_FEED_UPDATE_METHOD);
            }
            else
            {
                await hubContext.Clients.All.SendAsync(NEW_FEED_UPDATE_METHOD, message);
            }
        }

        public async Task NotifyForFeedsCounterUpdateAsync<TMessage>(TMessage message)
        {

            if (message == null)
            {
                await hubContext.Clients.All.SendAsync(FEEDS_COUNTER_UPDATE_METHOD);
            }
            else
            {
                await hubContext.Clients.All.SendAsync(FEEDS_COUNTER_UPDATE_METHOD, message);
            }
        }
    }
}
