using Kafka.Consumer;
using Kafka.Consumer.Handler;
using Kafka.Shared.Exceptions;
using Kafka.Shared.Settings;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace Kafka.Producer
{
    public static class AssemblyInitializer
    {
        private const string KAFKA = "Kafka";
        private const string CONSUMERS = "Consumers";
        public static void AddKafkaConsumer<TMessage, THandler>(
            this IServiceCollection services,
            IConfiguration configuration,
            string consumerConfigurationEntry)
            where THandler : class, IMessageHandler<TMessage>
        {
            var kafkaSettings = configuration.GetSection(KAFKA);
            var kafkaBootstrapServers = kafkaSettings?.Get<KafkaSettings>();
            if (kafkaBootstrapServers == null || string.IsNullOrWhiteSpace(kafkaBootstrapServers.BootstrapServers))
            {
                throw new KafkaSettingsException(nameof(kafkaSettings), "Kafka settings or BootstrapServers cannot be null.");
            }

            var consumerSettings = kafkaSettings?.GetSection(CONSUMERS);

            var currentConsumerSettings = consumerSettings?.GetSection(consumerConfigurationEntry)?.Get<KafkaConsumerSettings>();
            if (currentConsumerSettings == null)
            {
                throw new KafkaSettingsException(nameof(consumerConfigurationEntry), $"KafkaConsumerSettings for '{consumerConfigurationEntry}' cannot be null.");
            }

            services.AddHostedService(provider => new KafkaConsumerService<TMessage>(
                kafkaBootstrapServers,
                currentConsumerSettings, 
                provider.GetRequiredService<IServiceScopeFactory>()));

            services.AddScoped<IMessageHandler<TMessage>, THandler>();
        }
    }
}
