using DataStorageService.Entities.Vantage;
using Microsoft.EntityFrameworkCore;
namespace DataStorageService.DataFlowDbContext
{
    public class DataFlowContext : DbContext
    {
        public DataFlowContext(DbContextOptions<DataFlowContext> options) : base(options)
        {
        }

        public DbSet<AlphaVantageNewSentimentResultEntity> AlphaVantageNewSentimentResults { get; set; } = null!;
        public DbSet<FeedEntity> Feeds { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {            
        }
    }  
}
