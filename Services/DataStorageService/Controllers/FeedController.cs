using DataStorageService.Services;
using Microsoft.AspNetCore.Mvc;
namespace DataStorageService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeedController : ControllerBase
    {
        private readonly INewSentimentPersitenceRepository newSentimentPersitenceRepository;

        public FeedController(INewSentimentPersitenceRepository newSentimentPersitenceRepository)
        {
            this.newSentimentPersitenceRepository = newSentimentPersitenceRepository;
        }

        [HttpGet("/{feedId}")]
        public async Task<IActionResult> GetAsync(long feedId, CancellationToken cancellationToken)
        {
            var feed = await newSentimentPersitenceRepository.GetByIdAsync(feedId, cancellationToken);
            return Ok(feed);
        }

        [HttpGet("/latest/{count}")]
        public async Task<IActionResult> GetLastestAsync(int count, CancellationToken cancellationToken)
        {
            var feeds = await newSentimentPersitenceRepository.GetLatestAsync(count, cancellationToken);
            return Ok(feeds);
        }

        [HttpGet("/all")]
        public async Task<IActionResult> GetAllAsync(CancellationToken cancellationToken)
        {
            var feeds = await newSentimentPersitenceRepository.GetAllAsync(cancellationToken);
            return Ok(feeds);
        }
    }
}
