namespace DataCollectionService.Services
{
    public interface IDataCollectorService<T> where T : class
    {
        Task<T> CollectAsync();
        Task<string> CollectRawAsync();
    }
}