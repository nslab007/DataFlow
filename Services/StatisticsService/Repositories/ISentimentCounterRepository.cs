using DataCollectedFilteringService.Mongo;
using Models.Resources.AlphaVantage;
using StatisticsService.Models.Mongo;

namespace StatisticsService.Repositories
{
    public interface ISentimentCounterRepository : IEntityRepository<SentimentCountersBson> 
    {
        Task<SentimentCountersBson> GetSentimentCounterByDateAsync(DateTime date, CancellationToken cancellationToken);
        Task<SentimentCountersBson> GetSentimentCounterByIdKeyAsync(string idKey, CancellationToken cancellationToken);
        Task<SentimentCountersBson> GetSentimentCounterGlobalAsync(CancellationToken cancellationToken);
        Task UpdatePerSentimentByFeedAsync(NewsSentimentFeedResource newsSentimentFeedResource, CancellationToken cancellationToken);
    }
}
