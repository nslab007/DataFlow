using FrontalService.Communication;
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
        private readonly IFeedCommunicationService _communicationService;
        public FeedQueryController(IFeedCommunicationService communicationService)
        {
            _communicationService = communicationService;
        }

        [HttpGet("/{feedId}")]
        public async Task<ActionResult<NewsSentimentFeedResource>> GetAsync(long feedId, CancellationToken cancellationToken)
        {
            if (feedId <= 0)
            {
                return BadRequest("Invalid feed ID.");
            }
            var feed = await _communicationService.GetAsync(feedId, cancellationToken);
            return Ok(feed);
        }

        [HttpGet("/latest/{count:int?}")]
        public async Task<ActionResult<List<NewsSentimentFeedResource>>> GetLastestAsync(int? count, CancellationToken cancellationToken)
        {
            if (count == null || count <= 0)
            {
                count = 50;
            }
            var feeds = await _communicationService.GetLastestAsync(count.Value, cancellationToken);
            if (feeds == null || feeds.Count == 0)
            {
                return NotFound("No feeds found.");
            }
            return Ok(feeds);
        }

        [HttpGet("/all")]
        public async Task<ActionResult<List<NewsSentimentFeedResource>>> GetAllAsync(CancellationToken cancellationToken)
        {
            var feeds = await _communicationService.GetAllAsync(cancellationToken);
            if (feeds == null || feeds.Count == 0)
            {
                return NotFound("No feeds found.");
            }
            return Ok(feeds);
        }
    }
}
