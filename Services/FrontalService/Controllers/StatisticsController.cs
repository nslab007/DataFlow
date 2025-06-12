using FrontalService.Communication.ApiServiceToService.Statistics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models.Resources.AlphaVantage;

namespace FrontalService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StatisticsController : ControllerBase
    {
        private readonly INewsSentimentCounterService newsSentimentCounterService;

        public StatisticsController(INewsSentimentCounterService newsSentimentCounterService)
        {
            this.newsSentimentCounterService = newsSentimentCounterService;
        }

        [HttpGet("sentiments-counter/global")]
        public async Task<ActionResult<List<FeedsSentimentCounterResource>>> GetGlobalSentimentCounterAsync(CancellationToken cancellationToken)
        {
            var counterGlobal = await newsSentimentCounterService.GetGlobalSentimentsCounterAsync(cancellationToken);
            return Ok(counterGlobal);
        }

        [HttpGet("sentiments-counter/id-key-date/{idKeyDate}")]
        public async Task<ActionResult<List<FeedsSentimentCounterResource>>> GetDatedSentimentCounterAsync(string idKeyDate, CancellationToken cancellationToken)
        {
            var datedCounter = await newsSentimentCounterService.GetDatedSentimentsCounterAsync(idKeyDate, cancellationToken);
            return Ok(datedCounter);
        }
    }
}
