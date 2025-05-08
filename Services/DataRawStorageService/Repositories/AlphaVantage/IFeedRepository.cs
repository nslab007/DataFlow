using DataCollectedFilteringService.Mongo;
using DataCollectionService.Models.Vantage;

namespace DataRawStorageService.Repositories.AlphaVantage
{
    public interface IFeedRepository : IEntityRepository<FeedBson>
    {
        Task<bool> ExistsByTitleAsync(string hash, CancellationToken cancellationToken);
        Task<FeedBson> GetByTitleAsync(string hash, CancellationToken cancellationToken);
    }
}