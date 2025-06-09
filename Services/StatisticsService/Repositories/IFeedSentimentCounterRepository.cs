using DataCollectedFilteringService.Mongo;
using Models.Resources.AlphaVantage;
using StatisticsService.Models.Mongo;

namespace StatisticsService.Repositories
{
    public interface IFeedSentimentCounterRepository : IEntityRepository<FeedSentimentCountersBson> 
    {
        Task<FeedSentimentCountersBson> GetByDateAsync(DateTime date, CancellationToken cancellationToken);
        Task<FeedSentimentCountersBson> GetByIdKeyAsync(string idKey, CancellationToken cancellationToken);
        Task<FeedSentimentCountersBson> GetGlobalAsync(CancellationToken cancellationToken);
        Task UpdateByFeedAsync(NewsSentimentFeedResource newsSentimentFeedResource, CancellationToken cancellationToken);
    }
}
