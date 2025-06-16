using DataCollectionService.Entities;
using DataCollectionService.Repositories;
using Microsoft.EntityFrameworkCore.Internal;
using Models.DataCollection;
using Models.Mapping;

namespace DataCollectionService.Services.DataAccessServices
{
    public class IngestionConfigurationService : IIngestionConfigurationService
    {
        private readonly IIngestionConfigurationRepository ingestionConfigurationRepository;
        private readonly IEntityResourceMapper<IngestionConfigurationEntity, IngestionConfigurationResource> entityResourceMapper;

        public IngestionConfigurationService(
            IIngestionConfigurationRepository ingestionConfigurationRepository,
            IEntityResourceMapper<IngestionConfigurationEntity, IngestionConfigurationResource> entityResourceMapper)
        {
            this.ingestionConfigurationRepository = ingestionConfigurationRepository;
            this.entityResourceMapper = entityResourceMapper;
        }

        public IEnumerable<IngestionConfigurationResource> GetAllConfigurations()
        {
            var entities = ingestionConfigurationRepository.GetAll();
            var resources = entities.Select(entityResourceMapper.MapToResource);
            return resources;
        }

        public IEnumerable<IngestionConfigurationResource> GetAllActiveConfigurations()
        {
            var entities = ingestionConfigurationRepository.GetAllActive();
            var resources = entities.Select(entityResourceMapper.MapToResource);
            return resources;
        }

        public IngestionConfigurationResource? GetById(int id)
        {
            var entity = ingestionConfigurationRepository.GetById(id) ?? 
                throw new KeyNotFoundException($"Ingestion configuration with ID {id} not found.");
            var resource = entityResourceMapper.MapToResource(entity);
            return resource;
        }

        public IngestionConfigurationResource? GetByTickers(string tickers)
        {
            var entity = ingestionConfigurationRepository.GetByTickers(tickers) ??
                throw new KeyNotFoundException($"Ingestion configuration with tickers '{tickers}' not found.");
            var resource = entityResourceMapper.MapToResource(entity);
            return resource;
        }

        public IngestionConfigurationResource Create(IngestionConfigurationResource configurationResource)
        {
            var entity = entityResourceMapper.MapToEntity(configurationResource);
            var createdEntity = ingestionConfigurationRepository.Create(entity);
            var resource = entityResourceMapper.MapToResource(createdEntity);
            return resource;
        }

        public IngestionConfigurationResource Update(IngestionConfigurationResource configurationResource)
        {
            var entity = entityResourceMapper.MapToEntity(configurationResource);
            var updatedEntity = ingestionConfigurationRepository.Update(entity);
            var resource = entityResourceMapper.MapToResource(updatedEntity);
            return resource;
        }

        public void Delete(int id)
        {
            ingestionConfigurationRepository.DeleteById(id);
        }
    }
}
