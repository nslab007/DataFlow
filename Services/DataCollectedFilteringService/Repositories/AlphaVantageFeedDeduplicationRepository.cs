using DataCollectedFilteringService.Models.Mongo;
using Microsoft.Extensions.Options;
using MonDbManager.Settings;
using MongoDB.Driver;
using MongoDbManager.Repository;

namespace DataCollectedFilteringService.Repositories
{
    public class AlphaVantageFeedDeduplicationRepository :
        EntityRepository<AlphaVantageDeduplicationBson>,
        IAlphaVantageFeedDeduplicationRepository
    {
        public AlphaVantageFeedDeduplicationRepository(
            IOptions<MongoDbDatabaseSettings> mongoOptions)
            : base(mongoOptions) { }

        public async Task<AlphaVantageDeduplicationBson> GetAsync(string hash, CancellationToken cancellationToken)
        {
            var filter = Builders<AlphaVantageDeduplicationBson>.Filter.Eq(x => x.Hash, hash);
            return await collection
                .Find(filter)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<bool> ExistsAsync(string hash, CancellationToken cancellationToken)
        {
            var filter = Builders<AlphaVantageDeduplicationBson>.Filter.Eq(x => x.Hash, hash);
            return await collection
                .Find(filter)
                .FirstOrDefaultAsync(cancellationToken) != null;
        }
    }
}
