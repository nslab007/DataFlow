using System.Globalization;
using System.Text.Json.Serialization;
using System.Text.Json;

namespace DataCollectionService.Converters.AlphaVantage
{
    /// <summary>
    /// A custom JSON converter for <see cref="DateTime"/> that handles a specific format: "yyyyMMddTHHmmss".
    /// Example: "20240504T223000".
    /// </summary>
    public class CustomDateTimeConverter : JsonConverter<DateTime>
    {
        /// <summary>
        /// The date and time format used for parsing and formatting.
        /// </summary>
        private const string Format = "yyyyMMddTHHmmss";

        /// <summary>
        /// Reads and converts the JSON string to a <see cref="DateTime"/> using the specified format.
        /// </summary>
        /// <param name="reader">The JSON reader.</param>
        /// <param name="typeToConvert">The type to convert (DateTime).</param>
        /// <param name="options">Serialization options.</param>
        /// <returns>A <see cref="DateTime"/> parsed from the string.</returns>
        /// <exception cref="FormatException">Thrown when the input string is not in the expected format.</exception>
        public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var str = reader.GetString();
            return DateTime.ParseExact(str, Format, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Writes a <see cref="DateTime"/> value as a string in the specified format.
        /// </summary>
        /// <param name="writer">The JSON writer.</param>
        /// <param name="value">The <see cref="DateTime"/> value to write.</param>
        /// <param name="options">Serialization options.</param>
        public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString(Format));
        }
    }

}
