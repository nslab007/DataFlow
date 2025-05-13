using DataCollectionService.Models.Vantage;
using DataStorageService.MessageHandlers;
using DataStorageService.Services;
using Kafka.Producer;
using Models;

namespace DataStorageService
{
    public static class AssemblyInitializer
    {
        public static void AddDataStorage(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddKafkaConsumer<
                RawDataEnveloppe<AlphaVantageNewSentimentResult>, 
                AlphaVantageNewsSentimentProcessedMessageHandler>(configuration);
            services.AddKafkaProducer<List<Feed>>(configuration);

            services.AddScoped<INewSentimentPersitenceRepository, NewSentimentPersitenceRepository>();
        }
    }
}
