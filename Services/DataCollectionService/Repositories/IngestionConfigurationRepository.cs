using DataCollectionService.DbContexts;
using DataCollectionService.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataCollectionService.Repositories
{
    public class IngestionConfigurationRepository : IIngestionConfigurationRepository
    {
        private readonly IDbContextFactory<DataCollectionDbContext> dbContextFactory;

        public IngestionConfigurationRepository(IDbContextFactory<DataCollectionDbContext> dbContextFactory)
        {
            this.dbContextFactory = dbContextFactory;
        }

        public IEnumerable<IngestionConfigurationEntity> GetAll()
        {
            using var dbContext = dbContextFactory.CreateDbContext();
            return dbContext.IngestionConfigurations
                .OrderBy(x => x.Id)
                .ToList();
        }

        public IEnumerable<IngestionConfigurationEntity> GetAllActive()
        {
            using var dbContext = dbContextFactory.CreateDbContext();
            return dbContext.IngestionConfigurations
                .Where(x => x.Enabled == true)
                .OrderBy(x => x.Id)
                .ToList();
        }

        public IngestionConfigurationEntity? GetById(int id)
        {
            using var dbContext = dbContextFactory.CreateDbContext();
            var config = dbContext.IngestionConfigurations.SingleOrDefault(x => x.Id == id);
            if (config == null)
            {
                Console.WriteLine($"[DATA COLLECTION] : Ingestion configuration with ID {id} not found.");
                throw new KeyNotFoundException($"Ingestion configuration with ID {id} not found.");
            }
            return config;
        }

        public IngestionConfigurationEntity? GetByTickers(string tickers)
        {
            using var dbContext = dbContextFactory.CreateDbContext();
            var config = dbContext.IngestionConfigurations.SingleOrDefault(x => x.Tickers == tickers);
            if (config == null)
            {
                Console.WriteLine($"[DATA COLLECTION] : Ingestion configuration with tickers {tickers} not found.");
                throw new KeyNotFoundException($"Ingestion configuration with tickers {tickers} not found.");
            }
            return config;
        }

        public IngestionConfigurationEntity Create(IngestionConfigurationEntity configurationEntity)
        {
            using var dbContext = dbContextFactory.CreateDbContext();
            dbContext.IngestionConfigurations.Add(configurationEntity);
            dbContext.SaveChanges();
            return configurationEntity;
        }

        public IngestionConfigurationEntity Update(IngestionConfigurationEntity configurationEntity)
        {
            using var dbContext = dbContextFactory.CreateDbContext();
            dbContext.IngestionConfigurations.Update(configurationEntity);
            dbContext.SaveChanges();
            return configurationEntity;
        }

        public bool DeleteById(int id)
        {
            using var dbContext = dbContextFactory.CreateDbContext();
            var configurationEntity = new IngestionConfigurationEntity { Id = id };
            dbContext.IngestionConfigurations.Remove(configurationEntity);
            dbContext.SaveChanges();
            return true;
        }
    }
}
