using System.Text.Json.Serialization;

namespace Elia.Sephirot.Filings.Xbrl.Clients.Models;

/// <summary>
/// JSON:API relationship object containing a link to the related resource
/// and an optional resource identifier.
/// </summary>
public class JsonApiRelationshipDto
{
	[JsonPropertyName("links")]
	public JsonApiLinksDto? Links { get; set; }

	[JsonPropertyName("data")]
	public JsonApiResourceRefDto? Data { get; set; }
}

/// <summary>JSON:API resource identifier (type + id) used inside relationship objects.</summary>
public class JsonApiResourceRefDto
{
	[JsonPropertyName("type")]
	public string Type { get; set; } = string.Empty;

	[JsonPropertyName("id")]
	public string Id { get; set; } = string.Empty;
}
