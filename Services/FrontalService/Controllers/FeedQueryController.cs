using FrontalService.Communication;
using Microsoft.AspNetCore.Mvc;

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
        public async Task<IActionResult> GetAsync(long feedId, CancellationToken cancellationToken)
        {
            var feed = await _communicationService.GetAsync(feedId, cancellationToken);
            return Ok(feed);
        }

        [HttpGet("/latest/{count}")]
        public async Task<IActionResult> GetLastestAsync(int count, CancellationToken cancellationToken)
        {
            var feeds = await _communicationService.GetLastestAsync(count, cancellationToken);
            return Ok(feeds);
        }

        [HttpGet("/all")]
        public async Task<IActionResult> GetAllAsync(CancellationToken cancellationToken)
        {
            var feeds = await _communicationService.GetAllAsync(cancellationToken);
            return Ok(feeds);
        }
    }
}
