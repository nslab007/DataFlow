using Confluent.Kafka;
using Kafka.Shared;
using Kafka.Shared.Settings;
using Microsoft.Extensions.Options;

namespace Kafka.Producer
{
    public class KafkaProducerService<TMessage> : IKafkaProducerService<TMessage>
    {
        private IProducer<string, TMessage> producer;
        private string _topic;
        private string _group;

        public KafkaProducerService(string bootStrapServers, string topicName, string groupId)
        {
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
                producerBuilder = producerBuilder.SetValueSerializer(new JsonSerializer<TMessage>());
            }

            producer = producerBuilder.Build();
        }

        public KafkaProducerService(IOptions<KafkaProducerSettings> options)
            : this(options.Value.BootstrapServers, options.Value.TopicName, options.Value.GroupId) { }

        public async Task SendAsync(TMessage message, CancellationToken cancellationToken)
        {
            try
            {
                await producer.ProduceAsync(_topic, new Message<string, TMessage> { Value = message }, cancellationToken);
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error producing message: {e.Message}");
            }
        }

        public void Send(TMessage message)
        {
            try
            {
                producer.Produce(_topic, new Message<string, TMessage> { Value = message });
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error producing message: {e.Message}");
            }
        }
    }
}
