using DataCollectionService.Configurations;
using DataCollectionService.Models.Vantage;
using DataCollectionService.Services.DataAccessServices;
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
        private readonly IIngestionConfigurationService ingestionConfigurationService;

        public WorkerBackgroundService(
            IDataCollectorService<AlphaVantageNewSentimentResult> collectorService, 
            IOptions<TOptions> options, 
            IKafkaProducerService<string> kafkaProducerService,
            IIngestionConfigurationService ingestionConfigurationService)
        {
            this._collectorService = collectorService;
            this._options = options;
            this._kafkaProducerService = kafkaProducerService;
            this.ingestionConfigurationService = ingestionConfigurationService;
        }

        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    var ingestionConfigurations = ingestionConfigurationService.GetAllActiveConfigurations()?.ToList() ?? []; 
                    for (int i = 0; i < ingestionConfigurations.Count; i++)
                    {
                        var config = ingestionConfigurations[i];
                        if (config == null)
                        {
                            Console.WriteLine($"[DATA COLLECTOR - WORKER] : ERROR : Configuration at index {i} is null.");
                            continue;
                        }

                        var data = await _collectorService.CollectRawAsync(config, cancellationToken);
                        Console.WriteLine($"[DATA COLLECTOR - WORKER] just collected data for configuration {config.Id}, Tickers={config.Tickers}.");
                        await _kafkaProducerService.SendAsync(data, cancellationToken);
                    }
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
