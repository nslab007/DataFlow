using Kafka.Consumer.Handler;
using Models.Resources.AlphaVantage;
namespace FrontalService.MessageHandlers.AlphaVantage
{
    public class StatisticsUpdateMessageHandler : IMessageHandler<List<NewsSentimentFeedResource>>
    {
        public async Task HandleMessageAsync(List<NewsSentimentFeedResource> message, CancellationToken cancellationToken)
        {
            foreach (var feed in message)
            {
                Console.WriteLine($"[FRONTAL] Received STAT feed: {feed.Title} from {feed.Source}");
            }
            await Task.CompletedTask;
        }
    }
}
