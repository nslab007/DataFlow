using DataStorageService.Entities.Vantage;
using DataStorageService.Mappers;
using DataStorageService.Services;
using Microsoft.AspNetCore.Mvc;
using Models.Mapping;
using Models.Resources.AlphaVantage;
namespace DataStorageService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeedController : ControllerBase
    {
        private readonly INewSentimentPersitenceRepository _newSentimentPersitenceRepository;
        private readonly IEntityResourceMapper<FeedEntity, NewsSentimentFeedResource> _entityResourceMapper;

        public FeedController(
            INewSentimentPersitenceRepository newSentimentPersitenceRepository,
            IEntityResourceMapper<FeedEntity, NewsSentimentFeedResource> entityResourceMapper)
        {
            _newSentimentPersitenceRepository = newSentimentPersitenceRepository;
            _entityResourceMapper = entityResourceMapper;
        }

        [HttpGet("/{feedId}")]
        public async Task<ActionResult<NewsSentimentFeedResource>> GetAsync(long feedId, CancellationToken cancellationToken)
        {
            var feed = await _newSentimentPersitenceRepository.GetByIdAsync(feedId, cancellationToken);
            if (feed == null)
            {
                return NotFound($"Feed with ID {feedId} not found.");
            }
            var feedResource = _entityResourceMapper.MapToResource(feed);
            return Ok(feedResource);
        }

        [HttpGet("/latest/{count}")]
        public async Task<ActionResult<List<NewsSentimentFeedResource>>> GetLastestAsync(int count, CancellationToken cancellationToken)
        {
            var feeds = await _newSentimentPersitenceRepository.GetLatestAsync(count, cancellationToken);
            if (feeds == null || feeds.Count == 0)
            {
                return NotFound("No feeds found.");
            }
            var feedResources = feeds.Select(x => _entityResourceMapper.MapToResource(x)).ToList();
            return Ok(feedResources);
        }

        [HttpGet("/all")]
        public async Task<ActionResult<List<NewsSentimentFeedResource>>> GetAllAsync(CancellationToken cancellationToken)
        {
            var feeds = await _newSentimentPersitenceRepository.GetAllAsync(cancellationToken);
            var feedResources = feeds?.Select(x => _entityResourceMapper.MapToResource(x)).ToList();
            return Ok(feedResources);
        }
    }
}
