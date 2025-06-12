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

        public FakeWorkerService(
            IOptions<AlphaVantageOptions> options,
            IKafkaProducerService<string> kafkaProducerService,
            IDataCollectorService<AlphaVantageNewSentimentResult> dataCollectorService)
        {
            this.options = options;
            this.kafkaProducerService = kafkaProducerService;
            this.dataCollectorService = dataCollectorService;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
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
                    Console.WriteLine($"[DATA COLLECTOR (__FAKE__) - WORKER] just sent a new message.");
                }
                catch (Exception e)
                {
                    Console.WriteLine($"[DATA COLLECTOR (__FAKE__) - WORKER] : ERROR : {e.Message}");
                }
                finally
                {
                    await Task.Delay(TimeSpan.FromSeconds(options.Value.RefreshRate / 60), stoppingToken);
                }
            }
        }       
    }
}
