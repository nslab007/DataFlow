using DataCollectionService.Models.Vantage;
using FrontalService.Communication;
using FrontalService.MessageHandlers.AlphaVantage;
using FrontalService.Settings;
using Kafka.Producer;
using Kafka.Shared.Settings;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace FrontalService
{
    public static class AssemblyInitializer
    {
        public static void AddFrontalService(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddKafkaConsumer<List<Feed>, NewsSentimentTrustedFeedsMessageHandler>(configuration);

            var l = configuration.GetSection(DataProviderSettings.DataProvider);

            services.Configure<DataProviderSettings>(configuration.GetSection(DataProviderSettings.DataProvider));
            services.AddHttpClient<IFeedCommunicationService, FeedCommunicationService>((provider, client) =>
            {
                var settingsOptions = provider.GetRequiredService<IOptions<DataProviderSettings>>();
                var baseAddress = new Uri(new Uri(settingsOptions.Value.Server), settingsOptions.Value.FeedApiUrl);
                client.BaseAddress = baseAddress;
            });
        }
    }
}
