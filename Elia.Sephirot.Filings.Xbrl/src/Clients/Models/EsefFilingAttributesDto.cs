using System.Text.Json.Serialization;

namespace Elia.Sephirot.Filings.Xbrl.Clients.Models;

/// <summary>
/// Attributes block of a JSON:API filing resource as returned by the ESEF registry.
/// </summary>
public class EsefFilingAttributesDto
{
	/// <summary>ISO 3166-1 alpha-2 country code of the OAM that indexed this filing.</summary>
	[JsonPropertyName("country")]
	public string Country { get; set; } = string.Empty;

	/// <summary>When XBRL validation processing completed. Null if not yet processed.</summary>
	[JsonPropertyName("processed")]
	[JsonConverter(typeof(NullableFlexibleDateTimeConverter))]
	public DateTime? Processed { get; set; }

	/// <summary>Globally unique filing ID: {LEI}-{PERIOD_END}-ESEF-{COUNTRY}-{SEQUENCE}.</summary>
	[JsonPropertyName("fxo_id")]
	public string FxoId { get; set; } = string.Empty;

	/// <summary>Number of XBRL validation errors.</summary>
	[JsonPropertyName("error_count")]
	public int ErrorCount { get; set; }

	/// <summary>Number of XBRL validation warnings.</summary>
	[JsonPropertyName("warning_count")]
	public int WarningCount { get; set; }

	/// <summary>When the filing was first indexed by the registry.</summary>
	[JsonPropertyName("date_added")]
	[JsonConverter(typeof(FlexibleDateTimeConverter))]
	public DateTime DateAdded { get; set; }

	/// <summary>Relative URL to the ESEF .zip package.</summary>
	[JsonPropertyName("package_url")]
	public string PackageUrl { get; set; } = string.Empty;

	/// <summary>SHA-256 checksum of the package archive.</summary>
	[JsonPropertyName("sha256")]
	public string? Sha256 { get; set; }

	/// <summary>Relative URL to the interactive iXBRL viewer.</summary>
	[JsonPropertyName("viewer_url")]
	public string? ViewerUrl { get; set; }

	/// <summary>Relative URL to the XBRL JSON data file.</summary>
	[JsonPropertyName("json_url")]
	public string? JsonUrl { get; set; }

	/// <summary>Relative URL to the rendered HTML report.</summary>
	[JsonPropertyName("report_url")]
	public string? ReportUrl { get; set; }

	/// <summary>Number of XBRL inconsistencies detected.</summary>
	[JsonPropertyName("inconsistency_count")]
	public int InconsistencyCount { get; set; }

	/// <summary>Fiscal year-end date as a string in <c>YYYY-MM-DD</c> format, e.g. "2025-12-31".</summary>
	[JsonPropertyName("period_end")]
	public string PeriodEnd { get; set; } = string.Empty;
}
