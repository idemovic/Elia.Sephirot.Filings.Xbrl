namespace Elia.Sephirot.Filings.Xbrl.Domain;

/// <summary>
/// An ESEF (iXBRL) annual report filing indexed by the ESEF registry.
/// <para>
/// The <c>fxo_id</c> encodes provenance: <c>{LEI}-{PERIOD_END}-ESEF-{COUNTRY}-{SEQUENCE}</c>,
/// e.g. <c>D1HEB8VEU6D9M8ZUXG17-2025-12-31-ESEF-AT-0</c>.
/// </para>
/// </summary>
public record class EsefFiling
{
	/// <summary>Numeric API ID assigned by the ESEF registry, e.g. "23911".</summary>
	public string Id { get; init; }

	/// <summary>Globally unique filing identifier: {LEI}-{PERIOD_END}-ESEF-{COUNTRY}-{SEQUENCE}.</summary>
	public string FxoId { get; init; }

	/// <summary>Numeric API ID of the related <see cref="EsefEntity"/>, e.g. "148".</summary>
	public string EntityId { get; init; }

	/// <summary>ISO 3166-1 alpha-2 country code of the OAM repository, e.g. "AT".</summary>
	public string Country { get; init; }

	/// <summary>Fiscal year-end (reporting period end date).</summary>
	public DateOnly PeriodEnd { get; init; }

	/// <summary>When XBRL validation processing completed. Null if not yet processed.</summary>
	public DateTime? Processed { get; init; }

	/// <summary>When the filing was first indexed by the registry.</summary>
	public DateTime DateAdded { get; init; }

	/// <summary>Relative URL to the ESEF .zip package containing the iXBRL report.</summary>
	public string PackageUrl { get; init; }

	/// <summary>SHA-256 checksum of the package archive for integrity verification.</summary>
	public string? Sha256 { get; init; }

	/// <summary>Relative URL to the interactive iXBRL viewer.</summary>
	public string? ViewerUrl { get; init; }

	/// <summary>Relative URL to the XBRL JSON data file.</summary>
	public string? JsonUrl { get; init; }

	/// <summary>Relative URL to the rendered HTML report.</summary>
	public string? ReportUrl { get; init; }

	/// <summary>Number of XBRL validation errors detected.</summary>
	public int ErrorCount { get; init; }

	/// <summary>Number of XBRL validation warnings detected.</summary>
	public int WarningCount { get; init; }

	/// <summary>Number of XBRL inconsistencies detected.</summary>
	public int InconsistencyCount { get; init; }

	/// <summary>
	/// Creates a new ESEF filing with the required core fields.
	/// Optional metadata (Sha256, ViewerUrl, JsonUrl, ReportUrl, Processed, counts) can be set via <c>with</c> expressions.
	/// </summary>
	public EsefFiling(string id, string fxoId, string entityId, string country,
		DateOnly periodEnd, DateTime dateAdded, string packageUrl)
	{
		ArgumentNullException.ThrowIfNull(id);
		ArgumentNullException.ThrowIfNull(fxoId);
		ArgumentNullException.ThrowIfNull(entityId);
		ArgumentNullException.ThrowIfNull(country);
		ArgumentNullException.ThrowIfNull(packageUrl);
		Id = id;
		FxoId = fxoId;
		EntityId = entityId;
		Country = country;
		PeriodEnd = periodEnd;
		DateAdded = dateAdded;
		PackageUrl = packageUrl;
	}
}
