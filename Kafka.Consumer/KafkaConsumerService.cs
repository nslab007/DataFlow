
using Confluent.Kafka;
using Kafka.Consumer.Handler;
using Kafka.Shared.Settings;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Kafka.Shared;
using Microsoft.Extensions.Configuration;
using static Confluent.Kafka.ConfigPropertyNames;

namespace Kafka.Consumer
{
    public class KafkaConsumerService<TMessage> : BackgroundService
    {
        private KafkaConsumerSettings _kafkaConsumerSettings;
        private IConsumer<string, TMessage> _consumer;
        private IEnumerable<IMessageHandler<TMessage>> _handlers;
        public KafkaConsumerService(IOptions<KafkaConsumerSettings> options, IEnumerable<IMessageHandler<TMessage>> handlers)
        {
            _kafkaConsumerSettings = options.Value;
            _handlers = handlers;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var consumerSettings = new ConsumerConfig
            {
                BootstrapServers = _kafkaConsumerSettings.BootstrapServers,
                GroupId = _kafkaConsumerSettings.GroupId,
                EnableAutoCommit = _kafkaConsumerSettings.EnableAutoCommit
            };

            var consumerBuilder = new ConsumerBuilder<string, TMessage>(consumerSettings);
            if (Helpers.IsClassAndNotString<TMessage>())
            {
                consumerBuilder = consumerBuilder.SetValueDeserializer(new JsonDeserializer<TMessage>());
            }
        
            _consumer = consumerBuilder
                .SetErrorHandler((_, error) =>
                {
                    Console.WriteLine(error.Reason);
                })
                .Build();         

            _consumer.Subscribe(_kafkaConsumerSettings.TopicName);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var consumeResult = _consumer.Consume(stoppingToken);

                    foreach (var handler in _handlers)
                    {
                        await handler.HandleMessageAsync(consumeResult.Message.Value, stoppingToken);
                    }

                    _consumer.Commit(consumeResult);
                    await Task.Delay(TimeSpan.FromSeconds(_kafkaConsumerSettings.CollectionRate), stoppingToken);
                }
                catch (ConsumeException e)
                {
                    Console.WriteLine(e.Message);
                }
            }
        }
    }
}
