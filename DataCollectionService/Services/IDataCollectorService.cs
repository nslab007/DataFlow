namespace DataCollectionService.Services
{
    public interface IDataCollectorService
    {
        Task CollectAsync();
        Task<string> CollectRawAsync();
    }
}