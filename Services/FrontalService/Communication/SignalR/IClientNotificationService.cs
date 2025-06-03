
namespace FrontalService.Communication.SignalR
{

    public interface IClientNotificationService<TMessage>
    {
        Task NotifyClientsAsync(string methodName, TMessage message);
    }
}