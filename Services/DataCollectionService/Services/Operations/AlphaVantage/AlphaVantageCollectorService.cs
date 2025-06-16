using DataCollectionService.Configurations.AlphaVantage;
using DataCollectionService.Models.Vantage;
using DataCollectionService.Services.Operations.Bases;
using Kafka.Producer;
using Microsoft.Extensions.Options;
using Models.DataCollection;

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
            : base(httpClient, options, kafkaProducerService) 
        {
            
        }
        protected override string GetUrl(IngestionConfigurationResource ingestionConfigurationResource)
        {
            if (options.Value is not AlphaVantageOptions configurations)
            {
                throw new ArgumentNullException(nameof(configurations), "AlphaVantageOptions cannot be null");
            }
            var function = $"?function={ingestionConfigurationResource.Function}";
            var tickers = $"&tickers={ingestionConfigurationResource.Tickers}";
            var apiKey = $"&apikey={configurations.ApiKey}";
            var limit = $"&limit={configurations.DataLimit}";
            return $"{function}{tickers}{limit}{apiKey}";
        }
    }
}
