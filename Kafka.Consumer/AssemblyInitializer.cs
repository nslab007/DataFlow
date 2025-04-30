using Kafka.Consumer;
using Kafka.Shared.Settings;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace Kafka.Producer
{
    public static class AssemblyInitializer
    {
        public static void AddKafkaConsumer<T>(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<KafkaConsumerSettings>(configuration.GetSection(KafkaConsumerSettings.KafkaConsumer));
            services.AddHostedService<KafkaConsumerService<T>>();
        }
    }
}
