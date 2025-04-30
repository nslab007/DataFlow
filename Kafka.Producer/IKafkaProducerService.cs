namespace Kafka.Producer
{
    public interface IKafkaProducerService<T>
    {
        Task SendAsync(T message, CancellationToken cancellationToken);
    }
}