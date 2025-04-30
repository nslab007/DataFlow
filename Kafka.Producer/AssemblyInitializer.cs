using Kafka.Shared.Settings;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace Kafka.Producer
{
    public static class AssemblyInitializer
    {
        public static void AddKafkaProducer<T>(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<KafkaProducerSettings>(configuration.GetSection(KafkaProducerSettings.KafkaProducer));
            services.AddSingleton<IKafkaProducerService<T>, KafkaProducerService<T>>();
        }
    }
}
