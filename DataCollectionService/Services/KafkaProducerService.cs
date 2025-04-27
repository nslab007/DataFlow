using Confluent.Kafka;

namespace DataCollectionService.Services
{
    public class KafkaProducerService : IKafkaProducerService
    {
        private IProducer<Null, string> producer;
        public string Topic { get; set; } = "new-sentiment-topic";
        public KafkaProducerService()
        {
            var configuration = new ProducerConfig
            {
                BootstrapServers = "localhost:9092",
                //Acks = Acks.All
            };
            producer = new ProducerBuilder<Null, string>(configuration).Build();
        }

        public void Send()
        {
            producer.Produce(Topic, new Message<Null, string> { Value = "Hello, Kafka!" }, (deliveryReport) =>
            {
                if (deliveryReport.Error.IsError)
                {
                    Console.WriteLine($"Delivery Error: {deliveryReport.Error.Reason}");
                }
                else
                {
                    Console.WriteLine($"Delivered to {deliveryReport.TopicPartitionOffset}");
                }
            });
            producer.Flush(TimeSpan.FromSeconds(10));

        }
    }
}
