using Kafka.Consumer.Handler;
using Kafka.Producer;
using Models.Mapping;
using Models.Resources.AlphaVantage;
using StatisticsService.Models.Mongo;
using StatisticsService.Repositories;
namespace StatisticsService.MessageHandlers.AlphaVantage
{
    public class NewsSentimentTrustedFeedsMessageHandler : IMessageHandler<List<NewsSentimentFeedResource>>
    {
        private readonly IServiceScopeFactory serviceScopeFactory;
        private readonly IKafkaProducerService<List<FeedsSentimentCounterResource>> kafkaProducer;
        public NewsSentimentTrustedFeedsMessageHandler(
            IServiceScopeFactory serviceScopeFactory,
            IKafkaProducerService<List<FeedsSentimentCounterResource>> kafkaProducer)
        {
            this.serviceScopeFactory = serviceScopeFactory;
            this.kafkaProducer = kafkaProducer;
        }
        public async Task HandleMessageAsync(List<NewsSentimentFeedResource> message, CancellationToken cancellationToken)
        {
            using var scope = serviceScopeFactory.CreateScope();
            var feedsCounterRepository = scope.ServiceProvider.GetRequiredService<ISentimentCounterRepository>();

            var mapper = scope.ServiceProvider.GetRequiredService<
                IEntityResourceMapper<SentimentCountersBson, FeedsSentimentCounterResource>>();

            foreach (var feed in message)
            {
                Console.WriteLine($"[STATISTICS] Received feed={feed.Title} Lable={feed.OverallSentimentLabel}");

                await feedsCounterRepository.UpdatePerSentimentByFeedAsync(feed, cancellationToken);

                var globalCounter = await feedsCounterRepository.GetSentimentCounterGlobalAsync(cancellationToken);
                var currentFeedDatedCounter = await feedsCounterRepository.GetSentimentCounterByDateAsync(feed.TimePublished, cancellationToken);
                Console.WriteLine($"[STATISTICS] upserted -> {globalCounter}, {currentFeedDatedCounter}");

                var globalResource = mapper.MapToResource(globalCounter);
                var currentFeedDatedCounterResource = mapper.MapToResource(currentFeedDatedCounter);

                var counterUpdates = new List<FeedsSentimentCounterResource>{ globalResource, currentFeedDatedCounterResource };
                await kafkaProducer.SendAsync(counterUpdates, cancellationToken);
                Console.WriteLine($"[STATISTICS] sent.");
            }
            await Task.CompletedTask;
        }
    }
}
