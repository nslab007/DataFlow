using FrontalService.Communication.ApiServiceToService.DataCollection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models.DataCollection;

namespace FrontalService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class IngestionConfigurationController : ControllerBase
    {
        private readonly IIngestionConfigurationCommunicationService ingestionConfigurationCommunicationService;

        public IngestionConfigurationController(IIngestionConfigurationCommunicationService ingestionConfigurationCommunicationService)
        {
            this.ingestionConfigurationCommunicationService = ingestionConfigurationCommunicationService;
        }

        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<IngestionConfigurationResource>>> GetAllAsync(CancellationToken cancellationToken)
        {
            var configurations = await ingestionConfigurationCommunicationService.GetAllAsync(cancellationToken);
            if (configurations == null || !configurations.Any())
            {
                return NotFound("No ingestion configurations found.");
            }
            return Ok(configurations);
        }

        [HttpGet("all/active")]
        public ActionResult<IEnumerable<IngestionConfigurationResource>> GetAllActiveAsync(CancellationToken cancellationToken)
        {
            var configurations = ingestionConfigurationCommunicationService.GetAllActiveAsync(cancellationToken);
            return Ok(configurations);
        }

        [HttpGet("{configurationId}")]
        public async Task<ActionResult<IngestionConfigurationResource>> GetByIdAsync(long configurationId, CancellationToken cancellationToken)
        {
            var configuration = await ingestionConfigurationCommunicationService.GetByIdAsync(configurationId, cancellationToken);
            if (configuration == null)
            {
                return NotFound($"Ingestion configuration with ID {configurationId} not found.");
            }
            return Ok(configuration);
        }

        [HttpGet("tickers/{tickers}")]
        public async Task<ActionResult<IngestionConfigurationResource>> GetByTickersAsync(string tickers, CancellationToken cancellationToken)
        {
            var configuration = await ingestionConfigurationCommunicationService.GetByTickersAsync(tickers, cancellationToken);
            if (configuration == null)
            {
                return NotFound($"Ingestion configuration with tickers '{tickers}' not found.");
            }
            return Ok(configuration);
        }

        [HttpPost]
        public async Task<ActionResult<IngestionConfigurationResource>> CreateConfigurationAsync(
            [FromBody] IngestionConfigurationResource configuration,
            CancellationToken cancellationToken)
        {
            if (configuration == null)
            {
                return BadRequest("Configuration resource cannot be null.");
            }
            var createdConfiguration = await ingestionConfigurationCommunicationService.CreateConfigurationAsync(configuration, cancellationToken);
            return Ok(createdConfiguration);
        }

        [HttpPut]
        public async Task<ActionResult<IngestionConfigurationResource>> UpdateConfigurationAsync(
            [FromBody] IngestionConfigurationResource configuration,
            CancellationToken cancellationToken)
        {
            if (configuration == null)
            {
                return BadRequest("Configuration resource cannot be null.");
            }
            var updatedConfiguration = await ingestionConfigurationCommunicationService.UpdateConfigurationAsync(configuration, cancellationToken);
            if (updatedConfiguration == null)
            {
                return NotFound($"Ingestion configuration with ID {configuration.Id} not found.");
            }
            return Ok(updatedConfiguration);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteConfigurationAsync(int id, CancellationToken cancellationToken)
        {
            var deletedConfiguration = await ingestionConfigurationCommunicationService.DeleteConfigurationAsync(id, cancellationToken);
            if (!deletedConfiguration)
            {
                return NotFound($"Ingestion configuration with ID {id} didn't succeed.");
            }
            return NoContent();
        }
    }
}
