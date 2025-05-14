// See https://aka.ms/new-console-template for more information
using DataCollectionService.Models.Vantage;
using Kafka.Producer;
using Models;
using System.Text.Json;

Console.WriteLine("Write something to feed datacollection Topic !");

var producer = new KafkaProducerService<string>("localhost:9092", "news-sentiment-raw");

while (true)
{
    var userInput = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(userInput))
    {
        var messageObj = new RawDataEnveloppe<AlphaVantageNewSentimentResult>
        {
            MessageId = Guid.NewGuid(),
            Timestamp = DateTime.UtcNow,
            Data = new AlphaVantageNewSentimentResult
            {
                Items = 1,
                SentimentScoreDefinition = $"Test Data SentimentScoreDefinition .{DateTime.UtcNow}",
                RelevanceScoreDefinition = $"Test Data RelevanceScoreDefinition .{DateTime.UtcNow}",
                Feeds =
                [
                    new Feed
                    {
                        Title = $"{userInput} ___ {DateTime.UtcNow}",
                        Url = "https://example.com/news/tech-stocks-ai",
                        TimePublished = DateTime.UtcNow,
                        Authors = new List<string> { "Auth1", "Auth2" },
                        Summary = "Technology stocks are climbing as investors bet on the future of artificial intelligence.",
                        BannerImageUrl = "https://example.com/images/ai-boom.jpg",
                        Source = "Example News",
                        CategoryWithinSource = "Technology",
                        SourceDomain = "example.com",
                        OverallSentimentScore = 0.75f,
                        OverallSentimentLabel = "Positive"
                    }
                ]
            }
        };

        var message = JsonSerializer.Serialize(messageObj);

        producer.Send(message);
        Console.WriteLine($"Sent message: {message}");
    }
}





