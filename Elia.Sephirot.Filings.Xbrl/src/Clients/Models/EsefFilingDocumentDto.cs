using System.Text.Json.Serialization;

namespace Elia.Sephirot.Filings.Xbrl.Clients.Models;

/// <summary>
/// JSON:API document envelope for a single filing resource.
/// Returned by <c>GET /api/filings/{id}</c>.
/// </summary>
public class EsefFilingDocumentDto
{
	[JsonPropertyName("data")]
	public EsefFilingResourceDto? Data { get; set; }
}
