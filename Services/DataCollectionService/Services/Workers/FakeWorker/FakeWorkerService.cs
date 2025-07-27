using DataCollectionService.Configurations.AlphaVantage;
using DataCollectionService.Models.Vantage;
using DataCollectionService.Services.Operations.Bases;
using Kafka.Producer;
using Microsoft.Extensions.Options;
using Sample.Data;
using System.Text.Json;
namespace DataCollectionService.Services.Workers.FakeWorker
{
    public class FakeWorkerService : BackgroundService
    {
        private readonly IOptions<AlphaVantageOptions> options;
        private readonly IKafkaProducerService<string> kafkaProducerService;
        private readonly IDataCollectorService<AlphaVantageNewSentimentResult> dataCollectorService;
        private readonly ILogger<FakeWorkerService> logger;

        public FakeWorkerService(
            IOptions<AlphaVantageOptions> options,
            IKafkaProducerService<string> kafkaProducerService,
            IDataCollectorService<AlphaVantageNewSentimentResult> dataCollectorService,
            ILogger<FakeWorkerService> logger
            )
        {
            this.options = options;
            this.kafkaProducerService = kafkaProducerService;
            this.dataCollectorService = dataCollectorService;
            this.logger = logger;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            logger.LogInformation("[DATA COLLECTOR (__FAKE__) - WORKER] started.");
            var serializerOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var fakeData = JsonResourceLoader.LoadSampleJson();

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var alteredData = dataCollectorService.AlterFakeData(fakeData, serializerOptions);
                    await kafkaProducerService.SendAsync(alteredData, stoppingToken);

                    logger.LogInformation("[DATA COLLECTOR (__FAKE__) - WORKER] just sent a new message.");
                    logger.LogDebug("[DATA COLLECTOR (__FAKE__) - WORKER] Message content: {MessageContent}", alteredData);
                }
                catch (Exception e)
                {
                    logger.LogError(e, "[DATA COLLECTOR (__FAKE__) - WORKER] : ERROR : {ErrorMessage}", e.Message); 
                }
                finally
                {
                    /* / 100 just to reduce the waiting time */
                    await Task.Delay(TimeSpan.FromSeconds(options.Value.RefreshRate / 100), stoppingToken);
                }
            }
        }
    }
}
