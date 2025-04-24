using DataCollectionService.Configurations.AlphaVantage;
using DataCollectionService.Models.Vantage;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace DataCollectionService.Services.AlphaVantage
{
    public class AlphaVantageCollectorService : DataCollectorService<AlphaVantageNewSentimentResult, AlphaVantageOptions>, IDataCollectorService<AlphaVantageNewSentimentResult>
    {
        public AlphaVantageCollectorService(HttpClient httpClient, IOptions<AlphaVantageOptions> options) : base(httpClient, options)
        {
        }
        protected override string GetUrl()
        {
            if (options.Value is not AlphaVantageOptions configurations)
            {
                throw new ArgumentNullException(nameof(configurations), "AlphaVantageOptions cannot be null");
            }
            var function = $"?function={configurations.Function}";
            var tickers = $"&tickers={configurations.Tickers}";
            var apiKey = $"&apikey={configurations.ApiKey}";
            return $"{function}{tickers}{apiKey}";
        }
    }
}
