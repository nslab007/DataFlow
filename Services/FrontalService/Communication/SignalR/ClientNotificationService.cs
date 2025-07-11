using Microsoft.AspNetCore.SignalR;

namespace FrontalService.Communication.SignalR
{
    public class ClientNotificationService<THub> : IClientNotificationService where THub : Hub
    {
        const string NEW_FEED_UPDATE_METHOD = "ReceiveNewsFeedUpdate";
        const string SENTIMENT_COUNTER_UPDATE_METHOD = "ReceiveStatisticsCounterUpdate";
        const string TICKER_COUNTER_UPDATE_METHOD = "ReceiveTickerCounterUpdate";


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

        public async Task NotifyForSentimentCounterUpdateAsync<TMessage>(TMessage message)
        {
            if (message == null)
            {
                await hubContext.Clients.All.SendAsync(SENTIMENT_COUNTER_UPDATE_METHOD);
            }
            else
            {
                await hubContext.Clients.All.SendAsync(SENTIMENT_COUNTER_UPDATE_METHOD, message);
            }
        }

        public async Task NotifyForTickerCounterUpdateAsync<TMessage>(TMessage message)
        {
            if (message == null)
            {
                await hubContext.Clients.All.SendAsync(TICKER_COUNTER_UPDATE_METHOD);
            }
            else
            {
                await hubContext.Clients.All.SendAsync(TICKER_COUNTER_UPDATE_METHOD, message);
            }
        }
    }
}
    
