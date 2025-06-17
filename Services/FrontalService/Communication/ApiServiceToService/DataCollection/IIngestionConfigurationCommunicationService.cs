using Models.DataCollection;

namespace FrontalService.Communication.ApiServiceToService.DataCollection
{
    public interface IIngestionConfigurationCommunicationService
    {
        Task<IngestionConfigurationResource?> CreateConfigurationAsync(IngestionConfigurationResource configuration, CancellationToken cancellationToken);
        Task<bool> DeleteConfigurationAsync(int id, CancellationToken cancellationToken);
        Task<IEnumerable<IngestionConfigurationResource>?> GetAllAsync(CancellationToken cancellationToken);
        Task<IEnumerable<IngestionConfigurationResource>?> GetAllActiveAsync(CancellationToken cancellationToken);
        Task<IngestionConfigurationResource?> GetByIdAsync(long configurationId, CancellationToken cancellationToken);
        Task<IngestionConfigurationResource?> GetByTickersAsync(string tickers, CancellationToken cancellationToken);
        Task<IngestionConfigurationResource?> UpdateConfigurationAsync(IngestionConfigurationResource configuration, CancellationToken cancellationToken);
    }
}