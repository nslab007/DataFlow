namespace Kafka.Producer
{
    public interface IKafkaProducerService<T>
    {
        void Send(T message);
        Task SendAsync(T message, CancellationToken cancellationToken);
    }
}