using DataCollectionService.Models.Vantage;
using Kafka.Consumer.Handler;

namespace FrontalService.MessageHandlers.AlphaVantage
{
    /* 
     Use List<Feed> instead of IEnumerable<Feed> because confluent.kafka don't understande abstract types 
     If an abstract type is used, the deserialization will fail, and a custom deserializer will be needed.
     */
    public class NewsSentimentTrustedFeedsMessageHandler : IMessageHandler<List<Feed>>
    {
        public async Task HandleMessageAsync(List<Feed> message, CancellationToken cancellationToken)
        {
            var feeds = message?.ToList();
            if (feeds == null)
            {
                Console.WriteLine($"[FRONTAL] Received null message.");
                return;
            }

            if (!feeds.Any())
            {
                Console.WriteLine($"[FRONTAL] Received empty message.");
                return;
            }

            Console.WriteLine($"[FRONTAL] Received message with {feeds.Count} items.");

            // TODO push in websocket/signalR
            await Task.CompletedTask;
        }
    }
}
