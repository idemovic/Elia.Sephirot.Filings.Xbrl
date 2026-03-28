using System.Text.Json.Serialization;

namespace Elia.Sephirot.Filings.Xbrl.Clients.Models;

/// <summary>
/// A single ESEF entity resource object as returned by the JSON:API.
/// Combines the resource identifier, attributes, relationships, and self-link.
/// </summary>
public class EsefEntityResourceDto
{
	[JsonPropertyName("type")]
	public string Type { get; set; } = string.Empty;

	[JsonPropertyName("id")]
	public string Id { get; set; } = string.Empty;

	[JsonPropertyName("attributes")]
	public EsefEntityAttributesDto? Attributes { get; set; }

	[JsonPropertyName("relationships")]
	public EsefEntityRelationshipsDto? Relationships { get; set; }

	[JsonPropertyName("links")]
	public JsonApiLinksDto? Links { get; set; }
}
