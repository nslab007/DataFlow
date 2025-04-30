using Confluent.Kafka;
using Kafka.Shared.Settings;
using Microsoft.Extensions.Options;

namespace Kafka.Producer
{
    public class KafkaProducerService<T> : IKafkaProducerService<T>
    {
        private IProducer<string, T> producer;
        private string _topic;
        private string _group;

        public KafkaProducerService(IOptions<KafkaProducerSettings> options)
        {
            var kafkaProducerSettings = options.Value;
            var configuration = new ProducerConfig
            {
                BootstrapServers = kafkaProducerSettings.BootstrapServers,
                Acks = Acks.All                
            };
            _topic = kafkaProducerSettings.TopicName;
            _group = kafkaProducerSettings.GroupId;

            producer = new ProducerBuilder<string, T>(configuration).Build();
        }

        public async Task SendAsync(T message, CancellationToken cancellationToken)
        {
            await producer.ProduceAsync(_topic, new Message<string, T> { Value = message }, cancellationToken);
        }
    }
}
