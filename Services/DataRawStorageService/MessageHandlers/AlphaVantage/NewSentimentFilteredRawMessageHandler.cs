using DataCollectionService.Models.Vantage;
using DataRawStorageService.Models.Mongo.AlphaVantage;
using Kafka.Consumer.Handler;
using Models;
using System.Text.Json;
namespace DataRawStorageService.MessageHandlers.AlphaVantage
{
    public class NewSentimentFilteredRawMessageHandler : IMessageHandler<string>
    {
        public NewSentimentFilteredRawMessageHandler()
        {
        }
        public async Task HandleMessageAsync(string message, CancellationToken cancellationToken)
        {
            var data = JsonSerializer.Deserialize<RawDataEnveloppe<AlphaVantageNewSentimentResult>>(message);
            if (data == null)
            {
                throw new InvalidOperationException(
                    $"Failed to deserialize response to {typeof(AlphaVantageNewSentimentResult).Name}");
            }

            var bson = new NewSentimentResultBson();
            

            Console.WriteLine($"Received message with {data} items.");
        }
    }
}
