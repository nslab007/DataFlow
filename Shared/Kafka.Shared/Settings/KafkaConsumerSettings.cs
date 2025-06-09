using Confluent.Kafka;

namespace Kafka.Shared.Settings
{
    public class KafkaConsumerSettings : KafkaSettings
    {
        public const string KafkaConsumer = "KafkaConsumers";
        public string GroupId { get; set; }
        public bool EnableAutoCommit { get; set; }
        public int CollectionRate { get; set; } /* in seconds */
        public AutoOffsetReset AutoOffsetReset { get; set; } = AutoOffsetReset.Latest;
    }
}
