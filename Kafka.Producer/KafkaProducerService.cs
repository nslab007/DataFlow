using Confluent.Kafka;
using Kafka.Shared;
using Kafka.Shared.Settings;
using Microsoft.Extensions.Options;

namespace Kafka.Producer
{
    public class KafkaProducerService<TMessage> : IKafkaProducerService<TMessage>, IDisposable
    {
        private readonly IProducer<string, TMessage> _producer;
        private readonly string _topic;
        private readonly string _group;

        public KafkaProducerService(string bootStrapServers, string topicName, string groupId)
        {
            CheckProducerConfigurations(bootStrapServers, topicName, groupId);
            var configuration = new ProducerConfig
            {
                BootstrapServers = bootStrapServers,
                Acks = Acks.All
            };
            _topic = topicName;
            _group = groupId;

            var producerBuilder = new ProducerBuilder<string, TMessage>(configuration);
            if (Helpers.IsClassAndNotString<TMessage>())
            {
                /* For classes, we need to specify specific serializer as Kafka producer isn't able to handle it */
                producerBuilder = producerBuilder.SetValueSerializer(new JsonSerializer<TMessage>());
            }

            _producer = producerBuilder.Build();
        }        

        public KafkaProducerService(
            IOptions<KafkaProducerSettings> options) : this(
                options.Value.BootstrapServers, 
                options.Value.TopicName, 
                options.Value.GroupId) { }

        public async Task SendAsync(TMessage message, CancellationToken cancellationToken)
        {
            try
            {
                await _producer.ProduceAsync(_topic, new Message<string, TMessage> { Value = message }, cancellationToken);
            }
            catch (Exception e)
            {
                Console.Error.WriteLine($"Error producing message: {e.Message}");
            }
        }

        public void Send(TMessage message)
        {
            try
            {
                _producer.Produce(_topic, new Message<string, TMessage> { Value = message });
            }
            catch (Exception e)
            {
                Console.Error.WriteLine($"Error producing message: {e.Message}");
            }
        }

        private static void CheckProducerConfigurations(string bootStrapServers, string topicName, string groupId)
        {
            if (string.IsNullOrWhiteSpace(bootStrapServers))
            {
                throw new ArgumentException("Bootstrap servers cannot be null or empty.", nameof(bootStrapServers));
            }

            if (string.IsNullOrWhiteSpace(topicName))
            {
                throw new ArgumentException("Topic name cannot be null or empty.", nameof(topicName));
            }

            if (string.IsNullOrWhiteSpace(groupId))
            {
                throw new ArgumentException("Group ID cannot be null or empty.", nameof(groupId));
            }
        }

        public void Dispose()
        {
            _producer?.Dispose();
        }
    }
}
