using Elia.Sephirot.Filings.Xbrl.Clients.Models;

namespace Elia.Sephirot.Filings.Xbrl.Clients;

/// <summary>
/// Read-only access to the ESEF Registry API (JSON:API 1.0, https://filings.xbrl.org).
/// </summary>
public interface IEsefApiClient
{
	#region Filings

	/// <summary>
	/// List filings, optionally filtered by country.
	/// Maps to <c>GET /api/filings</c>.
	/// To filter by entity, use <see cref="GetEntityFilingsAsync"/> instead.
	/// </summary>
	/// <param name="country">ISO 3166-1 alpha-2 country code filter, e.g. "AT".</param>
	/// <param name="toDateAdded">When specified, only filings with <see cref="Models.EsefFilingAttributesDto.DateAdded"/> equal to or later than this value are returned. Pagination links are nulled and meta count reflects the filtered total.</param>
	/// <param name="page">1-based page number. Null returns page 1.</param>
	/// <param name="pageSize">Number of results per page. Default: 100.</param>
	/// <param name="cancellationToken"></param>
	Task<EsefFilingListDto> GetFilingsAsync(
		string? country = null,
		DateTime? toDateAdded = null,
		int? page = null,
		int pageSize = 100,
		CancellationToken cancellationToken = default);

	/// <summary>
	/// Get a single filing by its numeric API ID.
	/// Maps to <c>GET /api/filings/{id}</c>.
	/// </summary>
	Task<EsefFilingDocumentDto> GetFilingAsync(string filingId, CancellationToken cancellationToken = default);

	#endregion


	#region Entities

	/// <summary>
	/// List reporting entities, optionally filtered by name.
	/// Maps to <c>GET /api/entities</c>.
	/// </summary>
	/// <param name="search">Partial name filter.</param>
	/// <param name="page">1-based page number. Null returns page 1.</param>
	/// <param name="pageSize">Number of results per page. Default: 100.</param>
	/// <param name="cancellationToken"></param>
	Task<EsefEntityListDto> GetEntitiesAsync(
		string? search = null,
		int? page = null,
		int pageSize = 100,
		CancellationToken cancellationToken = default);

	/// <summary>
	/// Get a single entity by its numeric API ID or LEI identifier.
	/// Maps to <c>GET /api/entities/{id}</c>.
	/// </summary>
	Task<EsefEntityDocumentDto> GetEntityAsync(string entityId, CancellationToken cancellationToken = default);

	/// <summary>
	/// List filings submitted by a specific entity.
	/// Maps to <c>GET /api/entities/{id}/filings</c>.
	/// </summary>
	/// <param name="entityId">Numeric API ID or LEI of the entity.</param>
	/// <param name="page">1-based page number. Null returns page 1.</param>
	/// <param name="pageSize">Number of results per page. Default: 100.</param>
	/// <param name="cancellationToken"></param>
	Task<EsefFilingListDto> GetEntityFilingsAsync(
		string entityId,
		int? page = null,
		int pageSize = 100,
		CancellationToken cancellationToken = default);

	#endregion


	#region Downloads

	/// <summary>
	/// Downloads a raw filing asset (package, JSON, or report) as a readable stream.
	/// The <paramref name="relativeUrl"/> is a path returned in filing attributes
	/// (e.g. <see cref="Models.EsefFilingAttributesDto.PackageUrl"/>).
	/// The caller is responsible for disposing the returned stream.
	/// </summary>
	Task<Stream> DownloadAssetStreamAsync(string relativeUrl, CancellationToken cancellationToken = default);

	#endregion
}
