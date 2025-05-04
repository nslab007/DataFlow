using System.Text.Json;
using System.Text.Json.Serialization;

namespace Models.Converters
{
    /// <summary>
    /// A custom JSON converter that allows deserialization of integer values
    /// from either JSON numbers or strings containing numeric characters.
    /// </summary>
    public class StringToIntConverter : JsonConverter<int>
    {
        /// <summary>
        /// Reads and converts the JSON to an integer. Supports both numeric and string representations.
        /// </summary>
        /// <param name="reader">The reader to read from.</param>
        /// <param name="typeToConvert">The type being converted (int).</param>
        /// <param name="options">Options to use during deserialization.</param>
        /// <returns>The integer value.</returns>
        /// <exception cref="JsonException">Thrown when the JSON token cannot be converted to an integer.</exception>
        public override int Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            return reader.TokenType switch
            {
                JsonTokenType.Number => reader.GetInt32(),
                JsonTokenType.String when int.TryParse(reader.GetString(), out var value) => value,
                _ => throw new JsonException($"Cannot convert {reader.TokenType} to int")
            };
        }

        /// <summary>
        /// Writes the integer value as a JSON number.
        /// </summary>
        /// <param name="writer">The writer to write to.</param>
        /// <param name="value">The integer value to write.</param>
        /// <param name="options">Options to use during serialization.</param>
        public override void Write(Utf8JsonWriter writer, int value, JsonSerializerOptions options)
        {
            writer.WriteNumberValue(value);
        }
    }
}
