using FrontalService.Communication.SignalR;
using Kafka.Consumer.Handler;
using Models.Resources.AlphaVantage;
namespace FrontalService.MessageHandlers.AlphaVantage.Statistics
{
    public class SentimentCounterMessageHandler(
        IClientNotificationService clientNotificationService) 
        : IMessageHandler<List<FeedsSentimentCounterResource>>
    {
        public async Task HandleMessageAsync(List<FeedsSentimentCounterResource> message, CancellationToken cancellationToken)
        {
            foreach (var counterUdpate in message)
            {
                Console.WriteLine($"[FRONTAL] <-> STAT Received STAT {message}");
                await clientNotificationService.NotifyClientAsync(counterUdpate);
                Console.WriteLine($"[FRONTAL] <-> STAT sent to websocket.");
            }
            await Task.CompletedTask;
        }
    }
}
