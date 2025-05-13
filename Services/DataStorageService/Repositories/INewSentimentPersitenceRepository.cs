using DataStorageService.Entities.Vantage;

namespace DataStorageService.Services
{
    public interface INewSentimentPersitenceRepository
    {
        Task CreateAsync(AlphaVantageNewSentimentResultEntity entity, CancellationToken cancellationToken);
    }
}