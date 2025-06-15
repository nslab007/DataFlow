using DataStorageService.Entities.Vantage;
using Microsoft.EntityFrameworkCore;
namespace DataStorageService.StorageDbContext
{
    public class DataFlowDbContext : DbContext
    {
        public DataFlowDbContext(DbContextOptions<DataFlowDbContext> options) : base(options)
        {
        }

        public DbSet<AlphaVantageNewSentimentResultEntity> AlphaVantageNewSentimentResults { get; set; } = null!;
        public DbSet<FeedEntity> Feeds { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {            
            base.OnModelCreating(modelBuilder);
        }
    }  
}
