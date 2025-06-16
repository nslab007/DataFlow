using Models.DataCollection;

namespace DataCollectionService.Services.DataAccessServices
{
    public interface IIngestionConfigurationService
    {
        IngestionConfigurationResource Create(IngestionConfigurationResource configurationEntity);
        void Delete(int id);
        IEnumerable<IngestionConfigurationResource> GetAllConfigurations();
        IEnumerable<IngestionConfigurationResource> GetAllActiveConfigurations();
        IngestionConfigurationResource? GetById(int id);
        IngestionConfigurationResource? GetByTickers(string tickers);
        IngestionConfigurationResource Update(IngestionConfigurationResource configurationEntity);
    }
}