using DataCollectionService.Models.Vantage;
using DataStorageService.Entities.Vantage;
using DataStorageService.Services;
using DataStorageService.StorageDbContext;
using Kafka.Consumer.Handler;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Models;

namespace DataStorageService.MessageHandlers
{
    public class AlphaVantageNewsSentimentProcessedMessageHandler : IMessageHandler<RawDataEnveloppe<AlphaVantageNewSentimentResult>>
    {
        private readonly IServiceScopeFactory _serviceScopeFactory;
        public AlphaVantageNewsSentimentProcessedMessageHandler(IServiceScopeFactory serviceScopeFactory)
        {
            _serviceScopeFactory = serviceScopeFactory;
        }
        public async Task HandleMessageAsync(RawDataEnveloppe<AlphaVantageNewSentimentResult> message, CancellationToken cancellationToken)
        {
            Console.WriteLine($"[DATA STORAGE] Received message Id={message.MessageId}, Timestamp={message.Timestamp}");
            var entity = new AlphaVantageNewSentimentResultEntity
            {
                MessageId = message.MessageId,
                /* Specify datatime Kind to be UTC */ 
                Timestamp = DateTime.SpecifyKind(message.Timestamp, DateTimeKind.Utc),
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

            using var scope = _serviceScopeFactory.CreateScope();
            var persistanceService = scope.ServiceProvider.GetRequiredService<INewSentimentPersitenceService> ();

            await persistanceService.CreateAsync(entity, cancellationToken);
        }
    }
}
