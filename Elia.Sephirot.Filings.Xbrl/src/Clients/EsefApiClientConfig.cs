namespace Elia.Sephirot.Filings.Xbrl.Clients;

/// <summary>
/// Configuration for the ESEF Registry API client.
/// </summary>
public class EsefApiClientConfig
{
	/// <summary>
	/// Base URL of the ESEF registry, without a trailing slash.
	/// Example: <c>https://filings.xbrl.org</c>
	/// </summary>
	public string ServiceUrl { get; set; } = string.Empty;

	/// <summary>
	/// User-Agent header value sent with every request.
	/// Should identify the client so the API operator can reach out if needed.
	/// </summary>
	public string UserAgent { get; set; } = "Elia-Sephirot-ESEF/1.0";

	/// <summary>
	/// When <c>true</c>, the client retries a request once after receiving HTTP 429 (Too Many Requests),
	/// honoring the <c>Retry-After</c> header (capped at 5 minutes).
	/// When <c>false</c>, a 429 response is returned as-is and will surface as an error.
	/// </summary>
	public bool RetryOnTooManyRequests { get; set; } = true;
}
