using DataCollectionService.Configurations;
using Microsoft.Extensions.Options;
using System.Text.Json;
namespace DataCollectionService.Services
{
    public abstract class DataCollectorService<T, TOptions>
        where TOptions : ICollectorOptions
        where T : class, new()
    {
        protected readonly HttpClient httpClient;
        protected readonly IOptions<ICollectorOptions> options;

        protected DataCollectorService(HttpClient httpClient, IOptions<ICollectorOptions> options)
        {
            this.httpClient = httpClient;
            this.options = options;
        }

        public async Task<T> CollectAsync()
        {
            var response = await httpClient.GetFromJsonAsync<T>(GetUrl());
            return response;
        }        

        public async Task<string> CollectRawAsync()
        {           
            var response = await httpClient.GetStringAsync(GetUrl());
            return response;
        }

        protected abstract string GetUrl();

    }
}
