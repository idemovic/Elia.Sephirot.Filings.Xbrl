using System.Text.Json.Serialization;

namespace Elia.Sephirot.Filings.Xbrl.Clients.Models;

/// <summary>
/// Attributes block of a JSON:API entity resource as returned by the ESEF registry.
/// </summary>
public class EsefEntityAttributesDto
{
	/// <summary>Legal name of the reporting entity.</summary>
	[JsonPropertyName("name")]
	public string Name { get; set; } = string.Empty;

	/// <summary>
	/// 20-character LEI (Legal Entity Identifier, ISO 17442).
	/// Also used as the entity URL slug in the API.
	/// </summary>
	[JsonPropertyName("identifier")]
	public string Identifier { get; set; } = string.Empty;
}
