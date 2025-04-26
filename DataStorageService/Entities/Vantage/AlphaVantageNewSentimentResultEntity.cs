using System.ComponentModel.DataAnnotations;

namespace DataStorageService.Entities.Vantage
{
    public class AlphaVantageNewSentimentResultEntity
    {
        [Key]
        public long Id { get; set; }
        public int Items { get; set; }
        public string SentimentScoreDefinition { get; set; }
        public string RelevanceScoreDefinition { get; set; }
        public List<FeedEntity> Feeds { get; set; } = new List<FeedEntity>();
    }
}
