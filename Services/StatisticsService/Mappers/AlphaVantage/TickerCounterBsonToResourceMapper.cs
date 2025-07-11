using Models.Mapping;
using Models.Resources.AlphaVantage;
using StatisticsService.Models.Mongo;
namespace StatisticsService.Mappers.AlphaVantage;
public class TickerCounterBsonToResourceMapper : IEntityResourceMapper<CounterPerTickerBson, CounterPerTickerResource>
{
    public CounterPerTickerBson MapToEntity(CounterPerTickerResource resource)
    {
        return new CounterPerTickerBson
        {
            Id = resource.Id,
            Tickers = resource.Tickers.Select(t => new TickerEntryBson
            {
                Ticker = t.Ticker,
                Count = t.Count
            }).ToList()
        };
    }

    public CounterPerTickerResource MapToResource(CounterPerTickerBson entity)
    {
        return new CounterPerTickerResource
        {
            Id = entity.Id,
            Tickers = entity.Tickers.Select(t => new TickerEntryResource
            {
                Ticker = t.Ticker,
                Count = t.Count
            }).ToList()
        };
    }
}

