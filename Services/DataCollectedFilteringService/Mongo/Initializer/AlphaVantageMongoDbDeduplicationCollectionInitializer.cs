using DataCollectedFilteringService.Mongo.Models;
using DataCollectedFilteringService.Mongo.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace DataCollectedFilteringService.Mongo.Initializer
{
    public class AlphaVantageMongoDbDeduplicationCollectionInitializer
    {
        private readonly IOptions<MongoDbDeduplicationDatabaseSettings> options;

        public AlphaVantageMongoDbDeduplicationCollectionInitializer(IOptions<MongoDbDeduplicationDatabaseSettings> options)
        {
            this.options = options;
        }

        public void InitializeMongoDbDeduplicationCollection()
        {
            var mongoClient = new MongoClient(options.Value.ConnectionString);
            var database = mongoClient.GetDatabase(options.Value.DatabaseName);
            var collection = database.GetCollection<AlphaVantageDeduplicationBson>(options.Value.CollectionName);
            if (collection == null)
            {
                database.CreateCollection(options.Value.CollectionName);
            }
        }
    }
}
