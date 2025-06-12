using Models.Resources.AlphaVantage;

namespace FrontalService.Communication.ApiServiceToService.Statistics
{
    public class NewsSentimentCounterService : INewsSentimentCounterService
    {
        private readonly HttpClient httpClient;
        public NewsSentimentCounterService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public async Task<FeedsSentimentCounterResource?> GetGlobalSentimentsCounterAsync(
            CancellationToken cancellationToken)
        {
            var counterResponse = await httpClient.GetAsync($"sentiments-counter/global", cancellationToken);
            counterResponse.EnsureSuccessStatusCode();
            var counter = await counterResponse.Content.ReadFromJsonAsync<FeedsSentimentCounterResource>();
            return counter;
        }

        public async Task<FeedsSentimentCounterResource?> GetDatedSentimentsCounterAsync(
            string idKeyDate,
            CancellationToken cancellationToken)
        {
            var counterResponse = await httpClient.GetAsync($"/sentiments-counter/id-key-date/{idKeyDate}", cancellationToken);
            counterResponse.EnsureSuccessStatusCode();
            var counter = await counterResponse.Content.ReadFromJsonAsync<FeedsSentimentCounterResource>();
            return counter;
        }
    }
}
