using DataCollectionService.Models.Vantage;
using Kafka.Consumer.Handler;

namespace DataStorageService.MessageHandlers
{
    public class AlphaVantageNewsSentimentProcessedMessageHandler : IMessageHandler<AlphaVantageNewSentimentResult>
    {
        public async Task HandleMessageAsync(AlphaVantageNewSentimentResult message, CancellationToken cancellationToken)
        {
            Console.WriteLine(message);
            await Task.CompletedTask;
        }
    }
}
