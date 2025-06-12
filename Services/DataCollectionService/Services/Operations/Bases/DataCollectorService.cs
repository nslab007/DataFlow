using DataCollectionService.Configurations;
using DataCollectionService.Models.Vantage;
using Kafka.Producer;
using Microsoft.Extensions.Options;
using Models;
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

        protected abstract string GetUrl();

        protected DataCollectorService(
            HttpClient httpClient,
            IOptions<TOptions> options,
            IKafkaProducerService<string> kafkaProducerService)
        {
            this.httpClient = httpClient;
            this.options = options;
            this.kafkaProducerService = kafkaProducerService;
        }

        public async Task<T> CollectAsync(CancellationToken cancellationToken)
        {
            var result = await httpClient.GetAsync(GetUrl(), cancellationToken);
            result.EnsureSuccessStatusCode();

            var stream = await result.Content.ReadAsStreamAsync(cancellationToken);
            var data = await JsonSerializer.DeserializeAsync<T>(stream, cancellationToken: cancellationToken);

            if (data == null)
            {
                throw new InvalidOperationException($"Failed to deserialize response to {typeof(T).Name}");
            }
            return data;
        }

        public async Task<string> CollectRawAsync(CancellationToken cancellationToken)
        {
            var result = await httpClient.GetAsync(GetUrl(), cancellationToken);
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
                ["data"] = JsonNode.Parse(dataStr)
            };

            var enrichedDataStr = enrichedJsonObject.ToJsonString();            
            return enrichedDataStr;
        }

        public async Task CollectAndPublishAsync(CancellationToken cancellationToken)
        {
            var data = await CollectRawAsync(cancellationToken);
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

            var envelopped = new RawDataEnveloppe<AlphaVantageNewSentimentResult>()
            {
                MessageId = Guid.NewGuid(),
                Timestamp = DateTime.Now,
                Data = fakeDataObj
            };

            return JsonSerializer.Serialize(envelopped, jsonSerializerOptions);
        }
    }
}
