using Kafka.Consumer.Handler;
using Models.Resources.AlphaVantage;
namespace StatisticsService.MessageHandlers.AlphaVantage
{
    public class NewsSentimentTrustedFeedsMessageHandler : IMessageHandler<List<NewsSentimentFeedResource>>
    {
        public async Task HandleMessageAsync(List<NewsSentimentFeedResource> message, CancellationToken cancellationToken)
        {
            foreach (var feed in message)
            {
                Console.WriteLine($"[STATISTICS] Received feed: {feed.Title} from {feed.Source}");
            }
            await Task.CompletedTask;
        }
    }
}
