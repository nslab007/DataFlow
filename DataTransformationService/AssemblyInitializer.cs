using DataCollectionService.Models.Vantage;
using DataTransformationService.MessageHandlers;
using Kafka.Consumer.Handler;
using Kafka.Producer;

namespace DataTransformationService
{
    public static class AssemblyInitializer
    {
        public static void AddDataTransformationService<T>(this IServiceCollection services, IConfiguration configuration)
        {
            // Register the data transformation service
            services.AddSingleton<IMessageHandler<string>, AlphaVantageNewSentimentRawMessageHandler>();
            services.AddKafkaConsumer<T>(configuration);
        }
    }
}
