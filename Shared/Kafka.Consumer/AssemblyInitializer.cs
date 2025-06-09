using Kafka.Consumer;
using Kafka.Consumer.Handler;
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
            var consumerSettings = configuration.GetSection($"{KAFKA}:{CONSUMERS}");
            var currentConsumerSettings = consumerSettings?.GetSection(consumerConfigurationEntry)?.Get<KafkaConsumerSettings>();
            if (currentConsumerSettings == null)
            {
                throw new ArgumentNullException(nameof(consumerConfigurationEntry), $"KafkaConsumerSettings for '{consumerConfigurationEntry}' cannot be null.");
            }

            services.AddHostedService(provider => new KafkaConsumerService<TMessage>(currentConsumerSettings, provider.GetServices<IMessageHandler<TMessage>>()));
            services.AddSingleton<IMessageHandler<TMessage>, THandler>();
        }
    }
}
