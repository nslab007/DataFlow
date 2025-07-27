using DataCollectedFilteringService.HashGeneration;
using DataCollectedFilteringService.Models.Mongo;
using DataCollectedFilteringService.Repositories;
using DataCollectionService.Models.Vantage;
using Kafka.Consumer.Handler;
using Kafka.Producer;
using Models;
using System.Text.Json;
namespace DataCollectedFilteringService.MessageHandlers
{
    public class AlphaVantageNewSentimentRawMessageHandler : IMessageHandler<string>
    {
        private readonly IKafkaProducerService<string> _kafkaProducer;
        private readonly IFeedHashGenerator feedHashGenerator;
        private readonly IServiceScopeFactory serviceScopeFactory;
        private readonly ILogger<AlphaVantageNewSentimentRawMessageHandler> logger;

        public AlphaVantageNewSentimentRawMessageHandler(
            IKafkaProducerService<string> kafkaProducer,
            IFeedHashGenerator feedHashGenerator,
            IServiceScopeFactory serviceScopeFactory,
            ILogger<AlphaVantageNewSentimentRawMessageHandler> logger)
        {
            _kafkaProducer = kafkaProducer;
            this.feedHashGenerator = feedHashGenerator;
            this.serviceScopeFactory = serviceScopeFactory;
            this.logger = logger;
        }
        public async Task HandleMessageAsync(string message, CancellationToken cancellationToken)
        {
            var data = JsonSerializer.Deserialize<RawDataEnveloppe<AlphaVantageNewSentimentResult>>(message);
            if (data == null)
            {
                logger.LogError("Failed to deserialize message to RawDataEnveloppe<AlphaVantageNewSentimentResult>.");
                throw new InvalidOperationException(
                    $"Failed to deserialize response to {typeof(AlphaVantageNewSentimentResult).Name}");
            }
            logger.LogDebug($"Received message Id={data.MessageId}, Timestamp={data.Timestamp}");

            await using var serviceScope = serviceScopeFactory.CreateAsyncScope();
            
            var deduplicationRepository = serviceScope
                .ServiceProvider.GetRequiredService<IAlphaVantageFeedDeduplicationRepository>();            

            var filteredFeeds = new List<Feed>();
            foreach (var feed in data.Data.Feeds)
            {
                var hash = await feedHashGenerator.GenerateHashAsync(
                    feed.Title,
                    feed.TimePublished.ToLongDateString(), 
                    cancellationToken);

                var existingKey = await deduplicationRepository.GetAsync(hash, cancellationToken);
                if (existingKey == null)
                {
                    logger.LogDebug($"New feed {existingKey} needs to be created.");
                    filteredFeeds.Add(feed);
                    await deduplicationRepository.CreateAsync(new AlphaVantageDeduplicationBson
                    {
                        Hash = hash,
                        PublishDateString = feed.TimePublished.ToLongDateString(),
                        Title = feed.Title,
                    }, cancellationToken);
                }                
            }

            data.Data.Feeds = filteredFeeds;
            if (data.Data.Feeds.Count == 0)
            {
                logger.LogInformation("No new feeds to process. There are only duplicates.");
                return;
            }

            logger.LogInformation($"There is {filteredFeeds.Count} new items.");
                        
            var filteredDataStr = JsonSerializer.Serialize(data);
            await _kafkaProducer.SendAsync(filteredDataStr, cancellationToken);
        }
    }
}
