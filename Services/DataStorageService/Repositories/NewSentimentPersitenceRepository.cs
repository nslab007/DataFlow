using DataStorageService.DTOs;
using DataStorageService.Entities.Vantage;
using DataStorageService.StorageDbContext;
using Microsoft.EntityFrameworkCore;

namespace DataStorageService.Services
{
    public class NewSentimentPersitenceRepository : INewSentimentPersitenceRepository
    {
        private readonly IDbContextFactory<DataFlowDbContext> _dbContextFactory;
        private readonly ILogger<NewSentimentPersitenceRepository> logger;

        public NewSentimentPersitenceRepository(
            IDbContextFactory<DataFlowDbContext> dbContextFactory,
            ILogger<NewSentimentPersitenceRepository> logger)
        {
            _dbContextFactory = dbContextFactory;
            this.logger = logger;
        }

        public async Task CreateAsync(AlphaVantageNewSentimentResultEntity entity, CancellationToken cancellationToken)
        {
            if (entity == null)
            {
                throw new ArgumentNullException(nameof(entity));
            }

            using var dbContext = _dbContextFactory.CreateDbContext();
            using var transation = dbContext.Database.BeginTransaction();

            try
            {
                var added = await dbContext.AddAsync(entity, cancellationToken);
                await dbContext.SaveChangesAsync(cancellationToken);
                await transation.CommitAsync(cancellationToken);
            }
            catch (Exception e)
            {
                logger.LogError(e, "Failed to create new sentiment result entity.");
                await transation.RollbackAsync(cancellationToken);
            }
        }

        public async Task<FeedDto?> GetByIdAsync(long feedId, CancellationToken cancellationToken)
        {
            using var dbContext = _dbContextFactory.CreateDbContext();
            var feed = await dbContext
                .Feeds
                .Select(x => new FeedDto
                {
                    Id = x.Id,
                    Title = x.Title,
                    Url = x.Url,
                    TimePublished = x.TimePublished,
                    Authors = x.Authors,
                    Summary = x.Summary,
                    BannerImageUrl = x.BannerImageUrl,
                    Source = x.Source,
                    CategoryWithinSource = x.CategoryWithinSource,
                    SourceDomain = x.SourceDomain,
                    OverallSentimentScore = x.OverallSentimentScore,
                    OverallSentimentLabel = x.OverallSentimentLabel,
                    Tickers = x.NewSentimentResultEntity.Tickers // From the parent entity
                })
                .FirstOrDefaultAsync(x => x.Id == feedId, cancellationToken);
            return feed;
        }

        public async Task<List<FeedDto>?> GetAllAsync(CancellationToken cancellationToken)
        {
            using var dbContext = _dbContextFactory.CreateDbContext();
            var feeds = await dbContext
                .Feeds
                .Select(x => new FeedDto
                {
                    Id = x.Id,
                    Title = x.Title,
                    Url = x.Url,
                    TimePublished = x.TimePublished,
                    Authors = x.Authors,
                    Summary = x.Summary,
                    BannerImageUrl = x.BannerImageUrl,
                    Source = x.Source,
                    CategoryWithinSource = x.CategoryWithinSource,
                    SourceDomain = x.SourceDomain,
                    OverallSentimentScore = x.OverallSentimentScore,
                    OverallSentimentLabel = x.OverallSentimentLabel,
                    Tickers = x.NewSentimentResultEntity.Tickers // From the parent entity
                })
                .ToListAsync(cancellationToken);
            return feeds;
        }

        public async Task<List<FeedDto>?> GetLatestAsync(int count, CancellationToken cancellationToken)
        {
            if (count <= 0)
            {
                logger.LogWarning($"[DATA STORAGE] : Get latest count is invalid, set it = 20.");
            }
            using var dbContext = _dbContextFactory.CreateDbContext();
            var feeds = await dbContext
                .Feeds
                .OrderByDescending(x => x.Id)
                .Take(count)
                .Select(x => new FeedDto
                {
                    Id = x.Id,
                    Title = x.Title,
                    Url = x.Url,
                    TimePublished = x.TimePublished,
                    Authors = x.Authors, 
                    Summary = x.Summary,
                    BannerImageUrl = x.BannerImageUrl,
                    Source = x.Source,
                    CategoryWithinSource = x.CategoryWithinSource,
                    SourceDomain = x.SourceDomain,
                    OverallSentimentScore = x.OverallSentimentScore,
                    OverallSentimentLabel = x.OverallSentimentLabel,
                    Tickers = x.NewSentimentResultEntity.Tickers // From the parent entity
                })
                .ToListAsync(cancellationToken);
            return feeds;
        }
    }
}
