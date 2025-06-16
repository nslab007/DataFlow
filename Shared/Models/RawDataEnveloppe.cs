using System.Text.Json.Serialization;

namespace Models
{
    public class RawDataEnveloppe<T>
    {
        [JsonPropertyName("messageId")]
        public Guid MessageId { get; set; }
        [JsonPropertyName("timestamp")]
        public DateTime Timestamp { get; set; }
        [JsonPropertyName("data")]
        public T Data { get; set; }
        [JsonPropertyName("tickers")]
        public string Tickers { get; set; }

        public override string ToString()
        {
            return $"{nameof(MessageId)}:{MessageId}, " +
                $"{nameof(Timestamp)}:{Timestamp}, " +
                $"{nameof(Data)}:{Data}, {nameof(Tickers)}:{Tickers}";
        }
    }
}
