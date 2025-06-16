using DataCollectionService.Services.DataAccessServices;
using Microsoft.AspNetCore.Mvc;
using Models.DataCollection;

namespace DataCollectionService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IngestionConfigurationController : ControllerBase
    {
        private readonly IIngestionConfigurationService ingestionConfigurationService;
        public IngestionConfigurationController(IIngestionConfigurationService ingestionConfigurationService)
        {
            this.ingestionConfigurationService = ingestionConfigurationService;
        }

        [HttpGet("all")]
        public ActionResult<IEnumerable<IngestionConfigurationResource>> GetAll()
        {
            var configurations = ingestionConfigurationService.GetAllConfigurations();
            return Ok(configurations);
        }

        [HttpGet("all/enabled")]
        public ActionResult<IEnumerable<IngestionConfigurationResource>> GetAllActive()
        {
            var configurations = ingestionConfigurationService.GetAllActiveConfigurations();
            return Ok(configurations);
        }

        [HttpGet("{id}")]
        public ActionResult<IngestionConfigurationResource> GetById(int id)
        {
            var configuration = ingestionConfigurationService.GetById(id);
            if (configuration == null)
            {
                return NotFound($"Ingestion configuration with ID {id} not found.");
            }
            return Ok(configuration);
        }

        [HttpGet("tickers/{tickers}")]
        public ActionResult<IngestionConfigurationResource> GetByTickers(string tickers)
        {
            var configuration = ingestionConfigurationService.GetByTickers(tickers);
            if (configuration == null)
            {
                return NotFound($"Ingestion configuration with tickers '{tickers}' not found.");
            }
            return Ok(configuration);
        }

        [HttpPost]
        public ActionResult<IngestionConfigurationResource> Create(IngestionConfigurationResource configurationResource)
        {
            if (configurationResource == null)
            {
                return BadRequest("Configuration resource cannot be null.");
            }
            var createdConfiguration = ingestionConfigurationService.Create(configurationResource);
            return Ok(createdConfiguration);
        }

        [HttpPut]
        public ActionResult<IngestionConfigurationResource> Update(IngestionConfigurationResource configurationResource)
        {
            if (configurationResource == null)
            {
                return BadRequest("Configuration resource cannot be null.");
            }
            var updatedConfiguration = ingestionConfigurationService.Update(configurationResource);
            return Ok(updatedConfiguration);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                ingestionConfigurationService.Delete(id);
                return Ok(id);
            }
            catch (KeyNotFoundException)
            {
                return NotFound($"Ingestion configuration with ID {id} not found.");
            }
        }
    }
}
