using System.Text.Json.Serialization;
using System.Text.Json;

namespace Elia.Sephirot.Filings.Xbrl.Helpers;

public static class JsonHelpers
{
	#region Members

	private static readonly JsonSerializerOptions _sharedDefaultOptions = new()
	{
		ReferenceHandler = ReferenceHandler.IgnoreCycles, // prevent cycles
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
		DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
		Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
	};

	#endregion


	#region Properties

	public static JsonSerializerOptions SharedDefaultOptions => _sharedDefaultOptions;

	#endregion


	#region Serialize & Deserialize

	public static string Serialize<T>(T value)
	{
		return JsonSerializer.Serialize(value, SharedDefaultOptions);
	}

	public static T? Deserialize<T>(string json)
	{
		return JsonSerializer.Deserialize<T>(json, SharedDefaultOptions);
	}


	public static JsonSerializerOptions CreateDefaultOptions(Action<JsonSerializerOptions>? configure = null)
	{
		if (configure == null) return SharedDefaultOptions;

		var options = new JsonSerializerOptions
		{
			ReferenceHandler = ReferenceHandler.IgnoreCycles,
			PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
			DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
		};

		configure.Invoke(options);
		return options;
	}

	public static void SetDefaultOptions(JsonSerializerOptions options)
	{
		options.ReferenceHandler = ReferenceHandler.IgnoreCycles;
		options.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
		options.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;

		// Avoid duplicate converters
		if (!options.Converters.Any(c => c is JsonStringEnumConverter))
		{
			options.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
		}
	}



	#endregion
}
