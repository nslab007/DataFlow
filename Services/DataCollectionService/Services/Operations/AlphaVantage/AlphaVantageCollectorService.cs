using DataCollectionService.Configurations.AlphaVantage;
using DataCollectionService.Models.Vantage;
using DataCollectionService.Services.Operations.Bases;
using Kafka.Producer;
using Microsoft.Extensions.Options;

namespace DataCollectionService.Services.Operations.AlphaVantage
{
    public class AlphaVantageCollectorService :
        DataCollectorService<AlphaVantageNewSentimentResult, AlphaVantageOptions>,
        IDataCollectorService<AlphaVantageNewSentimentResult>
    {
        public AlphaVantageCollectorService(
            HttpClient httpClient,
            IOptions<AlphaVantageOptions> options,
            IKafkaProducerService<string> kafkaProducerService)
            : base(httpClient, options, kafkaProducerService) { }
        protected override string GetUrl()
        {
            if (options.Value is not AlphaVantageOptions configurations)
            {
                throw new ArgumentNullException(nameof(configurations), "AlphaVantageOptions cannot be null");
            }
            var function = $"?function={configurations.Function}";
            var tickers = $"&tickers={configurations.Tickers}";
            var apiKey = $"&apikey={configurations.ApiKey}";
            var limit = $"&limit={configurations.DataLimit}";
            return $"{function}{tickers}{limit}{apiKey}";
        }
    }
}
