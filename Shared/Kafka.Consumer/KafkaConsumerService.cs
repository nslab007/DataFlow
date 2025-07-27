
using Confluent.Kafka;
using Kafka.Consumer.Handler;
using Kafka.Shared.Settings;
using Microsoft.Extensions.Hosting;
using Kafka.Shared;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog;

namespace Kafka.Consumer
{
    public class KafkaConsumerService<TMessage> : BackgroundService, IDisposable
    {
        private readonly KafkaSettings kafkaBootstrapServers;
        private KafkaConsumerSettings kafkaConsumerSettings;
        private readonly IServiceScopeFactory serviceScopeFactory;
        private IConsumer<string, TMessage> _consumer;
        public KafkaConsumerService(
            KafkaSettings kafkaBootstrapServers,
            KafkaConsumerSettings kafkaConsumerSettings, 
            IServiceScopeFactory serviceScopeFactory)
        {
            if (kafkaConsumerSettings == null)
            {
                throw new ArgumentNullException(nameof(kafkaConsumerSettings), "KafkaConsumerSettings cannot be null.");
            }

            this.kafkaBootstrapServers = kafkaBootstrapServers;
            this.kafkaConsumerSettings = kafkaConsumerSettings;
            this.serviceScopeFactory = serviceScopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {           
            var consumerSettings = new ConsumerConfig
            {
                BootstrapServers = kafkaBootstrapServers.BootstrapServers,
                GroupId = kafkaConsumerSettings.GroupId,
                EnableAutoCommit = kafkaConsumerSettings.EnableAutoCommit,
                AutoOffsetReset = kafkaConsumerSettings.AutoOffsetReset
            };

            var consumerBuilder = new ConsumerBuilder<string, TMessage>(consumerSettings);
            if (Helpers.IsClassAndNotString<TMessage>())
            {
                consumerBuilder = consumerBuilder.SetValueDeserializer(new JsonDeserializer<TMessage>());
            }

            _consumer = consumerBuilder
                .SetErrorHandler((_, error) =>
                {
                    Log.Logger.Error($"Error occurred: {error.Reason}");
                })
                .Build();

            _consumer.Subscribe(kafkaConsumerSettings.TopicName);
            await Task.Run(() => ConsumeMessagesAsync(stoppingToken), stoppingToken);
        }

        private async Task ConsumeMessagesAsync(CancellationToken stoppingToken)
        {

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var consumeResult = _consumer.Consume(stoppingToken);

                    var scope = serviceScopeFactory.CreateAsyncScope();
                    var handlers = scope.ServiceProvider
                        .GetRequiredService<IEnumerable<IMessageHandler<TMessage>>>()?.ToList() 
                        ?? [];

                    if (!handlers.Any())
                    {
                        Log.Logger.Error($"No message handlers registered for {typeof(TMessage).Name}.");
                    }

                    foreach (var handler in handlers)
                    {
                        await handler.HandleMessageAsync(consumeResult.Message.Value, stoppingToken);
                    }

                    _consumer.Commit(consumeResult);
                    await Task.Delay(TimeSpan.FromMilliseconds(kafkaConsumerSettings.CollectionRateInMilliseconds), stoppingToken);
                }
                catch (ConsumeException e)
                {
                    Log.Logger.Error(e, $"Error consuming message: {e.Error.Reason}");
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
