namespace FrontalService.Communication.SignalR
{
    public interface IClientNotificationsHolder
    {
        string Resolve<TMessage>(TMessage message);
    }
}