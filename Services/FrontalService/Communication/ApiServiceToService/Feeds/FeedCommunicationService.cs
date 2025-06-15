using Models.Resources.AlphaVantage;
namespace FrontalService.Communication.ApiServiceToService.Feeds
{
    public class FeedCommunicationService : IFeedCommunicationService
    {
        private readonly HttpClient _httpClient;
        public FeedCommunicationService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<NewsSentimentFeedResource?> GetAsync(long feedId, CancellationToken cancellationToken)
        {
            var feedResponse = await _httpClient.GetAsync($"/{feedId}", cancellationToken);
            feedResponse.EnsureSuccessStatusCode();
            var feed = await feedResponse.Content.ReadFromJsonAsync<NewsSentimentFeedResource>();
            return feed;
        }

        public async Task<List<NewsSentimentFeedResource>> GetLastestAsync(int count, CancellationToken cancellationToken)
        {
            var feedsResponse = await _httpClient.GetAsync($"/latest/{count}", cancellationToken);
            feedsResponse.EnsureSuccessStatusCode();
            var feeds = await feedsResponse.Content.ReadFromJsonAsync<List<NewsSentimentFeedResource>>(cancellationToken);
            return feeds ?? new List<NewsSentimentFeedResource>();
        }

        public async Task<List<NewsSentimentFeedResource>> GetAllAsync(CancellationToken cancellationToken)
        {
            var feedsResponse = await _httpClient.GetAsync($"/all", cancellationToken);
            feedsResponse.EnsureSuccessStatusCode();
            var feeds = await feedsResponse.Content.ReadFromJsonAsync<List<NewsSentimentFeedResource>>();
            return feeds ?? new List<NewsSentimentFeedResource>();
        }
    }
}
