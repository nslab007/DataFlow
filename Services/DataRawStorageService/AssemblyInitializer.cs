using DataRawStorageService.MessageHandlers.AlphaVantage;
using DataRawStorageService.Models.Mongo.AlphaVantage;
using DataRawStorageService.Repositories.AlphaVantage;
using Kafka.Producer;
using MonDbManager;

namespace DataRawStorageService
{
    public static class AssemblyInitializer
    {
        public static void InitializeRawStorageServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddKafkaConsumer<string, NewSentimentFilteredRawMessageHandler>(configuration);
            services.AddMongoDbDatabase<NewSentimentResultBson>(configuration);

            services.AddSingleton<ISentimentResultRepository, NewsSentimentResultRepository>();
            services.AddSingleton<IFeedRepository, FeedRepository>();
        }
    }
}
