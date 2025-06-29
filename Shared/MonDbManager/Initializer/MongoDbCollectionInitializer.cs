using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace DataCollectedFilteringService.Mongo.Initializer
{
    public class MongoDbCollectionInitializer<TCollectionName>         
    {
        private readonly IServiceScopeFactory serviceScopeFactory;

        public MongoDbCollectionInitializer(IServiceScopeFactory serviceScopeFactory)
        {
            this.serviceScopeFactory = serviceScopeFactory;
        }

        public void InitializeMongoDbCollections()
        {
            using var serviceScope = serviceScopeFactory.CreateScope();
            var database = serviceScope.ServiceProvider.GetRequiredService<IMongoDatabase>();
            var collectionName = typeof(TCollectionName).Name;
            var collection = database.GetCollection<TCollectionName>(collectionName);
            if (collection == null)
            {
                database.CreateCollection(collectionName);
            }
        }
    }
}
