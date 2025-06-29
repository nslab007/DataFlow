using StatisticsService.Models.Mongo;

namespace StatisticsService.Repositories
{
    public interface ITickerCounterRepository
    {
        Task<CounterPerTickerBson> GetTickerCounterByDateAsync(DateTime date, CancellationToken cancellationToken);
        Task<CounterPerTickerBson> GetTickerCounterByIdKeyAsync(string idKey, CancellationToken cancellationToken);
        Task<CounterPerTickerBson> GetTickerCounterGlobalAsync(CancellationToken cancellationToken);
        Task UpsertTickerCounterByIdKeyAsync(string idKey, string ticker, CancellationToken cancellationToken);
    }
}