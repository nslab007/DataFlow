using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
namespace DataRawStorageService.Models.Mongo.AlphaVantage
{
    public class NewSentimentResultBson
    {
        [BsonId]
        /* With specifying the GuidSerializer, Mongo won't know wich serializer to use */
        [BsonRepresentation(BsonType.String)] // or BsonType.Binary for a binary format 
        public Guid MessageId { get; set; }
        [BsonElement("timestamp")]

        public DateTime Timestamp { get; set; }
        [BsonElement("tickers")]
        public string Tickers { get; set; }

        [BsonElement("items")]
        public int Items { get; set; }
        [BsonElement("sentiment_score_definition")]
        public string SentimentScoreDefinition { get; set; }
        [BsonElement("relevance_score_definition")]
        public string RelevanceScoreDefinition { get; set; }
        public override string ToString()
        {
            return $"{nameof(SentimentScoreDefinition)}:{SentimentScoreDefinition}, " +
                $"{nameof(RelevanceScoreDefinition)}:{RelevanceScoreDefinition}";
        }
    }
}
