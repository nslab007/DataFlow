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
            var provider = scope.ServiceProvider;
            var sentimentCounterRepository = provider.GetRequiredService<ISentimentCounterRepository>();
            var tickerCounterRepository = provider.GetRequiredService<ITickerCounterRepository>();

            var mapper = provider
                .GetRequiredService<
                    IEntityResourceMapper<
                        SentimentCountersBson,
                        FeedsSentimentCounterResource>>();

            foreach (var feed in message)
            {
                Console.WriteLine($"[STATISTICS] Received feed={feed.Title} Lable={feed.OverallSentimentLabel}");
                await UpdateSentimentCounterAndPublish(
                    sentimentCounterRepository,
                    mapper, 
                    feed,
                    cancellationToken);

                await UpdateTickerCounterAndPublish(
                    tickerCounterRepository,
                    mapper, 
                    feed,
                    cancellationToken);
            }
            await Task.CompletedTask;
        }

        private async Task UpdateSentimentCounterAndPublish(
            ISentimentCounterRepository sentimentCounterRepository,
            IEntityResourceMapper<SentimentCountersBson, FeedsSentimentCounterResource> mapper, 
            NewsSentimentFeedResource feed, CancellationToken cancellationToken)
        {
            // update
            await sentimentCounterRepository
                .UpdatePerSentimentByFeedAsync(feed, cancellationToken);

            // get
            var globalCounter = await sentimentCounterRepository
                .GetSentimentCounterGlobalAsync(cancellationToken);
            var currentFeedDatedCounter = await sentimentCounterRepository
                .GetSentimentCounterByDateAsync(feed.TimePublished, cancellationToken);

            Console.WriteLine($"[STATISTICS] upserted sentiment -> {globalCounter}, {currentFeedDatedCounter}");

            var globalResource = mapper.MapToResource(globalCounter);
            var currentFeedDatedCounterResource = mapper.MapToResource(currentFeedDatedCounter);

            var counterUpdates = new List<FeedsSentimentCounterResource> { globalResource, currentFeedDatedCounterResource };
            await kafkaProducer.SendAsync(counterUpdates, cancellationToken);
            Console.WriteLine($"[STATISTICS] sentiment sent.");
        }

        private async Task UpdateTickerCounterAndPublish(
            ITickerCounterRepository tickerCounterRepo, 
            IEntityResourceMapper<SentimentCountersBson, FeedsSentimentCounterResource> mapper, 
            NewsSentimentFeedResource feed,
            CancellationToken cancellationToken)
        {         
            await tickerCounterRepo.UpsertTickerCounterByIdKeyAsync(
                "global",
                feed.Tickers,
                cancellationToken);

            var globalCounter = 
                await tickerCounterRepo.GetTickerCounterGlobalAsync(cancellationToken);

            Console.WriteLine($"[STATISTICS] upserted ticker counter -> {globalCounter}");

            Console.WriteLine($"[STATISTICS] ticker counter sent.");
        }
    }
}
