using DataStorageService.DataFlowDbContext;
using DataStorageService.Entities.Vantage;
using Microsoft.EntityFrameworkCore;

namespace DataStorageService.Services
{
    public class NewSentimentPersitenceService
    {
        private readonly DataFlowContext dataFlowDbContext;

        public NewSentimentPersitenceService(DataFlowContext dataFlowDbContext)
        {
            this.dataFlowDbContext = dataFlowDbContext;
        }

        public async Task CreateAsync(AlphaVantageNewSentimentResultEntity entity)
        {
            await dataFlowDbContext.AlphaVantageNewSentimentResults.AddAsync(entity);
        }

        public async Task SaveAsync(AlphaVantageNewSentimentResultEntity entity)
        {
            var existingEntity = await dataFlowDbContext
                .AlphaVantageNewSentimentResults
                .FirstOrDefaultAsync(e => e.Id == entity.Id);

            if (existingEntity != null)
            {
                dataFlowDbContext.Entry(existingEntity).CurrentValues.SetValues(entity);
            }
            else
            {
                await dataFlowDbContext.AlphaVantageNewSentimentResults.AddAsync(entity);
            }

            await dataFlowDbContext.SaveChangesAsync();
        }
    }
}
