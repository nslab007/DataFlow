using System.Text.Json.Serialization;
using Models.Converters;
namespace DataCollectionService.Models.Vantage
{

    public class AlphaVantageNewSentimentResult
    {
        [JsonPropertyName("items")]
        [JsonConverter(typeof(StringToIntConverter))]
        public int Items { get; set; }
        [JsonPropertyName("sentiment_score_definition")]
        public string SentimentScoreDefinition { get; set; }
        [JsonPropertyName("relevance_score_definition")]
        public string RelevanceScoreDefinition { get; set; }
        [JsonPropertyName("feed")]
        public List<Feed> Feeds { get; set; } = new List<Feed>();
        public override string ToString()
        {
            return $"{nameof(SentimentScoreDefinition)}:{SentimentScoreDefinition}, " +
                $"{nameof(RelevanceScoreDefinition)}:{RelevanceScoreDefinition}";
        }
    }
}
