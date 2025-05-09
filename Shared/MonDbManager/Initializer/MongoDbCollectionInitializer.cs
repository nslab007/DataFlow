using Microsoft.Extensions.Options;
using MonDbManager.Settings;
using MongoDB.Driver;

namespace DataCollectedFilteringService.Mongo.Initializer
{
    public class MongoDbCollectionInitializer<TCollectionName>         
    {
        private readonly IOptions<MongoDbDatabaseSettings> options;

        public MongoDbCollectionInitializer(IOptions<MongoDbDatabaseSettings> options)
        {
            this.options = options;
        }

        public void InitializeMongoDbCollections()
        {
            var collectionName = typeof(TCollectionName).Name;
            var mongoClient = new MongoClient(options.Value.ConnectionString);
            var database = mongoClient.GetDatabase(options.Value.DatabaseName);
            var collection = database.GetCollection<TCollectionName>(collectionName);
            if (collection == null)
            {
                database.CreateCollection(collectionName);
            }
        }
    }
}
