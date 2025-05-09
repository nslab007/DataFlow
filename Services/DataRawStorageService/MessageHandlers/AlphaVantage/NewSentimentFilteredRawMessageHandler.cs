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
        private readonly INewsSentimentResultRepository newsSentimentResultRepository;
        private readonly IFeedRepository feedRepository;

        public NewSentimentFilteredRawMessageHandler(
            INewsSentimentResultRepository newsSentimentResultRepository, 
            IFeedRepository feedRepository)
        {
            this.newsSentimentResultRepository = newsSentimentResultRepository;
            this.feedRepository = feedRepository;
        }
        public async Task HandleMessageAsync(string message, CancellationToken cancellationToken)
        {
            var data = JsonSerializer.Deserialize<RawDataEnveloppe<AlphaVantageNewSentimentResult>>(message) ?? 
                throw new InvalidOperationException(
                    $"Failed to deserialize response to {typeof(AlphaVantageNewSentimentResult).Name}");
            if (data?.Data?.Feeds == null)
            {
                throw new InvalidOperationException("The received feed is null.");
            }

            var bsonNewSentimentEnveloppe = new NewSentimentResultBson()
            {
                MessageId = data.MessageId,
                Timestamp = data.Timestamp,
                RelevanceScoreDefinition = data.Data.RelevanceScoreDefinition,
                SentimentScoreDefinition = data.Data.SentimentScoreDefinition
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

            await newsSentimentResultRepository.CreateAsync(bsonNewSentimentEnveloppe, cancellationToken);
            await feedRepository.CreateManyAsync(bsonFeeds, cancellationToken);
            Console.WriteLine($"Received message with {data} items.");
        }
    }
}
