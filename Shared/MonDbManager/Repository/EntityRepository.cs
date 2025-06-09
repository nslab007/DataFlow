using Microsoft.Extensions.Options;
using MonDbManager.Settings;
using MongoDB.Driver;

namespace MongoDbManager.Repository
{
    public abstract class EntityRepository<TBsonEntity> : IDisposable
    {
        protected readonly IMongoCollection<TBsonEntity> collection;
        protected readonly IMongoClient mongoClient;
        public EntityRepository(IOptions<MongoDbDatabaseSettings> mongoOptions)
        {
            var collectionName = typeof(TBsonEntity).Name;
            mongoClient = new MongoClient(mongoOptions.Value.ConnectionString);

            var database = mongoClient.GetDatabase(mongoOptions.Value.DatabaseName);            
            collection = database.GetCollection<TBsonEntity>(collectionName);
        }

        public async Task CreateAsync(
            TBsonEntity entityBson,
            CancellationToken cancellationToken)
        {
            await collection.InsertOneAsync(
                entityBson,
                new InsertOneOptions
                {
                    BypassDocumentValidation = false,
                },
                cancellationToken);
        }

        public async Task CreateManyAsync(
            IEnumerable<TBsonEntity> entityBsons,
            CancellationToken cancellationToken)
        {
            await collection.InsertManyAsync(
                entityBsons,
                new InsertManyOptions
                {
                    IsOrdered = false,
                    BypassDocumentValidation = false,
                },
                cancellationToken);
        }

        public virtual void Dispose()
        {            
            mongoClient?.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
