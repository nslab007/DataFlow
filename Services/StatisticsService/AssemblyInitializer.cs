using Kafka.Producer;
using Microsoft.Extensions.Configuration;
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
            
            //services.AddKafkaProducer<List<FeedsSentimentCounterResource>>(configuration);
            //services.AddKafkaProducer<List<CounterPerTickerResource>>(configuration);

            //services.AddMongoDbDatabase<SentimentCountersBson>(configuration);
            //services.AddMongoDbDatabase<CounterPerTickerBson>(configuration);

            services.RegisterTypeDependencies<CounterPerTickerBson, CounterPerTickerResource, TickerCounterBsonToResourceMapper>(
                configuration);
            services.RegisterTypeDependencies<SentimentCountersBson, FeedsSentimentCounterResource, NewsSentimentFeedBsonToResourceMapper>(
                configuration);

            //services.AddScoped<IEntityResourceMapper<SentimentCountersBson, FeedsSentimentCounterResource>, NewsSentimentFeedBsonToResourceMapper>();
            //services.AddScoped<IEntityResourceMapper<CounterPerTickerBson, CounterPerTickerResource>, TickerCounterBsonToResourceMapper>();
        }

        private static void RegisterTypeDependencies<TBson, TResource, TMapper>(
            this IServiceCollection services,
            IConfiguration configuration) where TMapper : class, IEntityResourceMapper<TBson, TResource>
            where TBson : class
            where TResource : class
        {
            services.AddMongoDbDatabase<TBson>(configuration);

            services.AddKafkaProducer<List<TResource>>(configuration);
            services.AddScoped<IEntityResourceMapper<TBson, TResource>, TMapper>();
        }
    }
}
