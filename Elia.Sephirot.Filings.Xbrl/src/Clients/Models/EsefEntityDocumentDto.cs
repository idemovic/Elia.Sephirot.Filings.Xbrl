using System.Text.Json.Serialization;

namespace Elia.Sephirot.Filings.Xbrl.Clients.Models;

/// <summary>
/// JSON:API document envelope for a single entity resource.
/// Returned by <c>GET /api/entities/{id}</c>.
/// </summary>
public class EsefEntityDocumentDto
{
	[JsonPropertyName("data")]
	public EsefEntityResourceDto? Data { get; set; }
}
