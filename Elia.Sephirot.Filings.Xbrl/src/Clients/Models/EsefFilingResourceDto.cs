using System.Text.Json.Serialization;

namespace Elia.Sephirot.Filings.Xbrl.Clients.Models;

/// <summary>
/// A single ESEF filing resource object as returned by the JSON:API.
/// Combines the resource identifier, attributes, relationships, and self-link.
/// </summary>
public class EsefFilingResourceDto
{
	[JsonPropertyName("type")]
	public string Type { get; set; } = string.Empty;

	[JsonPropertyName("id")]
	public string Id { get; set; } = string.Empty;

	[JsonPropertyName("attributes")]
	public EsefFilingAttributesDto? Attributes { get; set; }

	[JsonPropertyName("relationships")]
	public EsefFilingRelationshipsDto? Relationships { get; set; }

	[JsonPropertyName("links")]
	public JsonApiLinksDto? Links { get; set; }
}
