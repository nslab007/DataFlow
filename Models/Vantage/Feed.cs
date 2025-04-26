using DataCollectionService.Converters.AlphaVantage;
using System.Text.Json.Serialization;

namespace DataCollectionService.Models.Vantage
{
    public class Feed
    {
        public string Title { get; set; }

        public string Url { get; set; }


        [JsonConverter(typeof(CustomDateTimeConverter))]
        [JsonPropertyName("time_published")]
        public DateTime TimePublished { get; set; }

        public List<string> Authors { get; set; }

        public string Summary { get; set; }

        [JsonPropertyName("banner_image")]
        public string BannerImageUrl { get; set; }

        public string Source { get; set; }
        [JsonPropertyName("category_within_source")]

        public string CategoryWithinSource { get; set; }

        [JsonPropertyName("source_domain")]
        public string SourceDomain { get; set; }


        [JsonPropertyName("overall_sentiment_score")]
        public float OverallSentimentScore { get; set; }

        [JsonPropertyName("overall_sentiment_label")]
        public string OverallSentimentLabel { get; set; }
    }
}
