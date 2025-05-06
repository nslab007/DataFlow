using MongoDB.Bson.Serialization.Attributes;

namespace DataCollectedFilteringService.Mongo.Models
{
    public class AlphaVantageDeduplicationBson
    {
        [BsonId]
        public string Hash { get; set; }
        [BsonElement("publishDateString")]
        public string PublishDateString { get; set; }
        [BsonElement("title")]
        public string Title { get; set; }
    }
}
