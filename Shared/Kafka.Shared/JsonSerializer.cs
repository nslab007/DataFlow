using Confluent.Kafka;
using Microsoft.Extensions.Logging;
using Serilog;
using System.Text;
using System.Text.Json;

namespace Kafka.Shared
{
    /* 
     * Kafka producer is not able to handle Classes
     * with default serializer so we add this one
     * */
    public class JsonSerializer<TMessage> : ISerializer<TMessage>
    {
        public byte[] Serialize(TMessage data, SerializationContext context)
        {
            if (data == null)
                return null;

            return Encoding.UTF8.GetBytes(JsonSerializer.Serialize(data));
        }
    }

    public class JsonDeserializer<T>() : IDeserializer<T>
    {    
        public T Deserialize(ReadOnlySpan<byte> data, bool isNull, SerializationContext context)
        {
            if (isNull || data == null)
            {
                Log.Logger.Information("Received null data for deserialization.");
                return default;
            }

            var json = Encoding.UTF8.GetString(data);
            if (string.IsNullOrWhiteSpace(json))
            {
                Log.Logger.Information("Received empty JSON string for deserialization.");
                return default; 
            }

            try
            {
                return JsonSerializer.Deserialize<T>(json);
            }
            catch (Exception e)
            {
                Log.Logger.Error(e, $"Failed to deserialize JSON: {e.Message}");
                throw;
            }
        }
    }
}