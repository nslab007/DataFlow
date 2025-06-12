using FrontalService.Communication.ApiServiceToService.Feeds;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models.Resources.AlphaVantage;

namespace FrontalService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class FeedQueryController : ControllerBase
    {
        private readonly IFeedCommunicationService apiServiceToServiceDataStorageService;
        public FeedQueryController(IFeedCommunicationService apiServiceToServiceDataStorageService)
        {
            this.apiServiceToServiceDataStorageService = apiServiceToServiceDataStorageService;
        }

        [HttpGet("/{feedId}")]
        public async Task<ActionResult<NewsSentimentFeedResource>> GetAsync(long feedId, CancellationToken cancellationToken)
        {
            if (feedId <= 0)
            {
                return BadRequest("Invalid feed ID.");
            }
            var feed = await apiServiceToServiceDataStorageService.GetAsync(feedId, cancellationToken);
            return Ok(feed);
        }

        [HttpGet("/latest/{count:int?}")]
        public async Task<ActionResult<List<NewsSentimentFeedResource>>> GetLastestAsync(int? count, CancellationToken cancellationToken)
        {
            if (count == null || count <= 0)
            {
                count = 50;
            }
            var feeds = await apiServiceToServiceDataStorageService.GetLastestAsync(count.Value, cancellationToken);
            if (feeds == null || feeds.Count == 0)
            {
                return NotFound("No feeds found.");
            }
            return Ok(feeds);
        }

        [HttpGet("/all")]
        public async Task<ActionResult<List<NewsSentimentFeedResource>>> GetAllAsync(CancellationToken cancellationToken)
        {
            var feeds = await apiServiceToServiceDataStorageService.GetAllAsync(cancellationToken);
            if (feeds == null || feeds.Count == 0)
            {
                return NotFound("No feeds found.");
            }
            return Ok(feeds);
        }
    }
}
