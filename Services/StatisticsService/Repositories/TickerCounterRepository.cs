using MongoDB.Driver;
using MongoDbManager.Repository;
using StatisticsService.Models.Mongo;

namespace StatisticsService.Repositories
{
    public class TickerCounterRepository : EntityRepository<CounterPerTickerBson>, ITickerCounterRepository
    {
        public TickerCounterRepository(IMongoDatabase mongoDatabase) : base(mongoDatabase)
        {
        }

        public async Task<CounterPerTickerBson> GetTickerCounterGlobalAsync(CancellationToken cancellationToken)
        {
            return await GetTickerCounterByIdKeyAsync(Constants.FEED_COUNTER_KEY_GLOBAL, cancellationToken);
        }

        public async Task<CounterPerTickerBson> GetTickerCounterByDateAsync(DateTime date, CancellationToken cancellationToken)
        {
            var dateStr = date.ToString(Constants.FEED_COUNTER_KEY_DATE_FORMAT);
            return await GetTickerCounterByIdKeyAsync(dateStr, cancellationToken);
        }

        public async Task<CounterPerTickerBson> GetTickerCounterByIdKeyAsync(string idKey, CancellationToken cancellationToken)
        {
            var filter = Builders<CounterPerTickerBson>.Filter.Eq(x => x.Id, idKey);
            var counterPerTickerCursor = await collection
                .FindAsync<CounterPerTickerBson>(filter, cancellationToken: cancellationToken);
            var counterPerTickerEntityBson = await counterPerTickerCursor.FirstOrDefaultAsync(cancellationToken);
            return counterPerTickerEntityBson;
        }

        public async Task UpsertTickerCounterByIdKeyAsync(
            string idKey,
            string ticker,
            CancellationToken cancellationToken)
        {
            var tickerPath = $"{MongoModelConstants.TICKERS}.{MongoModelConstants.TICKER}"; // tickers.ticker

            var filterByIdKey = Builders<CounterPerTickerBson>.Filter.Eq(x => x.Id, idKey); // idKey : global or date
            var filterByTicker = Builders<CounterPerTickerBson>.Filter.Eq(tickerPath, ticker);

            var fullFilter = Builders<CounterPerTickerBson>
                .Filter
                .And(filterByIdKey, filterByTicker);

            var updateTarget = $"{MongoModelConstants.TICKERS}.$.ticker_counter"; // TODO use an attribute extractor
            var update = Builders<CounterPerTickerBson>
                .Update
                .Inc(updateTarget, 1); // eg : tickers.$.MSFT

            var updateResult = await collection
                .UpdateOneAsync(fullFilter, update, cancellationToken: cancellationToken);

            /* 
                There is nothing to update, then we need to create .
                
                MongoDb does not support upsert with positional operator ($) => Array in this case.
                So we need to check if the document exists and then create it if it does not.
            */
            if (updateResult.MatchedCount > 0)
            {
                return;
            }

            await AddNewTicker(idKey, ticker, filterByIdKey, cancellationToken);
        }

        private async Task AddNewTicker(
            string idKey,
            string ticker,
            FilterDefinition<CounterPerTickerBson> filterByIdKey,
            CancellationToken cancellationToken)
        {
            var updatePushNew = Builders<CounterPerTickerBson> // Create new ticker entry
                .Update
                .Push(
                    MongoModelConstants.TICKERS,
                    new TickerEntryBson
                    {
                        Ticker = ticker,
                        Count = 1 // Initialize count to 1 as it's the first occurrence
                    });

            // for eg: { id: "global", tickers: [{ ticker: "MSFT", count: 1 }]
            await collection.UpdateOneAsync(
                filterByIdKey,
                updatePushNew,
                options: new UpdateOptions { IsUpsert = true }, // Upsert to create if not exists
                cancellationToken: cancellationToken);
        }
    }
}
