using DataCollectionService.Models.Vantage;
using FrontalService.MessageHandlers.AlphaVantage;
using Kafka.Producer;

namespace FrontalService
{
    public static class AssemblyInitializer
    {
        public static void AddFrontalService(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddKafkaConsumer<List<Feed>, NewsSentimentTrustedFeedsMessageHandler>(configuration);
        }
    }
}
