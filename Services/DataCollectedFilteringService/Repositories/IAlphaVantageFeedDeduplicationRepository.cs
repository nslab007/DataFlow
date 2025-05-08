using DataCollectedFilteringService.Models.Mongo;
using DataCollectedFilteringService.Mongo;

namespace DataCollectedFilteringService.Repositories
{
    public interface IAlphaVantageFeedDeduplicationRepository : IEntityRepository<AlphaVantageDeduplicationBson>
    {
        Task<bool> ExistsAsync(string hash, CancellationToken cancellationToken);
        Task<AlphaVantageDeduplicationBson> GetAsync(string hash, CancellationToken cancellationToken);
    }
}