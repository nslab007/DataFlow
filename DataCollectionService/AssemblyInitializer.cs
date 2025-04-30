using DataCollectionService.Configurations;
using DataCollectionService.Configurations.AlphaVantage;
using DataCollectionService.Models.Vantage;
using DataCollectionService.Services.Operations.AlphaVantage;
using DataCollectionService.Services.Operations.Bases;
using DataCollectionService.Services.Workers;
using Kafka.Producer;
using Microsoft.Extensions.Options;

namespace DataCollectionService
{
    public static class AssemblyInitializer
    {
        public static void AddDataProviderListener(this IServiceCollection services, IConfiguration configuration) 
        {
            services.Configure<AlphaVantageOptions>(configuration.GetSection($"DataSources:{AlphaVantageOptions.AlphaVantage}"));
            services.AddHttpClient<IDataCollectorService<AlphaVantageNewSentimentResult>, AlphaVantageCollectorService>((provider, httpClient) =>
            {
                var options = provider.GetService<IOptions<AlphaVantageOptions>>();
                httpClient.BaseAddress = new Uri(options.Value.BaseUrl);
            });
        }

        public static void ConfigureWorkers<T>(this IServiceCollection services, IConfiguration configuration) where T : BackgroundService
        {
            services.AddKafkaProducer<string>(configuration); // raw json
            services.AddHostedService<T>();
        }
    }
}
