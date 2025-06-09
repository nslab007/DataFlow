
namespace FrontalService.Communication.SignalR
{

    public interface IClientNotificationService
    {
        Task NotifyForNewsSentimentNewFeedAsync<TMessage>(TMessage message);
        Task NotifyForFeedsCounterUpdateAsync<TMessage>(TMessage message);
    }
}