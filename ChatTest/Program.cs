// See https://aka.ms/new-console-template for more information
using Kafka.Producer;

Console.WriteLine("Hello, World!");

var producer = new KafkaProducerService<string>("localhost:9092", "news-sentiment-raw", "datacollector-datatransform-group");

while (true)
{
    var message = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(message))
    {
        producer.Send(message);
        Console.WriteLine($"Sent message: {message}");
    }   
}





