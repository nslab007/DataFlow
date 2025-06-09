using Kafka.Producer;
using Models.Resources.AlphaVantage;
using StatisticsService.MessageHandlers.AlphaVantage;

namespace StatisticsService
{
    public static class AssemblyInitializer
    {
        public static void AddStatisticsDependencies(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddKafkaConsumer<List<NewsSentimentFeedResource>, NewsSentimentTrustedFeedsMessageHandler>(configuration, "NewsSentimentTrustedFeed");
            services.AddKafkaProducer<List<NewsSentimentFeedResource>>(configuration);
        }
    }
}
