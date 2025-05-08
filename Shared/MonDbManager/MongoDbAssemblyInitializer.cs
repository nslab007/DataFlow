using DataCollectedFilteringService.Mongo;
using DataCollectedFilteringService.Mongo.Initializer;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MonDbManager.Settings;

namespace MonDbManager
{
    public static class MongoDbAssemblyInitializer
    {
        public static void AddMongoDbDatabase<TCollectionToBeInitialized>(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            const string MONGO_DB_DATABASE_SECTION = "MongoDbDatabase";
            services.Configure<MongoDbDatabaseSettings>(configuration.GetSection(MONGO_DB_DATABASE_SECTION));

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
            initializer.InitializeMongoDbDeduplicationCollection();
        }
    }
}
