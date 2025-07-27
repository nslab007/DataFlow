using FrontalService.Communication.SignalR;
using Kafka.Consumer.Handler;
using Models.Resources.AlphaVantage;
namespace FrontalService.MessageHandlers.AlphaVantage.Statistics
{
    public class SentimentCounterMessageHandler(
        IClientNotificationService clientNotificationService,
        ILogger<SentimentCounterMessageHandler> logger) 
        : IMessageHandler<List<FeedsSentimentCounterResource>>
    {
        public async Task HandleMessageAsync(List<FeedsSentimentCounterResource> message, CancellationToken cancellationToken)
        {
            foreach (var counterUdpate in message)
            {
                logger.LogDebug($"Received STAT {message}");
                await clientNotificationService.NotifyClientAsync(counterUdpate);
                logger.LogDebug($"Sent STAT to websocket : {message}");
            }
            await Task.CompletedTask;
        }
    }
}
