using DataCollectionService.Models.Vantage;
using MongoDB.Driver;
using MongoDbManager.Repository;

namespace DataRawStorageService.Repositories.AlphaVantage
{
    public class FeedRepository :
        EntityRepository<FeedBson>,
        IFeedRepository
    {
        public FeedRepository(IMongoDatabase mongoDatabase) : base(mongoDatabase) { }

        public async Task<FeedBson> GetByTitleAsync(string title, CancellationToken cancellationToken)
        {
            var filter = Builders<FeedBson>.Filter.Eq(x => x.Title, title);
            return await collection
                .Find(filter)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<bool> ExistsByTitleAsync(string title, CancellationToken cancellationToken)
        {
            var filter = Builders<FeedBson>.Filter.Eq(x => x.Title, title);
            return await collection
                .Find(filter)
                .FirstOrDefaultAsync(cancellationToken) != null;
        }
    }
}
