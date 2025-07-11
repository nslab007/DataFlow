using Kafka.Consumer.Handler;
using Kafka.Producer;
using Models.Mapping;
using Models.Resources.AlphaVantage;
using StatisticsService.Models.Mongo;
using StatisticsService.Repositories;
namespace StatisticsService.MessageHandlers.AlphaVantage
{
    public class NewsSentimentTrustedFeedsMessageHandler(
        IServiceScopeFactory serviceScopeFactory,
        IKafkaProducerService<List<FeedsSentimentCounterResource>> sentimentCounterProducer,
        IKafkaProducerService<List<CounterPerTickerResource>> tickerCounterProducer) 
        : IMessageHandler<List<NewsSentimentFeedResource>>
    {
        private readonly IServiceScopeFactory serviceScopeFactory = serviceScopeFactory;
        private readonly IKafkaProducerService<List<FeedsSentimentCounterResource>> kafkaProducer = sentimentCounterProducer;

        public async Task HandleMessageAsync(List<NewsSentimentFeedResource> message, CancellationToken cancellationToken)
        {
            using var scope = serviceScopeFactory.CreateScope();
            var provider = scope.ServiceProvider;
            var sentimentCounterRepository = provider.GetRequiredService<ISentimentCounterRepository>();
            var tickerCounterRepository = provider.GetRequiredService<ITickerCounterRepository>();

            var sentimentCounterMapper = provider.GetRequiredService<
                IEntityResourceMapper<SentimentCountersBson,FeedsSentimentCounterResource>>();

            var tickerCounterMapper = provider.GetRequiredService<
                    IEntityResourceMapper<CounterPerTickerBson, CounterPerTickerResource>>();

            foreach (var feed in message)
            {
                Console.WriteLine($"[STATISTICS] Received feed={feed.Title} Lable={feed.OverallSentimentLabel}");
                await UpdateSentimentCounterAndPublish(
                    sentimentCounterRepository,
                    sentimentCounterMapper, 
                    feed,
                    cancellationToken);

                await UpdateTickerCounterAndPublish(
                    tickerCounterRepository,
                    tickerCounterMapper, 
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
            IEntityResourceMapper<CounterPerTickerBson, CounterPerTickerResource> mapper, 
            NewsSentimentFeedResource feed,
            CancellationToken cancellationToken)
        {         
            await tickerCounterRepo.UpsertTickerCounterByIdKeyAsync(
                "global",
                feed.Tickers,
                cancellationToken);

            var globalCounter = 
                await tickerCounterRepo.GetTickerCounterGlobalAsync(cancellationToken);

            var resource = mapper.MapToResource(globalCounter);
            Console.WriteLine($"[STATISTICS] upserted ticker counter -> {globalCounter}");
            await tickerCounterProducer.SendAsync(
                new List<CounterPerTickerResource> { resource },
                cancellationToken);
            Console.WriteLine($"[STATISTICS] ticker counter sent.");
        }
    }
}
