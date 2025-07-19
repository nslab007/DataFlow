using System.ComponentModel.DataAnnotations;

namespace DataStorageService.Entities.Vantage
{
    public class FeedEntity
    {
        [Key]
        public long Id { get; set; }
        public string Title { get; set; }
        public string Url { get; set; }
        public DateTime TimePublished { get; set; }
        public List<string> Authors { get; set; }
        public string Summary { get; set; }
        public string? BannerImageUrl { get; set; } = null;
        public string Source { get; set; }
        public string CategoryWithinSource { get; set; }
        public string SourceDomain { get; set; }
        public float OverallSentimentScore { get; set; }
        public string OverallSentimentLabel { get; set; }
        public AlphaVantageNewSentimentResultEntity NewSentimentResultEntity { get; set; }
    }
}
