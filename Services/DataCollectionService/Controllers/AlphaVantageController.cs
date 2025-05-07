using DataCollectionService.Models.Vantage;
using DataCollectionService.Services.Operations.Bases;
using Microsoft.AspNetCore.Mvc;

namespace DataCollectionService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlphaVantageController : ControllerBase
    {
        private readonly IDataCollectorService<AlphaVantageNewSentimentResult> dataCollectorService;

        public AlphaVantageController(IDataCollectorService<AlphaVantageNewSentimentResult> dataCollectorService)
        {
            this.dataCollectorService = dataCollectorService;
        }

        [HttpGet("news-feed")]
        public async Task<IActionResult> GetNewsSentimentAsync(CancellationToken cancellationToken)
        {
            var response = await dataCollectorService.CollectAsync(cancellationToken);
            return Ok(response);
        }

        [HttpGet("news-feed/raw")]
        public async Task<IActionResult> GetNewsSentimentRawAsync(CancellationToken cancellationToken)
        {
            var response = await dataCollectorService.CollectRawAsync(cancellationToken);
            return Ok(response);
        }

        [HttpGet("news-feed/trigger-publish")]
        public async Task<IActionResult> TriggerNewsSentimentRawAsync(CancellationToken cancellationToken)
        {
            await dataCollectorService.CollectAndPublishAsync(cancellationToken);
            return Ok();
        }
    }
}
