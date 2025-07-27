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
        private readonly ILogger<AlphaVantageNewsSentimentProcessedMessageHandler> logger;

        public AlphaVantageNewsSentimentProcessedMessageHandler(
            IServiceScopeFactory serviceScopeFactory,
            IKafkaProducerService<List<NewsSentimentFeedResource>> kafkaProducerService,
            ILogger<AlphaVantageNewsSentimentProcessedMessageHandler> logger)
        { 
            _serviceScopeFactory = serviceScopeFactory;
            _kafkaProducerService = kafkaProducerService;
            this.logger = logger;
        }
        public async Task HandleMessageAsync(RawDataEnveloppe<AlphaVantageNewSentimentResult> message, CancellationToken cancellationToken)
        {
            if ((message?.Data?.Feeds?.Count ?? 0) == 0)
            {
                logger.LogWarning($"Received message with no feeds. MessageId={message?.MessageId}, Timestamp={message?.Timestamp}");
                return;
            }

            logger.LogInformation($"Processing message with Id={message.MessageId}, Timestamp={message.Timestamp}");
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
            logger.LogInformation(
                $"Stored {message.Data.Feeds.Count}" +
                $" feeds for message Id={message.MessageId}, " +
                $"Timestamp={message.Timestamp}");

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
                logger.LogWarning($"No feeds to send after mapping. MessageId={message.MessageId}, Timestamp={message.Timestamp}");
                return;
            }

            await _kafkaProducerService.SendAsync(feedResources, cancellationToken);
            logger.LogInformation($"Sent {feedResources.Count} feeds for message Id={message.MessageId}, Timestamp={message.Timestamp}");
        }
    }
}
