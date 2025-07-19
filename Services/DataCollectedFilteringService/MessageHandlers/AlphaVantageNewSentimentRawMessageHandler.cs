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

        public AlphaVantageNewSentimentRawMessageHandler(
            IKafkaProducerService<string> kafkaProducer,
            IFeedHashGenerator feedHashGenerator,
            IServiceScopeFactory serviceScopeFactory)
        {
            _kafkaProducer = kafkaProducer;
            this.feedHashGenerator = feedHashGenerator;
            this.serviceScopeFactory = serviceScopeFactory;
        }
        public async Task HandleMessageAsync(string message, CancellationToken cancellationToken)
        {
            var data = JsonSerializer.Deserialize<RawDataEnveloppe<AlphaVantageNewSentimentResult>>(message);
            if (data == null)
            {
                throw new InvalidOperationException(
                    $"Failed to deserialize response to {typeof(AlphaVantageNewSentimentResult).Name}");
            }
            Console.WriteLine($"[DATA FILTERING] Received message.");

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
                Console.WriteLine("[DATA FILTERING] >>>>> No new feeds to process. Theres only duplicates.");
                return;
            }
            Console.WriteLine($"[DATA FILTERING] >>>>> There is {filteredFeeds.Count} new items.");
                        
            var filteredDataStr = JsonSerializer.Serialize(data);
            await _kafkaProducer.SendAsync(filteredDataStr, cancellationToken);
        }
    }
}
