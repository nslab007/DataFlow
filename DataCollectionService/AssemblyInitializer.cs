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
            services.AddHttpClient<IDataCollectorService<Result>, AlphaVantageCollectorService>((provider, httpClient) =>
            {
                var options = provider.GetService<IOptions<AlphaVantageOptions>>();
                httpClient.BaseAddress = new Uri(options.Value.BaseUrl);
            });
        }
    }
}
