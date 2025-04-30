using DataCollectionService.Models.Vantage;
using Kafka.Consumer.Handler;
namespace DataTransformationService.MessageHandlers
{
    public class AlphaVantageNewSentimentRawMessageHandler : IMessageHandler<string>
    {
        public async  Task HandleMessageAsync(string message, CancellationToken cancellationToken)
        {
            await Task.CompletedTask;
            Console.WriteLine($"Received message with {message} items.");
        }
    }
}
