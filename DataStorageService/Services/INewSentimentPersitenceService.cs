using DataStorageService.Entities.Vantage;

namespace DataStorageService.Services
{
    public interface INewSentimentPersitenceService
    {
        Task CreateAsync(AlphaVantageNewSentimentResultEntity entity, CancellationToken cancellationToken);
    }
}