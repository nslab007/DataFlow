using Microsoft.AspNetCore.Mvc;
using Models.Resources.AlphaVantage;
using StatisticsService.Repositories;
using System.Globalization;
namespace StatisticsService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatisticsController : ControllerBase
    {
        private const string DateFormat = "yyyy-MM-dd";
        private readonly ISentimentCounterRepository feedSentimentCounterRepository;

        public StatisticsController(ISentimentCounterRepository feedSentimentCounterRepository)
        {
            this.feedSentimentCounterRepository = feedSentimentCounterRepository;
        }
        [HttpGet("sentiments-counter/global")]
        public async Task<ActionResult<FeedsSentimentCounterResource>> GetGlobalSentimentsCounterAsync(CancellationToken cancellationToken)
        {
            var globalCounter = await feedSentimentCounterRepository.GetSentimentCounterGlobalAsync(cancellationToken);
            return Ok(globalCounter);
        }

        [HttpGet("sentiments-counter/id-key-date/{idKeyDate}")]
        public async Task<ActionResult<FeedsSentimentCounterResource>> GetDatedSentimentsCounterAsync(string idKeyDate, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(idKeyDate))
            {
                return BadRequest("The idKeyDate parameter cannot be null or empty.");
            }
            if (!DateTime.TryParseExact(
                idKeyDate, 
                DateFormat, 
                CultureInfo.InvariantCulture,
                DateTimeStyles.None, 
                out _))
            {
                return BadRequest($"The idKeyDate={idKeyDate} parameter is not a valid date format {DateFormat}.");
            }
            var counterByKeyDate = await feedSentimentCounterRepository.GetSentimentCounterByIdKeyAsync(idKeyDate, cancellationToken);
            return Ok(counterByKeyDate);
        }
    }
}
