using DataCollectionService.Models.Vantage;
using Models;
using System.ComponentModel.DataAnnotations;

namespace DataStorageService.Entities.Vantage
{
    public class AlphaVantageNewSentimentResultEntity
    {
        [Key]
        public long Id { get; set; }
        public Guid MessageId { get; set; } /* Added field : not from AlphaVantage */ 
        public DateTime Timestamp { get; set; } /* Added field : not from AlphaVantage */
        public string Tickers { get; set; } /* Added field : not from AlphaVantage */
        public int Items { get; set; }
        public string SentimentScoreDefinition { get; set; }
        public string RelevanceScoreDefinition { get; set; }
        public List<FeedEntity> Feeds { get; set; } = new List<FeedEntity>();        
    }
}
