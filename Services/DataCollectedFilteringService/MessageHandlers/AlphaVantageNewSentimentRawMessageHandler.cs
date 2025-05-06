using DataCollectedFilteringService.HashGeneration;
using DataCollectedFilteringService.Mongo;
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
        private readonly IAlphaVantageFeedDeduplicationService deduplicationService;
        private readonly IFeedHashGenerator feedHashGenerator;

        public AlphaVantageNewSentimentRawMessageHandler(
            IKafkaProducerService<string> kafkaProducer,
            IAlphaVantageFeedDeduplicationService deduplicationService,
            IFeedHashGenerator feedHashGenerator)
        {
            _kafkaProducer = kafkaProducer;
            this.deduplicationService = deduplicationService;
            this.feedHashGenerator = feedHashGenerator;
        }
        public async Task HandleMessageAsync(string message, CancellationToken cancellationToken)
        {
            var data = JsonSerializer.Deserialize<RawDataEnveloppe<AlphaVantageNewSentimentResult>>(message);
            if (data == null)
            {
                throw new InvalidOperationException(
                    $"Failed to deserialize response to {typeof(AlphaVantageNewSentimentResult).Name}");
            }


            var filteredFeeds = new List<Feed>();
            foreach (var feed in data.Data.Feeds)
            {
                var hash = feedHashGenerator.GenerateHash(feed.Title, feed.TimePublished.ToLongDateString());
                var existingKey = await deduplicationService.GetAsync(hash, cancellationToken);
                if (existingKey == null)
                {
                    filteredFeeds.Add(feed);
                    await deduplicationService.CreateAsync(new Mongo.Models.AlphaVantageDeduplicationBson
                    {
                        Hash = hash,
                        PublishDateString = feed.TimePublished.ToLongDateString(),
                        Title = feed.Title,
                    }, cancellationToken);
                }                
            }

            data.Data.Feeds = filteredFeeds;

            Console.WriteLine($"Received message with {data} items.");
            if (data.Data.Feeds.Count == 0)
            {
                Console.WriteLine("No new feeds to process.");
                return;
            }
            //await _kafkaProducer.SendAsync(message, cancellationToken);
            Console.WriteLine($"Send {data} items.");
        }
    }
}
