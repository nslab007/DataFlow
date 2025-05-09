using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace DataCollectionService.Models.Vantage
{
    public class FeedBson
    {
        [BsonId]
        public ObjectId Id { get; set; } = ObjectId.GenerateNewId();
        [BsonElement("news_sentiment_messageid")]
        /* With specifying the GuidSerializer, Mongo won't know wich serializer to use */
        [BsonRepresentation(BsonType.String)] // or BsonType.Binary for a binary format 
        //TODO: Add index here =>
        public Guid NewsSentimentResultMessageId { get; set; }

        [BsonElement("title")]
        public string Title { get; set; }
        [BsonElement("url")]
        public string Url { get; set; }

        [BsonElement("time_published")]
        public DateTime TimePublished { get; set; }
        [BsonElement("authors")]
        public List<string> Authors { get; set; }
        [BsonElement("summary")]
        public string Summary { get; set; }

        [BsonElement("banner_image")]
        public string BannerImageUrl { get; set; }
        [BsonElement("source")]
        public string Source { get; set; }
        [BsonElement("category_within_source")]
        public string CategoryWithinSource { get; set; }

        [BsonElement("source_domain")]
        public string SourceDomain { get; set; }

        [BsonElement("overall_sentiment_score")]
        public float OverallSentimentScore { get; set; }

        [BsonElement("overall_sentiment_label")]
        public string OverallSentimentLabel { get; set; }
    }
}
