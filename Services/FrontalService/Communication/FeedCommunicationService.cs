using DataCollectionService.Models.Vantage;
namespace FrontalService.Communication
{
    public class FeedCommunicationService : IFeedCommunicationService
    {
        private readonly HttpClient _httpClient;
        public FeedCommunicationService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<Feed?> GetAsync(long feedId, CancellationToken cancellationToken)
        {
            var feedResponse = await _httpClient.GetAsync($"/{feedId}", cancellationToken);
            feedResponse.EnsureSuccessStatusCode();
            var feed = await feedResponse.Content.ReadFromJsonAsync<Feed>();
            return feed;
        }

        public async Task<List<Feed>> GetLastestAsync(int count, CancellationToken cancellationToken)
        {
            var feedsResponse = await _httpClient.GetAsync($"/latest/{count}", cancellationToken);
            feedsResponse.EnsureSuccessStatusCode();
            var feeds = await feedsResponse.Content.ReadFromJsonAsync<List<Feed>>();
            return feeds ?? new List<Feed>();
        }

        public async Task<List<Feed>> GetAllAsync(CancellationToken cancellationToken)
        {
            var feedsResponse = await _httpClient.GetAsync($"/all", cancellationToken);
            feedsResponse.EnsureSuccessStatusCode();
            var feeds = await feedsResponse.Content.ReadFromJsonAsync<List<Feed>>();
            return feeds ?? new List<Feed>();
        }
    }
}
