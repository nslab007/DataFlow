using DataCollectionService.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DataCollectionService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlphaVantageController : ControllerBase
    {
        private readonly IDataCollectorService dataCollectorService;

        public AlphaVantageController(IDataCollectorService dataCollectorService)
        {
            this.dataCollectorService = dataCollectorService;
        }

        [HttpGet("news-feed")]
        public async Task<IActionResult> GetNewsSentimentAsync()
        {
            await dataCollectorService.CollectAsync();
            return Ok();
        }

        [HttpGet("news-feed/raw")]
        public async Task<IActionResult> GetNewsSentimentRawAsync()
        {
            var response = await dataCollectorService.CollectRawAsync();
            return Ok(response);
        }
    }
}
