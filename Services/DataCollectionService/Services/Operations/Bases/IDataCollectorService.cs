using Models.DataCollection;
using System.Text.Json;

namespace DataCollectionService.Services.Operations.Bases
{
    public interface IDataCollectorService<T> where T : class
    {
        Task<T> CollectAsync(
            IngestionConfigurationResource ingestionConfigurationResource, 
            CancellationToken cancellationToken);
        Task<string> CollectRawAsync(
            IngestionConfigurationResource ingestionConfigurationResource, 
            CancellationToken cancellationToken);
        Task<IEnumerable<string>> CollectRawChunkedAsync(
            IngestionConfigurationResource ingestionConfigurationResource,
            short chunkSize = 300,
            CancellationToken cancellationToken = default);
        Task CollectAndPublishAsync(
            IngestionConfigurationResource ingestionConfigurationResource,
            CancellationToken cancellationToken);
        Task CollectAndPublishFakeDataAsync(CancellationToken cancellationToken);
        string AlterFakeData(string fakeData, JsonSerializerOptions jsonSerializerOptions);
    }
}