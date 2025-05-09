namespace DataCollectedFilteringService.Mongo
{
    public interface IEntityRepository<TBsonEntity>
    {
        Task CreateAsync(TBsonEntity alphaVantageDeduplicationBson, CancellationToken cancellationToken);
        Task CreateManyAsync(
            IEnumerable<TBsonEntity> alphaVantageDeduplicationBson,
            CancellationToken cancellationToken);
    }
}