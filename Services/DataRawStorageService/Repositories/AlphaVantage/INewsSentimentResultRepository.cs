using DataCollectedFilteringService.Mongo;
using DataRawStorageService.Models.Mongo.AlphaVantage;

namespace DataRawStorageService.Repositories.AlphaVantage
{
    public interface INewsSentimentResultRepository : IEntityRepository<NewSentimentResultBson>
    {
        Task<bool> ExistsByMessageIdAsync(Guid objectId, CancellationToken cancellationToken);
        Task<NewSentimentResultBson> GetByMessageIdAsync(Guid objectId, CancellationToken cancellationToken);
    }
}