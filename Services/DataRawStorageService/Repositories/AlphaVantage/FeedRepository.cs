using DataCollectionService.Models.Vantage;
using DataRawStorageService.Models.Mongo.AlphaVantage;
using Microsoft.Extensions.Options;
using MonDbManager.Settings;
using MongoDB.Driver;
using MongoDbManager.Repository;

namespace DataRawStorageService.Repositories.AlphaVantage
{
    public class FeedRepository :
        EntityRepository<FeedBson>,
        IFeedRepository
    {
        public FeedRepository(
            IOptions<MongoDbDatabaseSettings> mongoOptions)
            : base(mongoOptions) { }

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
