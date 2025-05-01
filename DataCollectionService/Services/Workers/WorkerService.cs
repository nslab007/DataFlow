using DataCollectionService.Configurations;
using DataCollectionService.Models.Vantage;
using DataCollectionService.Services.Operations.Bases;
using Kafka.Producer;
using Microsoft.Extensions.Options;

namespace DataCollectionService.Services.Workers
{
    public class WorkerService<TMessage, TOptions> : BackgroundService
        where TMessage : class, new()
        where TOptions : CollectorOptions
    {
        protected readonly IDataCollectorService<AlphaVantageNewSentimentResult> collectorService;
        protected readonly IOptions<TOptions> options;
        private readonly IKafkaProducerService<string> kafkaProducerService;

        public WorkerService(
            IDataCollectorService<AlphaVantageNewSentimentResult> collectorService, 
            IOptions<TOptions> options, 
            IKafkaProducerService<string> kafkaProducerService)
        {
            this.collectorService = collectorService;
            this.options = options;
            this.kafkaProducerService = kafkaProducerService;
        }

        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                var data = await collectorService.CollectRawAsync(cancellationToken);

                Console.WriteLine(data);
                await kafkaProducerService.SendAsync(data, cancellationToken);

                await Task.Delay(TimeSpan.FromSeconds(options.Value.RefreshRate), cancellationToken);
            }
        }
    }
}
