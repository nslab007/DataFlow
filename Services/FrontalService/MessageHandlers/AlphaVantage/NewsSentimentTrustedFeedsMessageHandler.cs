using DataCollectionService.Models.Vantage;
using FrontalService.Communication.SignalR;
using Kafka.Consumer.Handler;
using Microsoft.Extensions.DependencyInjection;
using Models.Resources.AlphaVantage;

namespace FrontalService.MessageHandlers.AlphaVantage
{
    /* 
     Use List<Feed> instead of IEnumerable<Feed> because confluent.kafka don't understande abstract types 
     If an abstract type is used, the deserialization will fail, and a custom deserializer will be needed.
     */
    public class NewsSentimentTrustedFeedsMessageHandler : IMessageHandler<List<NewsSentimentFeedResource>>
    {
        private readonly IServiceScopeFactory serviceScopeFactory;

        public NewsSentimentTrustedFeedsMessageHandler(IServiceScopeFactory serviceScopeFactory)
        {
            this.serviceScopeFactory = serviceScopeFactory;
        }
        public async Task HandleMessageAsync(List<NewsSentimentFeedResource> message, CancellationToken cancellationToken)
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
            using var scope = serviceScopeFactory.CreateScope();
            var clientNotificationService = scope.ServiceProvider.GetRequiredService<IClientNotificationService<NewsSentimentFeedResource>>();
            foreach (var feed in feeds)
            {
                Console.WriteLine($"[FRONTAL] Publish one message to the client.");
                await clientNotificationService.NotifyClientsAsync("ReceiveNewsFeedUpdate", feed);
            }
        }
    }
}
