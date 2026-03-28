using System.Text.Json.Serialization;

namespace Elia.Sephirot.Filings.Xbrl.Clients.Models;

/// <summary>Relationships block of a JSON:API filing resource.</summary>
public class EsefFilingRelationshipsDto
{
	/// <summary>The reporting entity that submitted this filing.</summary>
	[JsonPropertyName("entity")]
	public JsonApiRelationshipDto? Entity { get; set; }

	/// <summary>Link to the validation messages produced during XBRL processing.</summary>
	[JsonPropertyName("validation_messages")]
	public JsonApiRelationshipDto? ValidationMessages { get; set; }
}
