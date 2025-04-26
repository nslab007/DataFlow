namespace DataCollectionService.Services
{
    public interface IDataCollectorService<T> where T : class
    {
        Task<T> CollectAsync(CancellationToken cancellationToken);
        Task<string> CollectRawAsync(CancellationToken cancellationToken);
    }
}