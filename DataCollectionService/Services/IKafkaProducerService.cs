namespace DataCollectionService.Services
{
    public interface IKafkaProducerService
    {
        string Topic { get; set; }

        void Send();
    }
}