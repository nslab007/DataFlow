using Models.Resources.AlphaVantage;

namespace FrontalService.Communication.ApiServiceToService.Feeds
{
    public interface IFeedCommunicationService
    {
        Task<List<NewsSentimentFeedResource>> GetAllAsync(CancellationToken cancellationToken);
        Task<NewsSentimentFeedResource?> GetAsync(long feedId, CancellationToken cancellationToken);
        Task<List<NewsSentimentFeedResource>> GetLastestAsync(int count, CancellationToken cancellationToken);
    }
}