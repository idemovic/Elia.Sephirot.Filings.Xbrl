using System.Text.Json.Serialization;

namespace Elia.Sephirot.Filings.Xbrl.Clients.Models;

/// <summary>JSON:API meta object returned on collection responses.</summary>
public class JsonApiMetaDto
{
	/// <summary>Total number of resources matching the query.</summary>
	[JsonPropertyName("count")]
	public int Count { get; set; }
}
