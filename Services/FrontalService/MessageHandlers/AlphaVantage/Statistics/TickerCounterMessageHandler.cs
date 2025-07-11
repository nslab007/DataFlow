using FrontalService.Communication.SignalR;
using Kafka.Consumer.Handler;
using Models.Resources.AlphaVantage;

namespace FrontalService.MessageHandlers.AlphaVantage.Statistics;

public class TickerCounterMessageHandler(
    IServiceScopeFactory serviceScopeFactory) 
    : IMessageHandler<List<CounterPerTickerResource>>
{
    public async Task HandleMessageAsync(List<CounterPerTickerResource> message, CancellationToken cancellationToken)
    {
        await using var scope = serviceScopeFactory.CreateAsyncScope();
        var notificationService = scope.ServiceProvider.GetRequiredService<IClientNotificationService>();
        foreach (var counterUpdate in message)
        {
            Console.WriteLine($"[FRONTAL] <-> STAT Ticker counter Received STAT {counterUpdate}");
            await notificationService.NotifyForTickerCounterUpdateAsync(counterUpdate);
            Console.WriteLine($"[FRONTAL] <-> STAT Ticker counter sent to websocket.");
        }
    }
}

