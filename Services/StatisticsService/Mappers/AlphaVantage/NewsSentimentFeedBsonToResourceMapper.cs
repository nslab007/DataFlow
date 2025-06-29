using Models.Mapping;
using Models.Resources.AlphaVantage;
using StatisticsService.Models.Mongo;
namespace StatisticsService.Mappers.AlphaVantage
{
    public class NewsSentimentFeedBsonToResourceMapper : 
        IEntityResourceMapper<SentimentCountersBson, FeedsSentimentCounterResource>
    {
        public SentimentCountersBson MapToEntity(FeedsSentimentCounterResource resource)
        {
            return new ()
            {
                Id = resource.Id,
                Bearish = resource.Bearish,
                SomewhatBearish = resource.SomewhatBearish,
                Bullish = resource.Bullish,
                Neutral = resource.Neutral,
                SomewhatBullish = resource.SomewhatBullish
            };
        }

        public FeedsSentimentCounterResource MapToResource(SentimentCountersBson entity)
        {
            return new ()
            {
                Id = entity.Id,
                Bearish = entity.Bearish,
                SomewhatBearish = entity.SomewhatBearish,
                Bullish = entity.Bullish,
                Neutral = entity.Neutral,
                SomewhatBullish = entity.SomewhatBullish
            };
        }
    }
}
