using Elia.Sephirot.Filings.Xbrl.Clients.Models;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace Elia.Sephirot.Filings.Xbrl.Clients;

/// <summary>
/// HTTP implementation of <see cref="IEsefApiClient"/> for the ESEF Registry JSON:API.
/// </summary>
public class EsefApiClientHttp : HttpAPIClient, IEsefApiClient
{
	#region Members

	/// <summary>Logical name used when resolving the <see cref="HttpClient"/> from <see cref="IHttpClientFactory"/>.</summary>
	public const string DefaultHttpClientLogicalName = "EsefApiClient";

	/// <summary>Resolved configuration options.</summary>
	protected readonly EsefApiClientConfig options;

	#endregion


	#region Constructors

	/// <summary>
	/// DI constructor — resolves an <see cref="HttpClient"/> from the factory using <see cref="DefaultHttpClientLogicalName"/>.
	/// </summary>
	public EsefApiClientHttp(
		IHttpClientFactory httpClientFactory,
		JsonSerializerOptions jsonSerializerOptionsTransient,
		IOptions<EsefApiClientConfig> options)
		: base(httpClientFactory, jsonSerializerOptionsTransient, DefaultHttpClientLogicalName)
	{
		this.options = options.Value;
		InnerValidateAndSanitizeOptions();
	}

	/// <summary>
	/// Direct constructor for use in tests and sandbox environments.
	/// </summary>
	public EsefApiClientHttp(
		HttpClient httpClient,
		JsonSerializerOptions jsonSerializerOptionsTransient,
		EsefApiClientConfig options)
		: base(httpClient, jsonSerializerOptionsTransient)
	{
		this.options = options;
		InnerValidateAndSanitizeOptions();
	}

	#endregion


	#region Validate Options

	/// <summary>Ensures the ServiceUrl is well-formed (no trailing slash) and applies configured headers.</summary>
	protected virtual void InnerValidateAndSanitizeOptions()
	{
		if (string.IsNullOrWhiteSpace(options.ServiceUrl))
			throw new ArgumentException("ServiceUrl must be configured for EsefApiClient.");

		if (options.ServiceUrl.EndsWith('/'))
			options.ServiceUrl = options.ServiceUrl.TrimEnd('/');

		if (!string.IsNullOrWhiteSpace(options.UserAgent))
			client.DefaultRequestHeaders.UserAgent.ParseAdd(options.UserAgent);
	}

	#endregion


	#region HttpAPIClient

	/// <inheritdoc/>
	public override string GetServiceBaseUrl() => options.ServiceUrl;

