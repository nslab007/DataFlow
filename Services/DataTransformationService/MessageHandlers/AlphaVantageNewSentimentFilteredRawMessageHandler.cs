using DataCollectionService.Models.Vantage;
using Kafka.Consumer.Handler;
using Kafka.Producer;
using Models;
using System.Text.Json;
namespace DataTransformationService.MessageHandlers
{
    public class AlphaVantageNewSentimentFilteredRawMessageHandler : IMessageHandler<string>
    {
        private readonly IKafkaProducerService<RawDataEnveloppe<AlphaVantageNewSentimentResult>> _kafkaProducer;

        public AlphaVantageNewSentimentFilteredRawMessageHandler(
            IKafkaProducerService<RawDataEnveloppe<AlphaVantageNewSentimentResult>> kafkaProducer)
        {
            _kafkaProducer = kafkaProducer;
        }
        public async Task HandleMessageAsync(string message, CancellationToken cancellationToken)
        {
            var data = JsonSerializer.Deserialize<RawDataEnveloppe<AlphaVantageNewSentimentResult>>(message);
            if (data == null)
            {
                throw new InvalidOperationException(
                    $"Failed to deserialize response to {typeof(AlphaVantageNewSentimentResult).Name}");
            }

            Console.WriteLine($"[DATA TRANSFORMER] Received message Id={data.MessageId}, Timestamp={data.Timestamp}");
            await _kafkaProducer.SendAsync(data, cancellationToken);
            Console.WriteLine($"[DATA TRANSFORMER] Sent message Id={data.MessageId}, Timestamp={data.Timestamp}");
        }
    }
}
