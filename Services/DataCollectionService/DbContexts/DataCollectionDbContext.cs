using DataCollectionService.Entities;
using Microsoft.EntityFrameworkCore;
namespace DataCollectionService.DbContexts
{
    public class DataCollectionDbContext : DbContext
    {
        /*
         * This is mandatory !!!
         Adding this constructor allows the DbContext to be used with dependency injection.
         The DbContextOptions parameter is used to configure the context, such as the database provider and connection string.
         */
        public DataCollectionDbContext(DbContextOptions dbContextOptions) : base(dbContextOptions)
        {
        }
     
        public DbSet<IngestionConfigurationEntity> IngestionConfigurations { get; set; } = null!;
    }
}
