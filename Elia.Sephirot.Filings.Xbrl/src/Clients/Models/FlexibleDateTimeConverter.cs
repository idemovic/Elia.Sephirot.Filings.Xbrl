using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Elia.Sephirot.Filings.Xbrl.Clients.Models;

/// <summary>
/// Parses date/time strings in the formats returned by the ESEF registry:
/// <c>"2021-12-31"</c>, <c>"2022-03-22 00:00:00"</c>, <c>"2026-03-18 15:20:13.431812"</c>.
/// The default <see cref="System.Text.Json"/> converter rejects the space separator (expects ISO 8601 <c>T</c>).
/// </summary>
public sealed class FlexibleDateTimeConverter : JsonConverter<DateTime>
{
	internal static readonly string[] Formats =
	[
		"yyyy-MM-dd",
		"yyyy-MM-dd HH:mm:ss",
		"yyyy-MM-dd HH:mm:ss.f",
		"yyyy-MM-dd HH:mm:ss.ff",
		"yyyy-MM-dd HH:mm:ss.fff",
		"yyyy-MM-dd HH:mm:ss.ffff",
		"yyyy-MM-dd HH:mm:ss.fffff",
		"yyyy-MM-dd HH:mm:ss.ffffff",
		"yyyy-MM-ddTHH:mm:ss",
		"yyyy-MM-ddTHH:mm:ss.fffffff",
	];

	public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		var raw = reader.GetString()
			?? throw new JsonException("Expected a date string, got null.");

		if (DateTime.TryParseExact(raw, Formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
			return result;

		throw new JsonException($"Unable to parse date: \"{raw}\"");
	}

	public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
		=> writer.WriteStringValue(value.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
}

/// <summary>
/// Nullable variant of <see cref="FlexibleDateTimeConverter"/>.
/// Returns <c>null</c> for JSON <c>null</c> or empty strings.
/// </summary>
public sealed class NullableFlexibleDateTimeConverter : JsonConverter<DateTime?>
{
	public override DateTime? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		if (reader.TokenType == JsonTokenType.Null)
			return null;

		var raw = reader.GetString();
		if (string.IsNullOrWhiteSpace(raw))
			return null;

		// Rewind is not possible on Utf8JsonReader, so parse directly
		if (DateTime.TryParseExact(raw, FlexibleDateTimeConverter.Formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
			return result;

		throw new JsonException($"Unable to parse date: \"{raw}\"");
	}

	public override void Write(Utf8JsonWriter writer, DateTime? value, JsonSerializerOptions options)
	{
		if (value == null)
			writer.WriteNullValue();
		else
			writer.WriteStringValue(value.Value.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
	}
}
