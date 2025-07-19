namespace Kafka.Shared.Exceptions
{
    public class KafkaSettingsException : Exception
    {
        public KafkaSettingsException() : base("Kafka settings are not properly configured.")
        {
            
        }
        public KafkaSettingsException(string message) : base(message)
        {

        }
        public KafkaSettingsException(string message, Exception innerException) : base(message, innerException)
        {

        }

        public KafkaSettingsException(string parameterName, string message) : base($"Parameter '{parameterName}' is invalid: {message}")
        {
        }
    }
}
