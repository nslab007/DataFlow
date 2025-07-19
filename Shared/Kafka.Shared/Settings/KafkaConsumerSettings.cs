using Confluent.Kafka;

namespace Kafka.Shared.Settings
{
    public class KafkaConsumerSettings
    {
        public string TopicName { get; set; }
        public string GroupId { get; set; }
        public bool EnableAutoCommit { get; set; }
        public int CollectionRateInMilliseconds { get; set; } /* in milliseconds */
        public AutoOffsetReset AutoOffsetReset { get; set; } = AutoOffsetReset.Latest;
    }
}
