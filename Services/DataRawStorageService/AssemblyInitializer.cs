using DataCollectionService.Models.Vantage;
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
            services.AddKafkaConsumer<string, NewSentimentFilteredRawMessageHandler>(configuration, "NewsSentimentRawFiltered");
            services.AddMongoDbDatabase<NewSentimentResultBson>(configuration);
            services.AddMongoDbDatabase<FeedBson>(configuration);

            services.AddSingleton<INewsSentimentResultRepository, NewsSentimentResultRepository>();
            services.AddSingleton<IFeedRepository, FeedRepository>();
        }
    }
}
