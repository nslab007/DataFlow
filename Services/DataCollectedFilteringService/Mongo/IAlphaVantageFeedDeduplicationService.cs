using DataCollectedFilteringService.Mongo.Models;

namespace DataCollectedFilteringService.Mongo
{
    public interface IAlphaVantageFeedDeduplicationService
    {
        Task CreateAsync(AlphaVantageDeduplicationBson alphaVantageDeduplicationBson, CancellationToken cancellationToken);
        Task<bool> ExistsAsync(string hash, CancellationToken cancellationToken);
        Task<AlphaVantageDeduplicationBson> GetAsync(string hash, CancellationToken cancellationToken);
    }
}