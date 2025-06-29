using MongoDB.Driver;

namespace MongoDbManager.Repository
{
    public abstract class EntityRepository<TBsonEntity>
    {
        protected readonly IMongoCollection<TBsonEntity> collection;
        private readonly IMongoDatabase mongoDatabase;
        public EntityRepository(IMongoDatabase mongoDatabase)
        {
            this.mongoDatabase = mongoDatabase;
            var collectionName = typeof(TBsonEntity).Name;
            collection = this.mongoDatabase.GetCollection<TBsonEntity>(collectionName);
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
    }
}
