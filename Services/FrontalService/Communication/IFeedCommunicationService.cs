using DataCollectionService.Models.Vantage;

namespace FrontalService.Communication
{
    public interface IFeedCommunicationService
    {
        Task<List<Feed>> GetAllAsync(CancellationToken cancellationToken);
        Task<Feed?> GetAsync(long feedId, CancellationToken cancellationToken);
        Task<List<Feed>> GetLastestAsync(int count, CancellationToken cancellationToken);
    }
}