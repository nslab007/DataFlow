
using DataCollectionService.Configurations;
using Microsoft.Extensions.Options;
using System.Diagnostics;

namespace DataCollectionService.Services
{
    public class WorkerService<T, TOptions> : BackgroundService 
        where T : class, new()
        where TOptions : CollectorOptions
    {
        protected readonly IDataCollectorService<T> collectorService;
        protected readonly IOptions<TOptions> options;
        private readonly IKafkaProducerService kafkaProducerService;

        public WorkerService(IDataCollectorService<T> collectorService, IOptions<TOptions> options, IKafkaProducerService kafkaProducerService)
        {
            this.collectorService = collectorService;
            this.options = options;
            this.kafkaProducerService = kafkaProducerService;
        }

        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested) 
            {
                kafkaProducerService.Send();
                //var data = await collectorService.CollectAsync(cancellationToken);
                //Debug.WriteLine(data);
                await Task.Delay(TimeSpan.FromSeconds(options.Value.RefreshRate), cancellationToken);
            }
        }
    }
}
