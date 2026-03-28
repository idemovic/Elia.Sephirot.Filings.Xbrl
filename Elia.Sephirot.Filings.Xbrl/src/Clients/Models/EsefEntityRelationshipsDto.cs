using System.Text.Json.Serialization;

namespace Elia.Sephirot.Filings.Xbrl.Clients.Models;

/// <summary>Relationships block of a JSON:API entity resource.</summary>
public class EsefEntityRelationshipsDto
{
	/// <summary>Link to the collection of ESEF filings submitted by this entity.</summary>
	[JsonPropertyName("filings")]
	public JsonApiRelationshipDto? Filings { get; set; }
}
