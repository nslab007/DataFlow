using DataCollectionService.Models.Vantage;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
namespace DataRawStorageService.Models.Mongo.AlphaVantage
{
    public class NewSentimentResultBson
    {
        [BsonId]
        public Guid MessageId { get; set; }
        [BsonElement("timestamp")]
        public DateTime Timestamp { get; set; }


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
