using DataCollectionService.Models.Vantage;
using Kafka.Consumer.Handler;
using Kafka.Producer;
    using System.Text.Json;
namespace DataTransformationService.MessageHandlers
{
    public class AlphaVantageNewSentimentRawMessageHandler : IMessageHandler<string>
    {
        private readonly IKafkaProducerService<AlphaVantageNewSentimentResult> _kafkaProducer;

        public AlphaVantageNewSentimentRawMessageHandler(
            IKafkaProducerService<AlphaVantageNewSentimentResult> kafkaProducer)
        {
            _kafkaProducer = kafkaProducer;
        }
        public async  Task HandleMessageAsync(string message, CancellationToken cancellationToken)
        {
            var data = JsonSerializer.Deserialize<AlphaVantageNewSentimentResult>(message);
            if (data == null)
            {
                throw new InvalidOperationException(
                    $"Failed to deserialize response to {typeof(AlphaVantageNewSentimentResult).Name}");
            }

            Console.WriteLine($"Received message with {message} items.");
            await _kafkaProducer.SendAsync(data, cancellationToken);
            Console.WriteLine($"Send {message} items.");
        }
    }
}
