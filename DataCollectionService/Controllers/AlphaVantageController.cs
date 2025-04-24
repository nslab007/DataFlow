using DataCollectionService.Models.Vantage;
using DataCollectionService.Services;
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
        public async Task<IActionResult> GetNewsSentimentAsync()
        {
            var response = await dataCollectorService.CollectAsync();
            return Ok(response);
        }

        [HttpGet("news-feed/raw")]
        public async Task<IActionResult> GetNewsSentimentRawAsync()
        {
            var response = await dataCollectorService.CollectRawAsync();
            return Ok(response);
        }
    }
}
