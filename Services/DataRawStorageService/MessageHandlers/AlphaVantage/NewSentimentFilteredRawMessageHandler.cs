using DataCollectionService.Models.Vantage;
using DataRawStorageService.Models.Mongo.AlphaVantage;
using DataRawStorageService.Repositories.AlphaVantage;
using Kafka.Consumer.Handler;
using Models;
using System.Text.Json;
namespace DataRawStorageService.MessageHandlers.AlphaVantage
{
    public class NewSentimentFilteredRawMessageHandler : IMessageHandler<string>
    {
        private readonly IServiceScopeFactory serviceScopeFactory;
        private readonly ILogger<NewSentimentFilteredRawMessageHandler> logger;

        public NewSentimentFilteredRawMessageHandler(
            IServiceScopeFactory serviceScopeFactory,
            ILogger<NewSentimentFilteredRawMessageHandler> logger)
        {
            this.serviceScopeFactory = serviceScopeFactory;
            this.logger = logger;
        }

        public async Task HandleMessageAsync(string message, CancellationToken cancellationToken)
        {
            logger.LogDebug($"Received message: {message.Length} characters long.");
            var data = JsonSerializer.Deserialize<RawDataEnveloppe<AlphaVantageNewSentimentResult>>(message) ?? 
                throw new InvalidOperationException(
                    $"Failed to deserialize response to {typeof(AlphaVantageNewSentimentResult).Name}");
            if (data?.Data?.Feeds == null)
            {
                logger.LogError("The received feed is null or empty.");
                throw new InvalidOperationException("The received feed is null.");
            }

            using var serviceScope = serviceScopeFactory.CreateAsyncScope();
            /* As they are scoped and IMessageHandler is singleton */
            var newsSentimentResultRepository = serviceScope.ServiceProvider
                .GetRequiredService<INewsSentimentResultRepository>();
            var feedRepository = serviceScope.ServiceProvider
                .GetRequiredService<IFeedRepository>();

            logger.LogInformation($"Received message Id={data.MessageId}, Timestamp={data.Timestamp}");

            var bsonNewSentimentEnveloppe = new NewSentimentResultBson()
            {
                MessageId = data.MessageId,
                Timestamp = data.Timestamp,
                RelevanceScoreDefinition = data.Data.RelevanceScoreDefinition,
                SentimentScoreDefinition = data.Data.SentimentScoreDefinition,
                Tickers = data.Tickers
            };
            
            var bsonFeeds = new List<FeedBson>();
            foreach (var feed in data.Data.Feeds)
            {
                var feedBson = new FeedBson
                {
                    Title = feed.Title,
                    TimePublished = feed.TimePublished,
                    Authors = feed.Authors,
                    BannerImageUrl = feed.BannerImageUrl,
                    CategoryWithinSource = feed.CategoryWithinSource,
                    Url = feed.Url,
                    NewsSentimentResultMessageId = bsonNewSentimentEnveloppe.MessageId,
                    OverallSentimentLabel = feed.OverallSentimentLabel,
                    OverallSentimentScore = feed.OverallSentimentScore,
                    Source = feed.Source,
                    Summary = feed.Summary,
                    SourceDomain = feed.SourceDomain
                };
                bsonFeeds.Add(feedBson);
            }

            var existingKey = await newsSentimentResultRepository.GetByMessageIdAsync(data.MessageId, cancellationToken);
            if (existingKey != null)
            {
                logger.LogInformation($"[Message Id={data.MessageId} already exists. Skipping storage.");
            }
            else
            {
                await newsSentimentResultRepository.CreateAsync(bsonNewSentimentEnveloppe, cancellationToken);
            }
            await feedRepository.CreateManyAsync(bsonFeeds, cancellationToken);
            logger.LogInformation($"[DATA RAW STORE] Stored {bsonFeeds.Count} feeds for message Id={data.MessageId}.");
        }
    }
}
