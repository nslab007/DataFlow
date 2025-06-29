using DataCollectedFilteringService.Mongo.Initializer;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MonDbManager.Settings;
using MongoDB.Driver;

namespace MongoDbManager
{
    public static class MongoDbAssemblyInitializer
    {
        public static void AddMongoDbDatabase<TCollectionToBeInitialized>(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            const string MONGO_DB_DATABASE_SECTION = "MongoDbDatabase";
            services.Configure<MongoDbDatabaseSettings>(configuration.GetSection(MONGO_DB_DATABASE_SECTION));
            services.AddSingleton(serviceProvider
                => serviceProvider.GetRequiredService<IOptions<MongoDbDatabaseSettings>>().Value);

            /* MongoDb client should be a Singleton */
            services.AddSingleton<IMongoClient>(serviceProvider =>
            {
                var mongoDbSettings = serviceProvider.GetRequiredService<MongoDbDatabaseSettings>();
                return new MongoClient(mongoDbSettings.ConnectionString);
            });

            /* MongoDb database should be scoped or transient */
            services.AddScoped(serviceProvider =>
            {
                var mongoDbSettings = serviceProvider.GetRequiredService<MongoDbDatabaseSettings>();
                var mongoClient = serviceProvider.GetRequiredService<IMongoClient>();
                return mongoClient.GetDatabase(mongoDbSettings.DatabaseName);
            });

            /* 
                Used for initialization of the database and the collection 
                => this will fail directly when starting the service if there's a problem
            */
            services.AddSingleton<MongoDbCollectionInitializer<TCollectionToBeInitialized>>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="TCollection">
        /// The collection that you want to initialize directly.
        /// If you initialize it directly on startup, you will benefit from FailFast, the the application will crash 
        /// on startup.
        /// </typeparam>
        /// <param name="app"></param>
        public static void ConfigureAppInitializeSpecificMongoDbCollection<TCollectionToBeInitialized>(this IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var initializer = scope.ServiceProvider.GetRequiredService<MongoDbCollectionInitializer<TCollectionToBeInitialized>>();
            initializer.InitializeMongoDbCollections();
        }
    }
}
