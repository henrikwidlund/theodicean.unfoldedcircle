using System.Globalization;
using System.Text.Json;

namespace UnfoldedCircle.Models;

/// <summary>
/// Writes a time as an RFC 3339 UTC date-time with milliseconds, for example 2025-03-18T07:30:00.000Z.
/// </summary>
public sealed class Rfc3339DateTimeOffsetMsConverter : JsonConverter<DateTimeOffset>
{
    /// <summary>
    /// Read and convert the JSON to <see cref="DateTimeOffset"/>. A value without a time zone is read as UTC.
    /// </summary>
    /// <param name="reader">The <see cref="Utf8JsonReader"/> to read from.</param>
    /// <param name="typeToConvert">The type to convert.</param>
    /// <param name="options">The <see cref="JsonSerializerOptions"/> being used.</param>
    /// <returns>The value that was converted.</returns>
    public override DateTimeOffset Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        // GetDateTimeOffset would use the local offset for a value without a time zone.
        var dateTime = reader.GetDateTime();
        return dateTime.Kind == DateTimeKind.Unspecified
            ? new DateTimeOffset(dateTime, TimeSpan.Zero)
            : reader.GetDateTimeOffset();
    }

    /// <summary>
    /// Write the value as JSON.
    /// </summary>
    /// <param name="writer">The <see cref="Utf8JsonWriter"/> to write to.</param>
    /// <param name="value">The value to convert.</param>
    /// <param name="options">The <see cref="JsonSerializerOptions"/> being used.</param>
    public override void Write(Utf8JsonWriter writer, DateTimeOffset value, JsonSerializerOptions options)
    {
        Span<byte> buffer = stackalloc byte[24];
        value.UtcDateTime.TryFormat(buffer, out var written, "yyyy-MM-ddTHH:mm:ss.fffZ", CultureInfo.InvariantCulture);
        writer.WriteStringValue(buffer[..written]);
    }
}
