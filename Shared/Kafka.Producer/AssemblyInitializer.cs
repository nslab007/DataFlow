using Kafka.Shared.Exceptions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace Kafka.Producer
{
    public static class AssemblyInitializer
    {
        private const string KAFKA = "Kafka";
        private const string PRODUCERS = "Producers";
        private const string BOOTSTRAP_SERVERS = "BootstrapServers";
        private const string TOPIC_NAME = "TopicName";

        public static void AddKafkaProducer<T>(this IServiceCollection services, IConfiguration configuration, string producerConfigurationEntry)
        {
            var kafkaSettings = configuration.GetSection(KAFKA);
            var bootstrapServers = kafkaSettings?.GetValue<string>(BOOTSTRAP_SERVERS);
            if (string.IsNullOrWhiteSpace(bootstrapServers))
            {
                throw new KafkaSettingsException(nameof(kafkaSettings), $"Kafka settings or {BOOTSTRAP_SERVERS} cannot be null.");
            }

            var topicName = kafkaSettings
                ?.GetSection(PRODUCERS)
                ?.GetSection(producerConfigurationEntry)
                ?.GetValue<string>(TOPIC_NAME);
            if (string.IsNullOrWhiteSpace(topicName))
            {
                throw new KafkaSettingsException(nameof(topicName), "Topic name cannot be null.");
            }

            services.AddSingleton<IKafkaProducerService<T>>(new KafkaProducerService<T>(bootstrapServers, topicName));
        }
    }
}
