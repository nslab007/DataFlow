using DataStorageService.Entities.Vantage;
using Models.Resources.AlphaVantage;
namespace DataStorageService.Mappers.AlphaVantage
{
    public class NewsSentimentFeedEntityResourceMapper : IEntityResourceMapper<FeedEntity, NewsSentimentFeedResource>
    {
        public FeedEntity MapToEntity(NewsSentimentFeedResource resource)
        {
            return new FeedEntity
            {
                Id = resource.Id,
                Title = resource.Title,
                Url = resource.Url,
                TimePublished = resource.TimePublished,
                Authors = resource.Authors,
                Summary = resource.Summary,
                BannerImageUrl = resource.BannerImageUrl,
                Source = resource.Source,
                CategoryWithinSource = resource.CategoryWithinSource,
                SourceDomain = resource.SourceDomain,
                OverallSentimentScore = resource.OverallSentimentScore,
                OverallSentimentLabel = resource.OverallSentimentLabel
            };
        }

        public NewsSentimentFeedResource MapToResource(FeedEntity entity)
        {
            return new NewsSentimentFeedResource
            {
                Id = entity.Id,
                Title = entity.Title,
                Url = entity.Url,
                TimePublished = entity.TimePublished,
                Authors = entity.Authors,
                Summary = entity.Summary,
                BannerImageUrl = entity.BannerImageUrl,
                Source = entity.Source,
                CategoryWithinSource = entity.CategoryWithinSource,
                SourceDomain = entity.SourceDomain,
                OverallSentimentScore = entity.OverallSentimentScore,
                OverallSentimentLabel = entity.OverallSentimentLabel
            };
        }
    }

    public class BaseMapper<TEntity, TResource>
    {
        public virtual TEntity MapToEntity(TResource resource)
        {
            throw new NotImplementedException();
        }

        public virtual TResource MapToResource(TEntity entity)
        {
            throw new NotImplementedException();
        }
    }
}
