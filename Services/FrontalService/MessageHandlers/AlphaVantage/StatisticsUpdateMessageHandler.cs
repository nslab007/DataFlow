using FrontalService.Communication.SignalR;
using Kafka.Consumer.Handler;
using Models.Resources.AlphaVantage;
namespace FrontalService.MessageHandlers.AlphaVantage
{
    public class StatisticsUpdateMessageHandler : IMessageHandler<List<FeedsSentimentCounterResource>>
    {
        private readonly IServiceScopeFactory serviceScopeFactory;
        public StatisticsUpdateMessageHandler(IServiceScopeFactory serviceScopeFactory)
        {
            this.serviceScopeFactory = serviceScopeFactory;
        }
        public async Task HandleMessageAsync(List<FeedsSentimentCounterResource> message, CancellationToken cancellationToken)
        {
            using var scope = serviceScopeFactory.CreateScope();
            var notificationService = scope.ServiceProvider.GetRequiredService<IClientNotificationService>();
            foreach (var counterUdpate in message)
            {
                Console.WriteLine($"[FRONTAL] <-> STAT Received STAT {message}");
                await notificationService.NotifyForFeedsCounterUpdateAsync(counterUdpate);
                Console.WriteLine($"[FRONTAL] <-> STAT sent to websocket.");
            }
            await Task.CompletedTask;
        }
    }
}
