using Confluent.Kafka;

namespace Kafka.Shared.Settings
{
    public class KafkaConsumerSettings : KafkaSettings
    {
        public const string KafkaConsumer = "KafkaConsumers";
        public string GroupId { get; set; }
        public bool EnableAutoCommit { get; set; }
        public int CollectionRateInMilliseconds { get; set; } /* in milliseconds */
        public AutoOffsetReset AutoOffsetReset { get; set; } = AutoOffsetReset.Latest;
    }
}
