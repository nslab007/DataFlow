using DataStorageService.DTOs;
using DataStorageService.Entities.Vantage;

namespace DataStorageService.Services
{
    public interface INewSentimentPersitenceRepository
    {
        Task CreateAsync(AlphaVantageNewSentimentResultEntity entity, CancellationToken cancellationToken);
        Task<List<FeedDto>?> GetAllAsync(CancellationToken cancellationToken);
        Task<FeedDto?> GetByIdAsync(long feedId, CancellationToken cancellationToken);
        Task<List<FeedDto>?> GetLatestAsync(int count, CancellationToken cancellationToken);
    }
}