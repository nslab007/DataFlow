namespace Kafka.Shared.Settings
{
    public class KafkaConsumerSettings : KafkaSettings
    {
        public const string KafkaConsumer = "KafkaConsumer";
        public bool EnableAutoCommit { get; set; }
        public int CollectionRate { get; set; } /* in seconds */
    }
}
