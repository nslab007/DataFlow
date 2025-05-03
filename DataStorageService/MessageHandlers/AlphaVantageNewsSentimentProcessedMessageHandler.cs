using DataCollectionService.Models.Vantage;
using Kafka.Consumer.Handler;
using Models;

namespace DataStorageService.MessageHandlers
{
    public class AlphaVantageNewsSentimentProcessedMessageHandler : IMessageHandler<RawDataEnveloppe<AlphaVantageNewSentimentResult>>
    {
        public async Task HandleMessageAsync(RawDataEnveloppe<AlphaVantageNewSentimentResult> message, CancellationToken cancellationToken)
        {
            Console.WriteLine(message);
            await Task.CompletedTask;
        }
    }
}
