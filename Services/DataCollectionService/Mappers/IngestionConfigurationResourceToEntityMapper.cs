using DataCollectionService.Entities;
using Models.DataCollection;
using Models.Mapping;

namespace DataCollectionService.Mappers
{
    public class IngestionConfigurationResourceToEntityMapper : 
        IEntityResourceMapper<IngestionConfigurationEntity, IngestionConfigurationResource>
    {
        public IngestionConfigurationEntity MapToEntity(IngestionConfigurationResource resource)
        {
            if (resource == null)
            {
                throw new ArgumentNullException(nameof(resource), "Resource cannot be null");
            }

            return new ()
            {
                Id = resource.Id,
                Tickers = resource.Tickers,
                Enabled = resource.Enabled,
                Function = resource.Function
            };
        }

        public IngestionConfigurationResource MapToResource(IngestionConfigurationEntity entity)
        {
            if (entity == null)
            {
                throw new ArgumentNullException(nameof(entity), "Entity cannot be null");
            }

            return new ()
            {
                Id = entity.Id,
                Tickers = entity.Tickers,
                Enabled = entity.Enabled,
                Function = entity.Function
            };
        }
    }
}
