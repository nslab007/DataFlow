
namespace FrontalService.Communication.SignalR;
public interface IClientNotificationService
{
    Task NotifyClientAsync<TMessage>(TMessage message);
}