using DataCollectionService.Models.Vantage;
using DataCollectionService.Services.Operations.Bases;
using Microsoft.AspNetCore.Mvc;
using Models.DataCollection;
using Sample.Data;
using System.Text.Json;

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
            var configuration = new IngestionConfigurationResource()
            {
                Tickers = "AAPL"
            };
            var response = await dataCollectorService.CollectAsync(configuration, cancellationToken);
            return Ok(response);
        }

        [HttpGet("news-feed/raw")]
        public async Task<IActionResult> GetNewsSentimentRawAsync(CancellationToken cancellationToken)
        {
            var configuration = new IngestionConfigurationResource()
            {
                Tickers = "AAPL"
            };
            var response = await dataCollectorService.CollectRawAsync(configuration, cancellationToken);
            return Ok(response);
        }

        [HttpGet("news-feed/trigger-publish-default-AAPL")]
        public async Task<IActionResult> TriggerNewsSentimentRawAsync(CancellationToken cancellationToken)
        {
            var configuration = new IngestionConfigurationResource()
            {
                Tickers = "AAPL"
            };
            await dataCollectorService.CollectAndPublishAsync(configuration, cancellationToken);
            return Ok();
        }

        [HttpGet("news-feed/trigger-publish/{ticker}")]
        public async Task<IActionResult> TriggerTickeredNewsSentimentRawAsync(
            string ticker, 
            CancellationToken cancellationToken)
        {
            var configuration = new IngestionConfigurationResource()
            {
                Tickers = ticker
            };
            await dataCollectorService.CollectAndPublishAsync(configuration, cancellationToken);
            return Ok();
        }

        [HttpGet("news-feed/trigger-publish-fake")]
        public async Task<IActionResult> TriggerNewsSentimentRawFakeAsync(CancellationToken cancellationToken)
        {
            await dataCollectorService.CollectAndPublishFakeDataAsync(cancellationToken);
            return Ok();
        }
    }
}
