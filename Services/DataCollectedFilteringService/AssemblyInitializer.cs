using Kafka.Producer;
using DataCollectedFilteringService.MessageHandlers;
using DataCollectedFilteringService.HashGeneration;
using DataCollectedFilteringService.Models.Mongo;
using DataCollectedFilteringService.Repositories;
using MongoDbManager;
namespace DataCollectedFilteringService
{
    public static class AssemblyInitializer
    {
        public static void AddDataRawFilteringService(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddKafkaConsumer<string, AlphaVantageNewSentimentRawMessageHandler>(configuration, "NewsSentimentRaw");
            services.AddKafkaProducer<string>(configuration, "RawFilteredFeeds");


            services.AddMongoDbDatabase<AlphaVantageDeduplicationBson>(configuration);

            services.AddSingleton<IFeedHashGenerator, FeedHashGenerator>();
            services.AddScoped<IAlphaVantageFeedDeduplicationRepository, AlphaVantageFeedDeduplicationRepository>();
        }
    }
}
