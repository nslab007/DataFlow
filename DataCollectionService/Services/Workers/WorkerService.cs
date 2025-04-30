using DataCollectionService.Configurations;
using DataCollectionService.Services.Operations.Bases;
using Kafka.Producer;
using Microsoft.Extensions.Options;
using System.Diagnostics;

namespace DataCollectionService.Services.Workers
{
    public class WorkerService<T, TOptions> : BackgroundService
        where T : class, new()
        where TOptions : CollectorOptions
    {
        protected readonly IDataCollectorService<T> collectorService;
        protected readonly IOptions<TOptions> options;
        private readonly IKafkaProducerService<string> kafkaProducerService;

        public WorkerService(IDataCollectorService<T> collectorService, IOptions<TOptions> options, IKafkaProducerService<string> kafkaProducerService)
        {
            this.collectorService = collectorService;
            this.options = options;
            this.kafkaProducerService = kafkaProducerService;
        }

        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                //var data = await collectorService.CollectAsync(cancellationToken);

                var data = DateTime.Now.ToString();
                Console.WriteLine(data);
                await kafkaProducerService.SendAsync(DateTime.Now.ToString(), cancellationToken);

                await Task.Delay(TimeSpan.FromSeconds(options.Value.RefreshRate), cancellationToken);
            }
        }
    }
}
