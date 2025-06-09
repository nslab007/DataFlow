using Kafka.Producer;
using DataCollectedFilteringService.MessageHandlers;
using DataCollectedFilteringService.HashGeneration;
using MonDbManager;
using DataCollectedFilteringService.Models.Mongo;
using DataCollectedFilteringService.Repositories;
namespace DataCollectedFilteringService
{
    public static class AssemblyInitializer
    {
        public static void AddDataRawFilteringService(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddKafkaConsumer<string, AlphaVantageNewSentimentRawMessageHandler>(configuration, "NewsSentimentRaw");
            services.AddKafkaProducer<string>(configuration);


            services.AddMongoDbDatabase<AlphaVantageDeduplicationBson>(configuration);

            services.AddSingleton<IFeedHashGenerator, FeedHashGenerator>();
            services.AddSingleton<IAlphaVantageFeedDeduplicationRepository, AlphaVantageFeedDeduplicationRepository>();
        }
    }
}
