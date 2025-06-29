using MongoDB.Bson.Serialization.Attributes;

namespace StatisticsService.Models.Mongo
{
    public class CounterPerTickerBson
    {
        [BsonId]
        public string Id { get; set; }
        [BsonElement("tickerCounts")]
        public List<TickerEntryBson> TickerCounts { get; set; } = new List<TickerEntryBson>();
    }

    public class TickerEntryBson
    {

        [BsonElement("ticker")]
        public string Ticker { get; set; }
        [BsonElement("count")]
        public long Count { get; set; }
    }
}
