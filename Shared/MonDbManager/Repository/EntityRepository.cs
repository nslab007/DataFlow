using Microsoft.Extensions.Options;
using MonDbManager.Settings;
using MongoDB.Driver;

namespace MongoDbManager.Repository
{
    public class EntityRepository<TBsonEntity>
    {
        protected readonly IMongoCollection<TBsonEntity> collection;
        public EntityRepository(IOptions<MongoDbDatabaseSettings> mongoOptions)
        {
            var mongoClient = new MongoClient(mongoOptions.Value.ConnectionString);
            var database = mongoClient.GetDatabase(mongoOptions.Value.DatabaseName);
            collection = database.GetCollection<TBsonEntity>(mongoOptions.Value.CollectionName);
        }

        public async Task CreateAsync(
            TBsonEntity alphaVantageDeduplicationBson,
            CancellationToken cancellationToken)
        {
            await collection.InsertOneAsync(
                alphaVantageDeduplicationBson,
                new InsertOneOptions
                {
                    BypassDocumentValidation = false,
                },
                cancellationToken);
        }
    }
}
