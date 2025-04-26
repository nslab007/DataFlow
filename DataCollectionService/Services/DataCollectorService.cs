using DataCollectionService.Configurations;
using Microsoft.Extensions.Options;
using System.Text.Json;
namespace DataCollectionService.Services
{
    public abstract class DataCollectorService<T, TOptions>
        where TOptions : CollectorOptions
        where T : class, new()
    {
        protected readonly HttpClient httpClient;
        protected readonly IOptions<TOptions> options;

        protected DataCollectorService(HttpClient httpClient, IOptions<TOptions> options)
        {
            this.httpClient = httpClient;
            this.options = options;
        }

        public async Task<T> CollectAsync(CancellationToken cancellationToken)
        {
            var result = await httpClient.GetAsync(GetUrl(), cancellationToken);
            result.EnsureSuccessStatusCode();

            var stream = await result.Content.ReadAsStreamAsync(cancellationToken);
            var data = await JsonSerializer.DeserializeAsync<T>(stream, cancellationToken: cancellationToken);

            if (data == null)
            {
                throw new InvalidOperationException($"Failed to deserialize response to {typeof(T).Name}");
            }
            return data;
        }        

        public async Task<string> CollectRawAsync(CancellationToken cancellationToken)
        {           
            var result = await httpClient.GetAsync(GetUrl(), cancellationToken);
            result.EnsureSuccessStatusCode();

            var dataStr = await result.Content.ReadAsStringAsync(cancellationToken);
            if (dataStr == null)
            {
                throw new InvalidOperationException($"Failed to deserialize response to {typeof(T).Name}");
            }
            return dataStr;
        }

        protected abstract string GetUrl();

    }
}
