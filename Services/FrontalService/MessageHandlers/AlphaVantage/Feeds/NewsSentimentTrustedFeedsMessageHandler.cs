using FrontalService.Communication.SignalR;
using Kafka.Consumer.Handler;
using Models.Resources.AlphaVantage;
namespace FrontalService.MessageHandlers.AlphaVantage.Feeds
{
    /* 
     Use List<Feed> instead of IEnumerable<Feed> because confluent.kafka don't understande abstract types 
     If an abstract type is used, the deserialization will fail, and a custom deserializer will be needed.
     */
    public class NewsSentimentTrustedFeedsMessageHandler(
        IClientNotificationService clientNotificationService,
        ILogger<NewsSentimentTrustedFeedsMessageHandler> logger) 
        : IMessageHandler<List<NewsSentimentFeedResource>>
    {
      
        public async Task HandleMessageAsync(List<NewsSentimentFeedResource> message, CancellationToken cancellationToken)
        {
            var feeds = message?.ToList();
            if (feeds == null)
            {
                logger.LogInformation($"Received null message.");
                return;
            }

            if (!feeds.Any())
            {
                logger.LogInformation($"Received empty message.");
                return;
            }

            logger.LogInformation($"Received message with {feeds.Count} items.");
            foreach (var feed in feeds)
            {
                logger.LogDebug($"Feed Title: {feed.Title}, TimePublished: {feed.TimePublished}");
                await clientNotificationService.NotifyClientAsync(feed);
            }
        }
    }
}
