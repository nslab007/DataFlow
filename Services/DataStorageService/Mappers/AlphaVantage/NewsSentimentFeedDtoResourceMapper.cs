
using DataStorageService.DTOs;
using Models.Mapping;
using Models.Resources.AlphaVantage;

namespace DataStorageService.Mappers.AlphaVantage
{
    public class NewsSentimentFeedDtoResourceMapper : IEntityResourceMapper<FeedDto, NewsSentimentFeedResource>
    {
        public FeedDto MapToEntity(NewsSentimentFeedResource resource)
        {
            return new FeedDto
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
                OverallSentimentLabel = resource.OverallSentimentLabel,
                Tickers = resource.Tickers
            };
        }

        public NewsSentimentFeedResource MapToResource(FeedDto dto)
        {
            return new NewsSentimentFeedResource
            {
                Id = dto.Id,
                Title = dto.Title,
                Url = dto.Url,
                TimePublished = dto.TimePublished,
                Authors = dto.Authors,
                Summary = dto.Summary,
                BannerImageUrl = dto.BannerImageUrl,
                Source = dto.Source,
                CategoryWithinSource = dto.CategoryWithinSource,
                SourceDomain = dto.SourceDomain,
                OverallSentimentScore = dto.OverallSentimentScore,
                OverallSentimentLabel = dto.OverallSentimentLabel,
                Tickers = dto.Tickers
            };
        }
    }

}
