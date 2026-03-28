using System.Text.Json.Serialization;

namespace Elia.Sephirot.Filings.Xbrl.Clients.Models;

/// <summary>JSON:API links object for a single resource.</summary>
public class JsonApiLinksDto
{
	[JsonPropertyName("self")]
	public string? Self { get; set; }

	[JsonPropertyName("related")]
	public string? Related { get; set; }
}
