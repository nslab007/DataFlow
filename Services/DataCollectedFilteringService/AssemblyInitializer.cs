using Kafka.Producer;
using DataCollectedFilteringService.MessageHandlers;
using DataCollectedFilteringService.Mongo.Settings;
using DataCollectedFilteringService.Mongo.Initializer;
using DataCollectedFilteringService.Mongo;
using System.Collections;
using DataCollectedFilteringService.HashGeneration;
namespace DataCollectedFilteringService
{
    public static class AssemblyInitializer
    {
        public static void AddDataRawFilteringService(IServiceCollection services, IConfiguration configuration)
        {
            services.AddKafkaConsumer<string, AlphaVantageNewSentimentRawMessageHandler>(configuration);
            services.AddKafkaProducer<string>(configuration);

            services.ConfigureMongoDb(configuration);

            services.AddSingleton<IFeedHashGenerator, FeedHashGenerator>();
        }

        private static void ConfigureMongoDb(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<MongoDbDeduplicationDatabaseSettings>(
                configuration.GetSection(MongoDbDeduplicationDatabaseSettings.MongoDbDeduplicationDatabase));

            /* 
                Used for initialization of the database and the collection 
                => this will fail directly when starting the service if there's a problem
            */
            services.AddSingleton<AlphaVantageMongoDbDeduplicationCollectionInitializer>();

            /* Register the MongoDB client service*/
            services.AddSingleton<IAlphaVantageFeedDeduplicationService, AlphaVantageFeedDeduplicationService>();
        }

        public static void InitializeDeduplicationMongoDbCollection(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var initializer = scope.ServiceProvider.GetRequiredService<AlphaVantageMongoDbDeduplicationCollectionInitializer>();
            initializer.InitializeMongoDbDeduplicationCollection();
        }
    }
}
