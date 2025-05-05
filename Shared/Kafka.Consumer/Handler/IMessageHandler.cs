namespace Kafka.Consumer.Handler
{
    public interface IMessageHandler<TMessage>
    {
        Task HandleMessageAsync(TMessage message, CancellationToken cancellationToken);
    }
}
