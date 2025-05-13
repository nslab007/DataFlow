using DataStorageService.Entities.Vantage;
using DataStorageService.StorageDbContext;
using Microsoft.EntityFrameworkCore;

namespace DataStorageService.Services
{
    public class NewSentimentPersitenceRepository : INewSentimentPersitenceRepository
    {
        private readonly IDbContextFactory<DataFlowDbContext> _dbContextFactory;
        public NewSentimentPersitenceRepository(IDbContextFactory<DataFlowDbContext> dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }

        public async Task CreateAsync(AlphaVantageNewSentimentResultEntity entity, CancellationToken cancellationToken)
        {
            if (entity == null)
            {
                throw new ArgumentNullException(nameof(entity));
            }

            using var dbContext = _dbContextFactory.CreateDbContext();
            using var transation = dbContext.Database.BeginTransaction();

            try
            {
                var added = await dbContext.AddAsync(entity, cancellationToken);
                await dbContext.SaveChangesAsync(cancellationToken);
                await transation.CommitAsync(cancellationToken);
            }
            catch (Exception e)
            {
                Console.WriteLine($"[DATA STORAGE] : ERROR : {e.Message}");
                await transation.RollbackAsync(cancellationToken);
            }
        }
    }
}
