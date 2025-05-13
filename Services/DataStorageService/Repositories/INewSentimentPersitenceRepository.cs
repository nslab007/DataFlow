using DataStorageService.Entities.Vantage;

namespace DataStorageService.Services
{
    public interface INewSentimentPersitenceRepository
    {
        Task CreateAsync(AlphaVantageNewSentimentResultEntity entity, CancellationToken cancellationToken);
        Task<List<FeedEntity>?> GetAllAsync(CancellationToken cancellationToken);
        Task<FeedEntity?> GetByIdAsync(long feedId, CancellationToken cancellationToken);
        Task<List<FeedEntity>?> GetLatestAsync(int count, CancellationToken cancellationToken);
    }
}