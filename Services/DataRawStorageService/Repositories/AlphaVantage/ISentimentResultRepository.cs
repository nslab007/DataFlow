using DataCollectedFilteringService.Mongo;
using DataRawStorageService.Models.Mongo.AlphaVantage;
using MongoDB.Bson;

namespace DataRawStorageService.Repositories.AlphaVantage
{
    public interface ISentimentResultRepository : IEntityRepository<NewSentimentResultBson>
    {
        Task<bool> ExistsByMessageIdAsync(Guid objectId, CancellationToken cancellationToken);
        Task<NewSentimentResultBson> GetByMessageIdAsync(Guid objectId, CancellationToken cancellationToken);
    }
}