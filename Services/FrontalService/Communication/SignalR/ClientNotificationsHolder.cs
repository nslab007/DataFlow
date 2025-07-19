using Models.Resources.AlphaVantage;

namespace FrontalService.Communication.SignalR
{
    public class ClientNotificationsHolder : IClientNotificationsHolder
    {
        const string NEW_FEED_UPDATE_METHOD = "ReceiveNewsFeedUpdate";
        const string SENTIMENT_COUNTER_UPDATE_METHOD = "ReceiveStatisticsCounterUpdate";
        const string TICKER_COUNTER_UPDATE_METHOD = "ReceiveTickerCounterUpdate";

        private readonly Dictionary<Type, string> ClientNotifications = new()
        {
            { typeof(NewsSentimentFeedResource), NEW_FEED_UPDATE_METHOD },
            { typeof(FeedsSentimentCounterResource), SENTIMENT_COUNTER_UPDATE_METHOD },
            { typeof(CounterPerTickerResource), TICKER_COUNTER_UPDATE_METHOD }
        };

        public string Resolve<TMessage>(TMessage message)
        {
            if (ClientNotifications.TryGetValue(typeof(TMessage), out var methodName))
            {
                return methodName;
            }
            else
            {
                throw new InvalidOperationException($"No notification method defined for message type {typeof(TMessage).Name}.");
            }
        }
    }
}
