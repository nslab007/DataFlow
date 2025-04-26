using System.Globalization;
using System.Text.Json.Serialization;
using System.Text.Json;

namespace DataCollectionService.Converters.AlphaVantage
{
    public class CustomDateTimeConverter : JsonConverter<DateTime>
    {
        private const string Format = "yyyyMMddTHHmmss";

        public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var str = reader.GetString();
            return DateTime.ParseExact(str, Format, CultureInfo.InvariantCulture);
        }

        public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString(Format));
        }
    }
}
