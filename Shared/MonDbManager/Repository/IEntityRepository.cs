namespace DataCollectedFilteringService.Mongo
{
    public interface IEntityRepository<TBsonEntity>
    {
        Task CreateAsync(TBsonEntity alphaVantageDeduplicationBson, CancellationToken cancellationToken);        
    }
}