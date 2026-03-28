using System.Text.Json.Serialization;

namespace Elia.Sephirot.Filings.Xbrl.Clients.Models;

/// <summary>
/// JSON:API document envelope for a paginated collection of entity resources.
/// Returned by <c>GET /api/entities</c>.
/// </summary>
public class EsefEntityListDto
{
	[JsonPropertyName("data")]
	public List<EsefEntityResourceDto> Data { get; set; } = [];

	[JsonPropertyName("links")]
	public JsonApiPageLinksDto? Links { get; set; }

	[JsonPropertyName("meta")]
	public JsonApiMetaDto? Meta { get; set; }
}
