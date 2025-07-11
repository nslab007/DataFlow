using FrontalService.Communication.SignalR;
using Kafka.Consumer.Handler;
using Models.Resources.AlphaVantage;
namespace FrontalService.MessageHandlers.AlphaVantage.Statistics
{
    public class SentimentCounterMessageHandler : IMessageHandler<List<FeedsSentimentCounterResource>>
    {
        private readonly IServiceScopeFactory serviceScopeFactory;
        public SentimentCounterMessageHandler(IServiceScopeFactory serviceScopeFactory)
        {
            this.serviceScopeFactory = serviceScopeFactory;
        }
        public async Task HandleMessageAsync(List<FeedsSentimentCounterResource> message, CancellationToken cancellationToken)
        {
            await using var scope = serviceScopeFactory.CreateAsyncScope();
            var notificationService = scope.ServiceProvider.GetRequiredService<IClientNotificationService>();
            foreach (var counterUdpate in message)
            {
                Console.WriteLine($"[FRONTAL] <-> STAT Received STAT {message}");
                await notificationService.NotifyForSentimentCounterUpdateAsync(counterUdpate);
                Console.WriteLine($"[FRONTAL] <-> STAT sent to websocket.");
            }
            await Task.CompletedTask;
        }
    }
}
