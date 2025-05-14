using FrontalService.Communication;
using Microsoft.AspNetCore.Mvc;
using Models.Resources.AlphaVantage;

namespace FrontalService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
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
            var feed = await _communicationService.GetAsync(feedId, cancellationToken);
            return Ok(feed);
        }

        [HttpGet("/latest/{count}")]
        public async Task<ActionResult<List<NewsSentimentFeedResource>>> GetLastestAsync(int count, CancellationToken cancellationToken)
        {
            var feeds = await _communicationService.GetLastestAsync(count, cancellationToken);
            return Ok(feeds);
        }

        [HttpGet("/all")]
        public async Task<ActionResult<List<NewsSentimentFeedResource>>> GetAllAsync(CancellationToken cancellationToken)
        {
            var feeds = await _communicationService.GetAllAsync(cancellationToken);
            return Ok(feeds);
        }
    }
}
