using Kafka.Producer;
using Models.Mapping;
using Models.Resources.AlphaVantage;
using MonDbManager;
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

            services.AddMongoDbDatabase<FeedSentimentCountersBson>(configuration);

            services.AddSingleton<IFeedSentimentCounterRepository, FeedSentimentCounterRepository>();
            services.AddScoped<IEntityResourceMapper<FeedSentimentCountersBson, FeedsSentimentCounterResource>, NewsSentimentFeedBsonToResourceMapper>();
        }
    }
}
