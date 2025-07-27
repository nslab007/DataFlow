using FrontalService.Communication.SignalR;
using Kafka.Consumer.Handler;
using Models.Resources.AlphaVantage;
namespace FrontalService.MessageHandlers.AlphaVantage.Statistics;
public class TickerCounterMessageHandler(
    IClientNotificationService clientNotificationService,
    ILogger<TickerCounterMessageHandler> logger)
    : IMessageHandler<List<CounterPerTickerResource>>
{
    public async Task HandleMessageAsync(List<CounterPerTickerResource> message, CancellationToken cancellationToken)
    {
        foreach (var counterUpdate in message)
        {
            logger.LogDebug($"Ticker counter Received STAT {message}");
            await clientNotificationService.NotifyClientAsync(counterUpdate);
            logger.LogDebug($"STAT Ticker counter sent to websocket : {message}");
        }
    }
}

