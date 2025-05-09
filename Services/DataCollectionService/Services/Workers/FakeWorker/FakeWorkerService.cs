using DataCollectionService.Configurations;
using DataCollectionService.Configurations.AlphaVantage;
using DataCollectionService.Models.Vantage;
using Kafka.Producer;
using Microsoft.Extensions.Options;
using Models;
using Sample.Data;
using System.Text.Json;
namespace DataCollectionService.Services.Workers.FakeWorker
{
    public class FakeWorkerService : BackgroundService
    {
        private readonly IOptions<AlphaVantageOptions> options;
        private readonly IKafkaProducerService<string> kafkaProducerService;
        public FakeWorkerService(IOptions<AlphaVantageOptions> options, IKafkaProducerService<string> kafkaProducerService)
        {
            this.options = options;
            this.kafkaProducerService = kafkaProducerService;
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
                    var alteredData = AddNewFreshFeed(fakeData, serializerOptions);
                    await kafkaProducerService.SendAsync(alteredData, stoppingToken);
                    Console.WriteLine($"[DATA COLLECTOR (__FAKE__) - WORKER] just sent a new message.");
                }
                catch (Exception e)
                {
                    Console.WriteLine($"[DATA COLLECTOR (__FAKE__) - WORKER] : ERROR : {e.Message}");
                }
                finally
                {
                    await Task.Delay(TimeSpan.FromSeconds(options.Value.RefreshRate), stoppingToken);
                }
            }
        }

        private static string AddNewFreshFeed(string fakeData, JsonSerializerOptions jsonSerializerOptions)
        {
            var fakeDataObj = JsonSerializer.Deserialize<AlphaVantageNewSentimentResult>(fakeData, jsonSerializerOptions);
            if (fakeDataObj?.Feeds?.FirstOrDefault() == null)
            {
                throw new InvalidOperationException("No feeds found in the fake data.");
            }

            var changingField = $"{DateTime.Now.ToLongDateString()}-{DateTime.Now.ToLongTimeString()}-";

            var updatedFeed = fakeDataObj.Feeds.First();
            fakeDataObj.Feeds.RemoveAt(1);
            updatedFeed.Title = changingField + updatedFeed.Title;
            updatedFeed.Summary = changingField + updatedFeed.Summary;

            var envelopped = new RawDataEnveloppe<AlphaVantageNewSentimentResult>()
            {
                MessageId = Guid.NewGuid(),
                Timestamp = DateTime.Now,
                Data = fakeDataObj
            };

            return JsonSerializer.Serialize(envelopped, jsonSerializerOptions);
        }
    }
}
