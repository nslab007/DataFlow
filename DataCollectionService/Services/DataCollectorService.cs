using DataCollectionService.Configurations;
using Microsoft.Extensions.Options;

namespace DataCollectionService.Services
{
    public class DataCollectorService : IDataCollectorService
    {
        private readonly HttpClient httpClient;
        private readonly IOptions<AlphaVantageOptions> options;

        public DataCollectorService(HttpClient httpClient, IOptions<AlphaVantageOptions> options)
        {
            this.httpClient = httpClient;
            this.options = options;
        }

        public async Task CollectAsync()
        {
            await Task.CompletedTask;
        }

        public async Task<string> CollectRawAsync()
        {
            var configurations = options.Value;
            var function = $"?function={configurations.Function}";
            var tickers = $"&tickers={configurations.Tickers}";
            var apiKey = $"&apikey={configurations.ApiKey}";
            var response = await httpClient.GetStringAsync($"{function}{tickers}{apiKey}");
            return response;
        }
    }
}
