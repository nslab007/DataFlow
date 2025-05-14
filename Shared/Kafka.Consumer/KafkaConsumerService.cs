
using Confluent.Kafka;
using Kafka.Consumer.Handler;
using Kafka.Shared.Settings;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Kafka.Shared;

namespace Kafka.Consumer
{
    public class KafkaConsumerService<TMessage> : BackgroundService, IDisposable
    {
        private KafkaConsumerSettings _kafkaConsumerSettings;
        private IConsumer<string, TMessage> _consumer;
        private IEnumerable<IMessageHandler<TMessage>> _handlers;
        public KafkaConsumerService(IOptions<KafkaConsumerSettings> options, IEnumerable<IMessageHandler<TMessage>> handlers)
        {
            if (options == null || options.Value == null)
            {
                throw new ArgumentNullException(nameof(options), "KafkaConsumerSettings cannot be null.");
            }

            if (handlers == null || !handlers.Any())
            {
                Console.Error.WriteLine($"No message handlers registered for {typeof(TMessage).Name}.");
            }

            _kafkaConsumerSettings = options.Value;
            _handlers = handlers ?? new List<IMessageHandler<TMessage>>();
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var consumerSettings = new ConsumerConfig
            {
                BootstrapServers = _kafkaConsumerSettings.BootstrapServers,
                GroupId = _kafkaConsumerSettings.GroupId,
                EnableAutoCommit = _kafkaConsumerSettings.EnableAutoCommit,
                AutoOffsetReset = _kafkaConsumerSettings.AutoOffsetReset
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
            await Task.Run(() => ConsumeMessagesAsync(stoppingToken), stoppingToken);
        }

        private async Task ConsumeMessagesAsync(CancellationToken stoppingToken)
        {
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

        public override void Dispose()
        {
            _consumer?.Close();
            _consumer?.Dispose();
            base.Dispose();
        }
    }
}
