using DataCollectionService.Entities;

namespace DataCollectionService.Repositories
{
    public interface IIngestionConfigurationRepository
    {
        IngestionConfigurationEntity Create(IngestionConfigurationEntity configurationEntity);
        IEnumerable<IngestionConfigurationEntity> GetAll();
        IngestionConfigurationEntity? GetById(int id);
        IngestionConfigurationEntity? GetByTickers(string tickers);
        IngestionConfigurationEntity Update(IngestionConfigurationEntity configurationEntity);
        bool DeleteById(int id);
        IEnumerable<IngestionConfigurationEntity> GetAllActive();
    }
}