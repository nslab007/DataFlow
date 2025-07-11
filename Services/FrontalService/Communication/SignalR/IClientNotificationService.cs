
namespace FrontalService.Communication.SignalR
{

    public interface IClientNotificationService
    {
        Task NotifyForNewsSentimentNewFeedAsync<TMessage>(TMessage message);
        Task NotifyForSentimentCounterUpdateAsync<TMessage>(TMessage message);
        Task NotifyForTickerCounterUpdateAsync<TMessage>(TMessage message);
    }
}