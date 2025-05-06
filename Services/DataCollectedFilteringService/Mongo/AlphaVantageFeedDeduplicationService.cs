using DataCollectedFilteringService.Mongo.Models;
using DataCollectedFilteringService.Mongo.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace DataCollectedFilteringService.Mongo
{
    public class AlphaVantageFeedDeduplicationService : IAlphaVantageFeedDeduplicationService
    {
        private readonly IMongoCollection<AlphaVantageDeduplicationBson> deduplicationKeys;
        public AlphaVantageFeedDeduplicationService(IOptions<MongoDbDeduplicationDatabaseSettings> mongoOptions)
        {
            var mongoClient = new MongoClient(mongoOptions.Value.ConnectionString);
            var database = mongoClient.GetDatabase(mongoOptions.Value.DatabaseName);
            deduplicationKeys = database.GetCollection<AlphaVantageDeduplicationBson>(mongoOptions.Value.CollectionName);
        }

        public async Task CreateAsync(
            AlphaVantageDeduplicationBson alphaVantageDeduplicationBson,
            CancellationToken cancellationToken)
        {
            await deduplicationKeys.InsertOneAsync(
                alphaVantageDeduplicationBson,
                new InsertOneOptions
                {
                    BypassDocumentValidation = false,
                },
                cancellationToken);
        }

        public async Task<AlphaVantageDeduplicationBson> GetAsync(string hash, CancellationToken cancellationToken)
        {
            var filter = Builders<AlphaVantageDeduplicationBson>.Filter.Eq(x => x.Hash, hash);
            return await deduplicationKeys
                .Find(filter)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<bool> ExistsAsync(string hash, CancellationToken cancellationToken)
        {
            var filter = Builders<AlphaVantageDeduplicationBson>.Filter.Eq(x => x.Hash, hash);
            return await deduplicationKeys
                .Find(filter)
                .FirstOrDefaultAsync(cancellationToken) != null;
        }
    }
}
