using MongoDB.Bson.Serialization.Attributes;
namespace StatisticsService.Models.Mongo
{
    public class FeedSentimentCountersBson
    {
        [BsonId]
        public string Id { get; set; } /* Global or per date */
        [BsonElement("bullish")]
        public long Bullish { get; set; }
        [BsonElement("somewhat-bullish")]
        public long SomewhatBullish { get; set; }
        [BsonElement("neutral")]
        public long Neutral { get; set; }
        [BsonElement("bearish")]
        public long Bearish { get; set; }
        [BsonElement("somewhat-bearish")]
        public long SomewhatBearish { get; set; }
        public override string ToString()
        {
            return $"FeedSentimentCountersBson : " +
                $"{nameof(Id)}={Id}, " +
                $"{nameof(Bullish)}={Bullish}, " +
                $"{nameof(SomewhatBullish)}={SomewhatBullish}," +
                $"{nameof(Neutral)}={Neutral}," +
                $"{nameof(Bearish)}={Bearish}" +
                $"{nameof(SomewhatBearish)}={SomewhatBearish}";
        }
    }
}
