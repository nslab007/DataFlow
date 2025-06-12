using Models.Resources.AlphaVantage;
namespace FrontalService.Communication.ApiServiceToService.Statistics
{
    public interface INewsSentimentCounterService
    {
        Task<FeedsSentimentCounterResource?> GetGlobalSentimentsCounterAsync(
            CancellationToken cancellationToken);
        Task<FeedsSentimentCounterResource?> GetDatedSentimentsCounterAsync(
            string idKeyDate,
            CancellationToken cancellationToken);
    }
}
