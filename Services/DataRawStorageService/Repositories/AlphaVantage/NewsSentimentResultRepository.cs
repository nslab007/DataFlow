using DataRawStorageService.Models.Mongo.AlphaVantage;
using MongoDB.Driver;
using MongoDbManager.Repository;

namespace DataRawStorageService.Repositories.AlphaVantage
{
    public class NewsSentimentResultRepository :
        EntityRepository<NewSentimentResultBson>,
        INewsSentimentResultRepository
    {
        public NewsSentimentResultRepository(IMongoDatabase mongoDatabase) : base(mongoDatabase) { }

        public async Task<NewSentimentResultBson> GetByMessageIdAsync(Guid messageId, CancellationToken cancellationToken)
        {
            var filter = Builders<NewSentimentResultBson>.Filter.Eq(x => x.MessageId, messageId);
            return await collection
                .Find(filter)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<bool> ExistsByMessageIdAsync(Guid messageId, CancellationToken cancellationToken)
        {
            var filter = Builders<NewSentimentResultBson>.Filter.Eq(x => x.MessageId, messageId);
            return await collection
                .Find(filter)
                .FirstOrDefaultAsync(cancellationToken) != null;
        }
    }
}
