using DataCollectionService.Configurations;
using DataCollectionService.Configurations.AlphaVantage;
using DataCollectionService.Models.Vantage;
using DataCollectionService.Services;
using DataCollectionService.Services.AlphaVantage;
using Microsoft.Extensions.Options;

namespace DataCollectionService
{
    public static class AssemblyInitializer
    {
        public static void Configure(this IServiceCollection services, IConfiguration configuration) 
        {
            services.Configure<AlphaVantageOptions>(configuration.GetSection($"DataSources:{AlphaVantageOptions.AlphaVantage}"));
            services.AddHttpClient<IDataCollectorService<AlphaVantageNewSentimentResult>, AlphaVantageCollectorService>((provider, httpClient) =>
            {
                var options = provider.GetService<IOptions<AlphaVantageOptions>>();
                httpClient.BaseAddress = new Uri(options.Value.BaseUrl);
            });
            services.ConfigureKafka();
        }

        public static void ConfigureWorkers(this IServiceCollection services)
        {
            services.AddHostedService<WorkerService<AlphaVantageNewSentimentResult, AlphaVantageOptions>>();
        }

        public static void ConfigureKafka(this IServiceCollection services)
        {
            services.AddSingleton<IKafkaProducerService, KafkaProducerService>();
        }
    }
}
