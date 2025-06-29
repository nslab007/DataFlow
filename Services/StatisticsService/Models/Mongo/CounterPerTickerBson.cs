using MongoDB.Bson.Serialization.Attributes;

namespace StatisticsService.Models.Mongo
{
    public class CounterPerTickerBson
    {
        [BsonId]
        public string Id { get; set; }

        [BsonElement(MongoModelConstants.TICKERS)]
        public List<TickerEntryBson> Tickers { get; set; } = new List<TickerEntryBson>();

        public override string ToString()
        {
            return $"{nameof(Id)}={Id} with {nameof(Tickers)}={Tickers}";
        }
    }

    public class TickerEntryBson
    {
        [BsonElement(MongoModelConstants.TICKER)]
        public string Ticker { get; set; }

        [BsonElement("ticker_counter")]
        public long Count { get; set; }

        public override string ToString()
        {
            return $"{nameof(Ticker)}={Ticker} with {nameof(Count)}={Count}";
        }
    }
}
