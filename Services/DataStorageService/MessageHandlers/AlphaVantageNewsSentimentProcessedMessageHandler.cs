using DataCollectionService.Models.Vantage;
using DataStorageService.Entities.Vantage;
using DataStorageService.Services;
using Kafka.Consumer.Handler;
using Kafka.Producer;
using Models;
using Models.Mapping;
using Models.Resources.AlphaVantage;
namespace DataStorageService.MessageHandlers
{
    public class AlphaVantageNewsSentimentProcessedMessageHandler : IMessageHandler<RawDataEnveloppe<AlphaVantageNewSentimentResult>>
    {
        private readonly IServiceScopeFactory _serviceScopeFactory;
        private readonly IKafkaProducerService<List<NewsSentimentFeedResource>> _kafkaProducerService;
        public AlphaVantageNewsSentimentProcessedMessageHandler(
            IServiceScopeFactory serviceScopeFactory,
            IKafkaProducerService<List<NewsSentimentFeedResource>> kafkaProducerService)
        {
            _serviceScopeFactory = serviceScopeFactory;
            _kafkaProducerService = kafkaProducerService;
        }
        public async Task HandleMessageAsync(RawDataEnveloppe<AlphaVantageNewSentimentResult> message, CancellationToken cancellationToken)
        {
            if ((message?.Data?.Feeds?.Count ?? 0) == 0)
            {
                Console.WriteLine($"[DATA STORAGE] Received null or empty feeds.");
                return;
            }

            Console.WriteLine($"[DATA STORAGE] Received message Id={message.MessageId}, Timestamp={message.Timestamp}");
            var entity = new AlphaVantageNewSentimentResultEntity
            {
                MessageId = message.MessageId,
                /* Specify datatime Kind to be UTC */ 
                Timestamp = DateTime.SpecifyKind(message.Timestamp, DateTimeKind.Utc),
                Tickers = message.Tickers,

                Items = message.Data.Items,
                SentimentScoreDefinition = message.Data.SentimentScoreDefinition,
                RelevanceScoreDefinition = message.Data.RelevanceScoreDefinition,
                Feeds = message.Data.Feeds.Select(feed => new FeedEntity
                {
                    Title = feed.Title,
                    Url = feed.Url,
                    Source = feed.Source,
                    Authors = feed.Authors,
                    BannerImageUrl = feed.BannerImageUrl,
                    CategoryWithinSource = feed.CategoryWithinSource,
                    OverallSentimentScore = feed.OverallSentimentScore,
                    OverallSentimentLabel = feed.OverallSentimentLabel,
                    SourceDomain = feed.SourceDomain,
                    Summary = feed.Summary,
                    TimePublished = DateTime.SpecifyKind(feed.TimePublished, DateTimeKind.Utc),
                }).ToList()
            };

            /* ServiceScopeFactory is required as this handler is a singleton and a Scoped service is called */
            using var scope = _serviceScopeFactory.CreateScope();
            var persistenceRepository = scope.ServiceProvider.GetRequiredService<INewSentimentPersitenceRepository> ();

            await persistenceRepository.CreateAsync(entity, cancellationToken);
            Console.WriteLine($"[DATA STORAGE] stored {message.Data.Feeds.Count}");

            /* map to resources then publish */
            var entityToResourceMapper = scope.ServiceProvider.GetRequiredService<IEntityResourceMapper<FeedEntity, NewsSentimentFeedResource>>();
            var feedResources = entity.Feeds?
                .Select(x => 
                {
                    var resource = entityToResourceMapper.MapToResource(x);
                    resource.Tickers = entity.Tickers; // Set the Tickers field from the parent entity
                    return resource;
                }).ToList() ?? [];

            if (feedResources.Count == 0)
            {
                Console.WriteLine($"[DATA STORAGE] No feeds to send after mapping. Skipping Kafka publish.");
                return;
            }

            await _kafkaProducerService.SendAsync(feedResources, cancellationToken);
            Console.WriteLine($"[DATA STORAGE] sent {message.Data.Feeds.Count}");
        }
    }
}
