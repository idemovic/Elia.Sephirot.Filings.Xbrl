using System.Text.Json.Serialization;

namespace Elia.Sephirot.Filings.Xbrl.Clients.Models;

/// <summary>
/// JSON:API document envelope for a paginated collection of filing resources.
/// Returned by <c>GET /api/filings</c> and <c>GET /api/entities/{id}/filings</c>.
/// </summary>
public class EsefFilingListDto
{
	[JsonPropertyName("data")]
	public List<EsefFilingResourceDto> Data { get; set; } = [];

	[JsonPropertyName("links")]
	public JsonApiPageLinksDto? Links { get; set; }

	[JsonPropertyName("meta")]
	public JsonApiMetaDto? Meta { get; set; }
}
