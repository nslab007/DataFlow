namespace DataCollectionService.Services.Operations.Bases
{
    public interface IDataCollectorService<T> where T : class
    {
        Task<T> CollectAsync(CancellationToken cancellationToken);
        Task<string> CollectRawAsync(CancellationToken cancellationToken);
        Task CollectAndPublishAsync(CancellationToken cancellationToken);
    }
}