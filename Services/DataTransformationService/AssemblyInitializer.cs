using DataCollectionService.Models.Vantage;
using DataTransformationService.MessageHandlers;
using Kafka.Producer;
using Models;

namespace DataTransformationService
{
    public static class AssemblyInitializer
    {
        public static void AddDataTransformationService(this IServiceCollection services, IConfiguration configuration)
        {
            // Register the data transformation service
            services.AddKafkaConsumer<string, AlphaVantageNewSentimentFilteredRawMessageHandler>(configuration, "NewsSentimentFiltered");
            services.AddKafkaProducer<RawDataEnveloppe<AlphaVantageNewSentimentResult>>(configuration, "TransformedFeeds");
        }
    }
}
