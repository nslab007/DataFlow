using MongoDB.Driver;
using MongoDbManager.Repository;
using StatisticsService.Models.Mongo;

namespace StatisticsService.Repositories
{
    public class TickerCounterRepository : EntityRepository<CounterPerTickerBson>
    {
        public TickerCounterRepository(IMongoDatabase mongoDatabase) : base(mongoDatabase)
        {
        }

        //public async Task<CounterPerTickerBson> GetTickerCounterGlobalAsync(CancellationToken cancellationToken)
        //{
        //    return await GetTickerCounterByIdKeyAsync(FEED_COUNTER_KEY_GLOBAL, cancellationToken);
        //}

        //public async Task<CounterPerTickerBson> GetTickerCounterByDateAsync(DateTime date, CancellationToken cancellationToken)
        //{
        //    var dateStr = date.ToString(FEED_COUNTER_KEY_DATE_FORMAT);
        //    return await GetTickerCounterByIdKeyAsync(dateStr, cancellationToken);
        //}

        //public async Task<CounterPerTickerBson> GetTickerCounterByIdKeyAsync(string idKey, CancellationToken cancellationToken)
        //{

        //}
    }
}
