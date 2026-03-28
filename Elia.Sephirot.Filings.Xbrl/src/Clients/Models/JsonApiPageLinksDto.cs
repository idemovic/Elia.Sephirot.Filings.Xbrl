using System.Text.Json.Serialization;

namespace Elia.Sephirot.Filings.Xbrl.Clients.Models;

/// <summary>JSON:API pagination links returned on collection responses.</summary>
public class JsonApiPageLinksDto
{
	[JsonPropertyName("self")]
	public string? Self { get; set; }

	[JsonPropertyName("first")]
	public string? First { get; set; }

	[JsonPropertyName("prev")]
	public string? Prev { get; set; }

	[JsonPropertyName("next")]
	public string? Next { get; set; }

	[JsonPropertyName("last")]
	public string? Last { get; set; }
}
