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
            services.AddScoped<ISentimentCounterRepository, SentimentCounterRepository>();
            services.AddScoped<ITickerCounterRepository, TickerCounterRepository>();

            services.AddKafkaConsumer<List<NewsSentimentFeedResource>, NewsSentimentTrustedFeedsMessageHandler>(configuration, "NewsSentimentTrustedFeed");            

            services.RegisterTypeDependencies<SentimentCountersBson, FeedsSentimentCounterResource, NewsSentimentFeedBsonToResourceMapper>(configuration, "StatPerSentimentUpdated");
            services.RegisterTypeDependencies<CounterPerTickerBson, CounterPerTickerResource, TickerCounterBsonToResourceMapper>(configuration, "StatPerTickerUpdated");
        }

        private static void RegisterTypeDependencies<TBson, TResource, TMapper>(this IServiceCollection services, IConfiguration configuration, string settingsEntry) 
            where TMapper : class, IEntityResourceMapper<TBson, TResource>
            where TBson : class
            where TResource : class
        {
            services.AddMongoDbDatabase<TBson>(configuration);

            services.AddKafkaProducer<List<TResource>>(configuration, settingsEntry);
            services.AddScoped<IEntityResourceMapper<TBson, TResource>, TMapper>();
        }
    }
}
