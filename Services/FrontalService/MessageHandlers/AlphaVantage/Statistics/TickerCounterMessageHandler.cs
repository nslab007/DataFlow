using FrontalService.Communication.SignalR;
using Kafka.Consumer.Handler;
using Models.Resources.AlphaVantage;
namespace FrontalService.MessageHandlers.AlphaVantage.Statistics;
public class TickerCounterMessageHandler(
    IClientNotificationService clientNotificationService)
    : IMessageHandler<List<CounterPerTickerResource>>
{
    public async Task HandleMessageAsync(List<CounterPerTickerResource> message, CancellationToken cancellationToken)
    {
        foreach (var counterUpdate in message)
        {
            Console.WriteLine($"[FRONTAL] <-> STAT Ticker counter Received STAT {counterUpdate}");
            await clientNotificationService.NotifyClientAsync(counterUpdate);
            Console.WriteLine($"[FRONTAL] <-> STAT Ticker counter sent to websocket.");
        }
    }
}

