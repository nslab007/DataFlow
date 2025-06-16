using DataCollectionService.Configurations;
using DataCollectionService.Models.Vantage;
using DataCollectionService.Services.DataAccessServices;
using Kafka.Producer;
using Microsoft.Extensions.Options;
using Models;
using Models.DataCollection;
using Sample.Data;
using System.Text.Json;
using System.Text.Json.Nodes;
namespace DataCollectionService.Services.Operations.Bases
{
    public abstract class DataCollectorService<T, TOptions>
        where TOptions : CollectorOptions
        where T : class, new()
    {
        protected readonly HttpClient httpClient;
        protected readonly IOptions<TOptions> options;
        private readonly IKafkaProducerService<string> kafkaProducerService;

        protected abstract string GetUrl(IngestionConfigurationResource ingestionConfigurationResource);

        protected DataCollectorService(
            HttpClient httpClient,
            IOptions<TOptions> options,
            IKafkaProducerService<string> kafkaProducerService)
        {
            this.httpClient = httpClient;
            this.options = options;
            this.kafkaProducerService = kafkaProducerService;
        }

        public async Task<T> CollectAsync(
            IngestionConfigurationResource ingestionConfigurationResource, 
            CancellationToken cancellationToken)
        {
            var result = await httpClient.GetAsync(GetUrl(ingestionConfigurationResource), cancellationToken);

            result.EnsureSuccessStatusCode();

            var stream = await result.Content.ReadAsStreamAsync(cancellationToken);
            var data = await JsonSerializer.DeserializeAsync<T>(stream, cancellationToken: cancellationToken);

            if (data == null)
            {
                throw new InvalidOperationException($"Failed to deserialize response to {typeof(T).Name}");
            }
            return data;
        }

        public async Task<string> CollectRawAsync(
            IngestionConfigurationResource ingestionConfigurationResource,
            CancellationToken cancellationToken)
        {
            var result = await httpClient.GetAsync(GetUrl(ingestionConfigurationResource), cancellationToken);
            result.EnsureSuccessStatusCode();

            var dataStr = await result.Content.ReadAsStringAsync(cancellationToken);
            if (dataStr == null)
            {
                throw new InvalidOperationException($"Failed to deserialize response to {typeof(T).Name}");
            }

            /* Add enveloppe, timestamp and messageId field in the received json for audit trail */
            var messageId = Guid.NewGuid().ToString();
            var enrichedJsonObject = new JsonObject
            {
                ["messageId"] = messageId,
                ["timestamp"] = DateTime.UtcNow.ToString("o"),
                ["data"] = JsonNode.Parse(dataStr),
                ["tickers"] = ingestionConfigurationResource.Tickers
            };

            var enrichedDataStr = enrichedJsonObject.ToJsonString();            
            return enrichedDataStr;
        }

        public async Task CollectAndPublishAsync(
            IngestionConfigurationResource ingestionConfigurationResource,
            CancellationToken cancellationToken)
        {
            var data = await CollectRawAsync(ingestionConfigurationResource, cancellationToken);
            await kafkaProducerService.SendAsync(data, cancellationToken);
        }

        public async Task CollectAndPublishFakeDataAsync(CancellationToken cancellationToken)
        {
            var fakeData = JsonResourceLoader.LoadSampleJson();
            var dataStr = AlterFakeData(fakeData, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
            await kafkaProducerService.SendAsync(dataStr, cancellationToken);
        }

        private List<string> sentimentLabels = new List<string>         {
            "Neutral",
            "Bearish",
            "Bullish",
            "Somewhat-Bearish",
            "Somewhat-Bullish"
        };
        private List<string> tickers = new List<string>         {
            "AAPL",
            "MSFT",
            "AMZN",
            "GOOG",
            "BTC-USD"
        };
        public string AlterFakeData(string fakeData, JsonSerializerOptions jsonSerializerOptions)
        {
            var fakeDataObj = JsonSerializer.Deserialize<AlphaVantageNewSentimentResult>(fakeData, jsonSerializerOptions);
            if (fakeDataObj?.Feeds?.FirstOrDefault() == null)
            {
                throw new InvalidOperationException("No feeds found in the fake data.");
            }

            var changingField = $"{DateTime.Now.ToLongDateString()}-{DateTime.Now.ToLongTimeString()}-";

            var updatedFeed = fakeDataObj.Feeds.First();
            fakeDataObj.Feeds.RemoveAt(1);
            updatedFeed.Title = changingField + updatedFeed.Title;
            updatedFeed.Summary = changingField + updatedFeed.Summary;
            var randomIdx = new Random().Next(0, 5);            
            updatedFeed.OverallSentimentLabel = sentimentLabels[randomIdx];

            randomIdx = new Random().Next(0, 5);
            var envelopped = new RawDataEnveloppe<AlphaVantageNewSentimentResult>()
            {
                MessageId = Guid.NewGuid(),
                Timestamp = DateTime.Now,
                Data = fakeDataObj,
                Tickers = tickers[randomIdx]
            };

            return JsonSerializer.Serialize(envelopped, jsonSerializerOptions);
        }
    }
}