	/// <summary>
	/// Sends the request. When <see cref="EsefApiClientConfig.RetryOnTooManyRequests"/> is enabled,
	/// retries once on HTTP 429, honoring the <c>Retry-After</c> header (capped at 5 minutes).
	/// </summary>
	public override async Task<HttpResponseMessage> SendMessage(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		var response = await base.SendMessage(request, cancellationToken);

		if (options.RetryOnTooManyRequests && response.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
		{
			var retryDelay = response.Headers.RetryAfter?.Delta ?? TimeSpan.FromSeconds(60);
			if (retryDelay > TimeSpan.FromMinutes(5)) retryDelay = TimeSpan.FromMinutes(5);

			Console.Error.WriteLine($"[WARN] Rate limited (429). Waiting {retryDelay.TotalSeconds:F0}s before retry...");
			await Task.Delay(retryDelay, cancellationToken);

			if (request is HttpAPIRequestMessage apiRequest)
				return await base.SendMessage(apiRequest.Clone(), cancellationToken);
		}

		return response;
	}

	#endregion


	#region IEsefApiClient — Filings

	/// <inheritdoc/>
	public async Task<EsefFilingListDto> GetFilingsAsync(
		string? country = null,
		DateTime? toDateAdded = null,
		int? page = null,
		int pageSize = 100,
		CancellationToken cancellationToken = default)
	{
		var request = new EsefApiRequestMessage_GetFilings(this, country, page, pageSize);
		request.Build();
		var response = await SendMessage(request, cancellationToken);
		var result = await ValidatedSuccessfulResponseData<EsefFilingListDto>(response, cancellationToken: cancellationToken);

		if (toDateAdded.HasValue)
		{
			result.Data = result.Data
				.Where(f => f.Attributes?.DateAdded >= toDateAdded.Value)
				.ToList();
			result.Links = null;
			result.Meta = new Models.JsonApiMetaDto { Count = result.Data.Count };
		}

		return result;
	}

	/// <inheritdoc/>
	public async Task<EsefFilingDocumentDto> GetFilingAsync(
		string filingId,
		CancellationToken cancellationToken = default)
	{
		ArgumentNullException.ThrowIfNull(filingId);
		var request = new EsefApiRequestMessage_GetFiling(this, filingId);
		request.Build();
		var response = await SendMessage(request, cancellationToken);
		return await ValidatedSuccessfulResponseData<EsefFilingDocumentDto>(response, cancellationToken: cancellationToken);
	}

	#endregion


	#region IEsefApiClient — Entities

	/// <inheritdoc/>
	public async Task<EsefEntityListDto> GetEntitiesAsync(
		string? search = null,
		int? page = null,
		int pageSize = 100,
		CancellationToken cancellationToken = default)
	{
		var request = new EsefApiRequestMessage_GetEntities(this, search, page, pageSize);
		request.Build();
		var response = await SendMessage(request, cancellationToken);
		return await ValidatedSuccessfulResponseData<EsefEntityListDto>(response, cancellationToken: cancellationToken);
	}

	/// <inheritdoc/>
	public async Task<EsefEntityDocumentDto> GetEntityAsync(
		string entityId,
		CancellationToken cancellationToken = default)
	{
		ArgumentNullException.ThrowIfNull(entityId);
		var request = new EsefApiRequestMessage_GetEntity(this, entityId);
		request.Build();
		var response = await SendMessage(request, cancellationToken);
		return await ValidatedSuccessfulResponseData<EsefEntityDocumentDto>(response, cancellationToken: cancellationToken);
	}

	/// <inheritdoc/>
	public async Task<EsefFilingListDto> GetEntityFilingsAsync(
		string entityId,
		int? page = null,
		int pageSize = 100,
		CancellationToken cancellationToken = default)
	{
		ArgumentNullException.ThrowIfNull(entityId);
		var request = new EsefApiRequestMessage_GetEntityFilings(this, entityId, page, pageSize);
		request.Build();
		var response = await SendMessage(request, cancellationToken);
		return await ValidatedSuccessfulResponseData<EsefFilingListDto>(response, cancellationToken: cancellationToken);
	}

	#endregion


	#region IEsefApiClient — Downloads

	/// <inheritdoc/>
	public async Task<Stream> DownloadAssetStreamAsync(string relativeUrl, CancellationToken cancellationToken = default)
	{
		ArgumentNullException.ThrowIfNull(relativeUrl);

		var absoluteUrl = options.ServiceUrl + relativeUrl;
		var request = new HttpRequestMessage(HttpMethod.Get, absoluteUrl);

		var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);

		if (options.RetryOnTooManyRequests && response.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
		{
			var retryDelay = response.Headers.RetryAfter?.Delta ?? TimeSpan.FromSeconds(60);
			if (retryDelay > TimeSpan.FromMinutes(5)) retryDelay = TimeSpan.FromMinutes(5);
			response.Dispose();

			Console.Error.WriteLine($"[WARN] Rate limited (429). Waiting {retryDelay.TotalSeconds:F0}s before retry...");
			await Task.Delay(retryDelay, cancellationToken);

			var retryRequest = new HttpRequestMessage(HttpMethod.Get, absoluteUrl);
			response = await client.SendAsync(retryRequest, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
		}

		if (!response.IsSuccessStatusCode)
		{
			var statusCode = response.StatusCode;
			response.Dispose();
			throw new HttpRequestException($"Asset download failed: {statusCode} for {relativeUrl}", null, statusCode);
		}

		return await response.Content.ReadAsStreamAsync(cancellationToken);
	}

	#endregion
}
