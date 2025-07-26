using MongoDB.Bson.Serialization.Attributes;

namespace DataCollectedFilteringService.Models.Mongo
{
    public class AlphaVantageDeduplicationBson
    {
        [BsonId]
        public string Hash { get; set; }
        [BsonElement("publishDateString")]
        public string PublishDateString { get; set; }
        [BsonElement("title")]
        public string Title { get; set; }

        public override string ToString()
        {
            return $"{nameof(Hash)}={Hash} ; {nameof(PublishDateString)}={PublishDateString} ; {nameof(Title)}={Title}";
        }
    }
}
