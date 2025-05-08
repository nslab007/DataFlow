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

        public void InitializeMongoDbDeduplicationCollection()
        {
            var mongoClient = new MongoClient(options.Value.ConnectionString);
            var database = mongoClient.GetDatabase(options.Value.DatabaseName);
            var collection = database.GetCollection<TCollectionName>(options.Value.CollectionName);
            if (collection == null)
            {
                database.CreateCollection(options.Value.CollectionName);
            }
        }
    }
}
