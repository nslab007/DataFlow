using Models.DataCollection;
namespace FrontalService.Communication.ApiServiceToService.DataCollection
{
    public class IngestionConfigurationCommunicationService : IIngestionConfigurationCommunicationService
    {
        private readonly HttpClient httpClient;

        public IngestionConfigurationCommunicationService(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public async Task<IEnumerable<IngestionConfigurationResource>?> GetAllAsync(CancellationToken cancellationToken)
        {
            var configurationsResponse = await httpClient.GetAsync("all", cancellationToken);
            configurationsResponse.EnsureSuccessStatusCode();
            var configurations = await configurationsResponse.Content
                .ReadFromJsonAsync<IEnumerable<IngestionConfigurationResource>>(cancellationToken);
            return configurations;
        }

        public async Task<IEnumerable<IngestionConfigurationResource>?> GetAllActiveAsync(CancellationToken cancellationToken)
        {
            var configurationsResponse = await httpClient.GetAsync("all/active", cancellationToken);
            configurationsResponse.EnsureSuccessStatusCode();
            var configurations = await configurationsResponse.Content
                .ReadFromJsonAsync<IEnumerable<IngestionConfigurationResource>>(cancellationToken);
            return configurations;
        }

        public async Task<IngestionConfigurationResource?> GetByIdAsync(long configurationId, CancellationToken cancellationToken)
        {
            var configurationResponse = await httpClient.GetAsync($"{configurationId}", cancellationToken);
            configurationResponse.EnsureSuccessStatusCode();
            var configuration = await configurationResponse.Content.ReadFromJsonAsync<IngestionConfigurationResource>(cancellationToken: cancellationToken);
            return configuration;
        }

        public async Task<IngestionConfigurationResource?> GetByTickersAsync(string tickers, CancellationToken cancellationToken)
        {
            var configurationResponse = await httpClient.GetAsync($"tickers/{tickers}", cancellationToken);
            configurationResponse.EnsureSuccessStatusCode();
            var configuration = await configurationResponse.Content.ReadFromJsonAsync<IngestionConfigurationResource>(cancellationToken: cancellationToken);
            return configuration;
        }

        public async Task<IngestionConfigurationResource?> CreateConfigurationAsync(
            IngestionConfigurationResource configuration,
            CancellationToken cancellationToken)
        {
            var configurationResponse = await httpClient.PostAsJsonAsync(string.Empty, configuration, cancellationToken);
            configurationResponse.EnsureSuccessStatusCode();
            var createdConfiguration = await configurationResponse.Content
                .ReadFromJsonAsync<IngestionConfigurationResource>(cancellationToken: cancellationToken);
            return createdConfiguration;
        }

        public async Task<IngestionConfigurationResource?> UpdateConfigurationAsync(
            IngestionConfigurationResource configuration,
            CancellationToken cancellationToken)
        {
            var configurationResponse = await httpClient.PutAsJsonAsync(string.Empty, configuration, cancellationToken);
            configurationResponse.EnsureSuccessStatusCode();
            var updatedConfiguration = await configurationResponse.Content
                .ReadFromJsonAsync<IngestionConfigurationResource>(cancellationToken: cancellationToken);
            return updatedConfiguration;
        }

        public async Task<bool> DeleteConfigurationAsync(
            int id,
            CancellationToken cancellationToken)
        {
            var configurationResponse = await httpClient.DeleteAsync($"{id}", cancellationToken);
            configurationResponse.EnsureSuccessStatusCode();            
            return true;
        }
    }
}
