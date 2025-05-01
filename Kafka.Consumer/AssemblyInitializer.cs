using Kafka.Consumer;
using Kafka.Consumer.Handler;
using Kafka.Shared.Settings;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace Kafka.Producer
{
    public static class AssemblyInitializer
    {
        public static void AddKafkaConsumer<TMessage, THandler>(
            this IServiceCollection services, 
            IConfiguration configuration) 
            where THandler : class, IMessageHandler<TMessage>
        {
            services.Configure<KafkaConsumerSettings>(configuration.GetSection(KafkaConsumerSettings.KafkaConsumer));
            services.AddHostedService<KafkaConsumerService<TMessage>>();
            services.AddSingleton<IMessageHandler<TMessage>, THandler>();
        }
    }
}
