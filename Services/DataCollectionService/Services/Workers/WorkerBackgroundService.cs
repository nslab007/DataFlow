using DataCollectionService.Configurations;
using DataCollectionService.Models.Vantage;
using DataCollectionService.Services.Operations.Bases;
using Kafka.Producer;
using Microsoft.Extensions.Options;

namespace DataCollectionService.Services.Workers
{
    public class WorkerBackgroundService<TMessage, TOptions> : BackgroundService
        where TMessage : class, new()
        where TOptions : CollectorOptions
    {
        protected readonly IDataCollectorService<AlphaVantageNewSentimentResult> _collectorService;
        protected readonly IOptions<TOptions> _options;
        private readonly IKafkaProducerService<string> _kafkaProducerService;

        public WorkerBackgroundService(
            IDataCollectorService<AlphaVantageNewSentimentResult> collectorService, 
            IOptions<TOptions> options, 
            IKafkaProducerService<string> kafkaProducerService)
        {
            this._collectorService = collectorService;
            this._options = options;
            this._kafkaProducerService = kafkaProducerService;
        }

        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    var data = await _collectorService.CollectRawAsync(cancellationToken);
                    Console.WriteLine(data);
                    await _kafkaProducerService.SendAsync(data, cancellationToken);
                }
                catch (Exception e)
                {
                    Console.WriteLine($"[DATA COLLECTOR - WORKER] : ERROR : {e.Message}");
                }
                finally 
                {
                    await Task.Delay(TimeSpan.FromSeconds(_options.Value.RefreshRate), cancellationToken);
                }
            }
        }
    }
}
