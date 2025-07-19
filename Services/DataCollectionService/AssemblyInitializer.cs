using DataCollectionService.Configurations.AlphaVantage;
using DataCollectionService.Entities;
using DataCollectionService.Mappers;
using DataCollectionService.Models.Vantage;
using DataCollectionService.Repositories;
using DataCollectionService.Services.DataAccessServices;
using DataCollectionService.Services.Operations.AlphaVantage;
using DataCollectionService.Services.Operations.Bases;
using DataCollectionService.Services.Workers.FakeWorker;
using Kafka.Producer;
using Microsoft.Extensions.Options;
using Models.DataCollection;
using Models.Mapping;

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
            services.AddKafkaProducer<string>(configuration, "RawFeeds"); // raw json
            services.AddDataCollectionServiceDependencies(configuration);
        }

        public static void ConfigureWorkers<T>(this IServiceCollection services, IConfiguration configuration) where T : BackgroundService
        {
            const string UseFakeData = "UseFakeData";
            /*
                If you don't want to use real API call, just use fake data provider 
            */
            var useFakeData = configuration.GetValue<bool>(UseFakeData);
            if (!useFakeData)
            {
                services.AddHostedService<T>();
            }
            else
            {
                services.AddHostedService<FakeWorkerService>();
            }
        }

        private static void AddDataCollectionServiceDependencies(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IIngestionConfigurationRepository, IngestionConfigurationRepository>();
            services.AddScoped<IIngestionConfigurationService, IngestionConfigurationService>();
            services.AddScoped<IEntityResourceMapper<IngestionConfigurationEntity, IngestionConfigurationResource>,
                IngestionConfigurationResourceToEntityMapper>();
        }
    }
}
