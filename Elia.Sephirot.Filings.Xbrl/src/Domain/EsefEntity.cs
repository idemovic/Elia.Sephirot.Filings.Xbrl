namespace Elia.Sephirot.Filings.Xbrl.Domain;

/// <summary>
/// A reporting entity registered in the ESEF filing index.
/// The identifier is a 20-character LEI (Legal Entity Identifier, ISO 17442).
/// </summary>
public record class EsefEntity
{
	/// <summary>Numeric API ID assigned by the ESEF registry, e.g. "1676".</summary>
	public string Id { get; init; }

	/// <summary>Legal name of the reporting entity, e.g. "Telekom Austria Aktiengesellschaft".</summary>
	public string Name { get; init; }

	/// <summary>20-character LEI (ISO 17442), e.g. "529900KCNFQU5OJH7L33". Also used as the entity URL slug.</summary>
	public string Identifier { get; init; }

	/// <summary>
	/// Creates a new ESEF entity.
	/// </summary>
	public EsefEntity(string id, string name, string identifier)
	{
		ArgumentNullException.ThrowIfNull(id);
		ArgumentNullException.ThrowIfNull(name);
		ArgumentNullException.ThrowIfNull(identifier);
		Id = id;
		Name = name;
		Identifier = identifier;
	}
}
