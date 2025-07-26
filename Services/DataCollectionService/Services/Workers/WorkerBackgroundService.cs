using DataCollectionService.Configurations;
using DataCollectionService.Models.Vantage;
using DataCollectionService.Services.DataAccessServices;
using DataCollectionService.Services.Operations.Bases;
using DataCollectionService.Services.Workers.FakeWorker;
using Kafka.Producer;
using Microsoft.Extensions.Options;
using Models.DataCollection;

namespace DataCollectionService.Services.Workers
{
    public class WorkerBackgroundService<TMessage, TOptions> : BackgroundService
        where TMessage : class, new()
        where TOptions : CollectorOptions
    {
        protected readonly IDataCollectorService<AlphaVantageNewSentimentResult> _collectorService;
        protected readonly IOptions<TOptions> _options;
        private readonly IKafkaProducerService<string> _kafkaProducerService;
        private readonly IServiceScopeFactory serviceScopeFactory;
        private readonly ILogger<WorkerBackgroundService<TMessage, TOptions>> logger;

        public WorkerBackgroundService(
            IDataCollectorService<AlphaVantageNewSentimentResult> collectorService, 
            IOptions<TOptions> options, 
            IKafkaProducerService<string> kafkaProducerService,
            IServiceScopeFactory serviceScopeFactory,
            ILogger<WorkerBackgroundService<TMessage, TOptions>> logger)
        {
            this._collectorService = collectorService;
            this._options = options;
            this._kafkaProducerService = kafkaProducerService;
            this.serviceScopeFactory = serviceScopeFactory;
            this.logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            await using var serviceScope = serviceScopeFactory.CreateAsyncScope();
            var configService = 
                serviceScope.ServiceProvider.GetRequiredService<IIngestionConfigurationService>();
            
            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    var ingestionConfigurations = configService.GetAllActiveConfigurations()?.ToList() ?? []; 
                    for (int i = 0; i < ingestionConfigurations.Count; i++)
                    {
                        var config = ingestionConfigurations[i];
                        if (config == null)
                        {
                            logger.LogError($"[DATA COLLECTOR - WORKER] : ERROR : Configuration at index {i} is null.");
                            continue;
                        }

                        await CollectAndPublishAsync(config, cancellationToken);
                    }
                }
                catch (Exception e)
                {
                    logger.LogError(e, "[DATA COLLECTOR - WORKER] : ERROR : {ErrorMessage}", e.Message);
                }
                finally 
                {
                    await Task.Delay(TimeSpan.FromSeconds(_options.Value.RefreshRate), cancellationToken);
                }
            }
        }

        private async Task CollectAndPublishAsync(IngestionConfigurationResource config, CancellationToken cancellationToken)
        {
            var currentTickerChunks = await _collectorService.CollectRawChunkedAsync(config, cancellationToken: cancellationToken);
            foreach (var chunk in currentTickerChunks)
            {
                logger.LogDebug("[DATA COLLECTOR - WORKER] just collected data for configuration {ConfigurationId}, Tickers={Tickers}.", config.Id, config.Tickers);
                await _kafkaProducerService.SendAsync(chunk, cancellationToken);
            }
        }

        private void PublishDataAsync()
        {

        }
    }
}
