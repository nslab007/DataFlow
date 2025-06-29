using Kafka.Producer;
using Models.Mapping;
using Models.Resources.AlphaVantage;
using MongoDbManager;
using StatisticsService.Mappers.AlphaVantage;
using StatisticsService.MessageHandlers.AlphaVantage;
using StatisticsService.Models.Mongo;
using StatisticsService.Repositories;

namespace StatisticsService
{
    public static class AssemblyInitializer
    {
        public static void AddStatisticsDependencies(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddKafkaConsumer<List<NewsSentimentFeedResource>, NewsSentimentTrustedFeedsMessageHandler>(configuration, "NewsSentimentTrustedFeed");
            services.AddKafkaProducer<List<FeedsSentimentCounterResource>>(configuration);

            services.AddMongoDbDatabase<SentimentCountersBson>(configuration);

            services.AddScoped<ISentimentCounterRepository, SentimentCounterRepository>();
            services.AddScoped<ITickerCounterRepository, TickerCounterRepository>();
            
            services.AddScoped<IEntityResourceMapper<SentimentCountersBson, FeedsSentimentCounterResource>, NewsSentimentFeedBsonToResourceMapper>();
        }
    }
}
