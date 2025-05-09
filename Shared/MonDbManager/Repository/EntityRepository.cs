using Microsoft.Extensions.Options;
using MonDbManager.Settings;
using MongoDB.Driver;

namespace MongoDbManager.Repository
{
    public abstract class EntityRepository<TBsonEntity>
    {
        protected readonly IMongoCollection<TBsonEntity> collection;
        public EntityRepository(IOptions<MongoDbDatabaseSettings> mongoOptions)
        {
            var collectionName = typeof(TBsonEntity).Name;
            var mongoClient = new MongoClient(mongoOptions.Value.ConnectionString);
            var database = mongoClient.GetDatabase(mongoOptions.Value.DatabaseName);
            collection = database.GetCollection<TBsonEntity>(collectionName);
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

        public async Task CreateManyAsync(
            IEnumerable<TBsonEntity> alphaVantageDeduplicationBson,
            CancellationToken cancellationToken)
        {
            await collection.InsertManyAsync(
                alphaVantageDeduplicationBson,
                new InsertManyOptions
                {
                    IsOrdered = false,
                    BypassDocumentValidation = false,
                },
                cancellationToken);
        }
    }
}
