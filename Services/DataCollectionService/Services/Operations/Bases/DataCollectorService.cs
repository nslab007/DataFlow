using DataCollectionService.Configurations;
using Kafka.Producer;
using Microsoft.Extensions.Options;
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
    }
}
