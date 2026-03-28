using LinkDotNet.StringBuilder;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;

namespace Elia.Sephirot.Filings.Xbrl.Clients;

/// <summary>
/// An opinionated abstraction for an HTTP API client, emphasizing minimal memory allocation.
/// Handles URL construction using ValueStringBuilder and offers various validation helper methods.
/// NOTE: The URL should be constructed as full url and provided as an absolute to the URI class.
/// </summary>
public abstract class HttpAPIClient : IDisposable
{
	#region Constants

	/// Buffer size to use for Url creation
	protected const int DefaultUrlBufferSize = 200;

	/// JSON Media type
	protected readonly static MediaTypeHeaderValue JsonMediaType = new("application/json", Encoding.UTF8.WebName);

	#endregion


	#region Members

	/// JSON Serializer Options
	protected JsonSerializerOptions jsonSerializerOptions;

	/// HttpClient
	protected HttpClient client;

	#endregion


	#region Constructors

	public HttpAPIClient(IHttpClientFactory httpClientFactory, JsonSerializerOptions jsonSerializerOptionsTransient, string? clientName = null)
		: this(httpClientFactory.CreateClient(clientName ?? string.Empty), jsonSerializerOptionsTransient)
	{
	}

	public HttpAPIClient(HttpClient httpClient, JsonSerializerOptions jsonSerializerOptionsTransient)
	{
		jsonSerializerOptions = jsonSerializerOptionsTransient;
		client = httpClient;
	}

	#endregion


	#region IDisposable

	public virtual void Dispose()
	{
		if (client != null)
		{
			client.Dispose();
			client = null!;
		}
		GC.SuppressFinalize(this);
	}

	#endregion


	#region Public Methods

	public virtual Task<HttpResponseMessage> SendMessage(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		return client.SendAsync(request, cancellationToken);
	}

	/// <summary>
	/// Gets the service base url. The returned value is without the trailing slash.
	/// </summary>
	public abstract string GetServiceBaseUrl();

	/// <summary>
	/// Returns a list of static query parameter of the client.
	/// </summary>
	public virtual IList<KeyValuePair<string, object>>? GetQueryParameters() { return null; }

	#endregion


	#region Internal Response Handling

	internal static Encoding? GetEncoding(HttpContent content)
	{
		Encoding? encoding = null;

		if (content.Headers.ContentType?.CharSet is string charset)
		{
			try
			{
				// Remove at most a single set of quotes.
				if (charset.Length > 2 && charset[0] == '\"' && charset[^1] == '\"')
				{
					encoding = Encoding.GetEncoding(charset[1..^1]);
				}
				else
				{
					encoding = Encoding.GetEncoding(charset);
				}
			}
			catch (ArgumentException e)
			{
				throw new InvalidOperationException("Invalid charset", e);
			}
		}
		return encoding;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	protected Task<T?> DeserializeContentDataJson<T>(HttpContent content, CancellationToken cancellationToken)
	{
		// catch exceptions?
		return content.ReadFromJsonAsync<T>(jsonSerializerOptions, cancellationToken);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	protected static Task<string> DeserializeContentDataString(HttpContent content, CancellationToken cancellationToken)
	{
		// catch exceptions?
		return content.ReadAsStringAsync(cancellationToken);
	}

	protected static async Task<Stream> GetContentDataUtf8JsonStream(HttpContent content, CancellationToken cancellationToken)
	{
		var contentStream = await content.ReadAsStreamAsync(cancellationToken);
		Stream? transcodingStream = null;

		// Check if the content encoding is not UTF-8 and needs transcoding
		if (GetEncoding(content) is Encoding sourceEncoding && sourceEncoding != Encoding.UTF8)
		{
			transcodingStream = Encoding.CreateTranscodingStream(contentStream, innerStreamEncoding: sourceEncoding, outerStreamEncoding: Encoding.UTF8);
		}

		var utf8JsonStream = transcodingStream ?? contentStream;
		return utf8JsonStream;
	}

	protected static async Task<byte[]?> GetContentDataJson(HttpContent content, CancellationToken cancellationToken)
	{
		var utf8JsonStream = await GetContentDataUtf8JsonStream(content, cancellationToken);

		// Read the entire stream into a byte array
		using var memoryStream = new MemoryStream();
		await utf8JsonStream.CopyToAsync(memoryStream, cancellationToken);
		return memoryStream.ToArray();
	}

	/// <summary>
	/// Validates and extracts the response data from an HTTP response.
	/// Ensures the response has a successful status code and deserializes the content accordingly.
	/// If allowEmptyResponse is true, handles 204 No Content by returning a default value.
	/// Throws an exception if the response is unsuccessful or data is null (unless empty responses are allowed).
	/// </summary>
	protected async Task<T> ValidatedSuccessfulResponseData<T>(HttpResponseMessage response, bool allowEmptyResponse = false, CancellationToken cancellationToken = default)
	{
		// status code based default return values
		if (allowEmptyResponse)
		{
			if (ValidatedSuccessfulResponseData_IsEmptyResponse(response)) return default!;
		}

		if (!response.IsSuccessStatusCode)
		{
			throw new HttpRequestException($"API call failed: {response.StatusCode}", null, response.StatusCode);
		}

        T? data;
		if (typeof(T) == typeof(string))
		{
			data = (T)(object)await DeserializeContentDataString(response.Content, cancellationToken);
		}
		else
		{
			data = await DeserializeContentDataJson<T>(response.Content, cancellationToken);
		}

		if (data == null)
		{
			if (allowEmptyResponse) return default!;
			throw new HttpRequestException("Data is null", null, response.StatusCode);
		}

		return data;
	}

	/// <summary>
	/// Validates and extracts the response data from an HTTP response exactly like ValidatedSuccessfulResponseData,
	/// but preserves the exact raw JSON string body in an ApiResponseDto wrapper to prevent serialization drift.
	/// </summary>
	protected async Task<ApiResponseDto<T>> ValidatedSuccessfulResponseWithRawData<T>(HttpResponseMessage response, bool allowEmptyResponse = false, CancellationToken cancellationToken = default)
	{
		if (allowEmptyResponse && ValidatedSuccessfulResponseData_IsEmptyResponse(response))
			return default!;

		if (!response.IsSuccessStatusCode)
		{
			throw new HttpRequestException($"API call failed: {response.StatusCode}", null, response.StatusCode);
		}

		string rawJson = await DeserializeContentDataString(response.Content, cancellationToken);

		T? data;
		if (typeof(T) == typeof(string))
		{
			data = (T)(object)rawJson;
		}
		else
		{
			data = JsonSerializer.Deserialize<T>(rawJson, jsonSerializerOptions);
		}

		if (data == null)
		{
			if (allowEmptyResponse) return default!;
			throw new HttpRequestException("Data is null", null, response.StatusCode);
		}

		return new ApiResponseDto<T>(data, rawJson);
	}

	protected virtual bool ValidatedSuccessfulResponseData_IsEmptyResponse(HttpResponseMessage response)
	{
		var statusCode = response.StatusCode;
		//if (statusCode == System.Net.HttpStatusCode.NotFound) return true; // Currently there is no 404 in the API as valid result
		if (statusCode == System.Net.HttpStatusCode.NoContent) return true;
		//if (statusCode == System.Net.HttpStatusCode.NotModified) return true; // Handled as special case
		return false;
	}

	/// <summary>
	/// Throws an exception if not a success status code is returned. Return true if status code was OK / 200, otherwise false.
	/// </summary>
	/// <param name="response"></param>
	/// <returns></returns>
	/// <exception cref="HttpRequestException"></exception>
	protected static bool ValidatedSuccessfulResponse(HttpResponseMessage response)
	{
		if (!response.IsSuccessStatusCode)
		{
			throw new HttpRequestException($"API call failed: {response.StatusCode}", null, response.StatusCode);
		}
		if (response.StatusCode == System.Net.HttpStatusCode.OK) return true;
		return false;
	}

	#endregion


	#region Query Parameters Helpers

	private static readonly System.Buffers.SearchValues<char> charactersNeededToBeEscaped = System.Buffers.SearchValues.Create("?&/%=#");

	protected static void AppendQueryParameter(ref ValueStringBuilder urlBuilder, string key, string? value, bool noQueryParametersEmittedYet)
	{
		urlBuilder.Append(noQueryParametersEmittedYet ? '?' : '&');
		urlBuilder.Append(key);
		urlBuilder.Append('=');
		if (value != null)
		{
			bool needsEscaping = (value.AsSpan().IndexOfAny(charactersNeededToBeEscaped) >= 0);
			if (needsEscaping) value = Uri.EscapeDataString(value);
			urlBuilder.Append(value);
		}
	}
	protected static void AppendQueryParameter(ref ValueStringBuilder urlBuilder, string key, bool value, bool noQueryParametersEmittedYet)
	{
		urlBuilder.Append(noQueryParametersEmittedYet ? '?' : '&');
		urlBuilder.Append(key);
		urlBuilder.Append('=');
		urlBuilder.Append(value);
	}

	protected static void AppendQueryParameter<T>(ref ValueStringBuilder urlBuilder, string key, T value, bool noQueryParametersEmittedYet) where T : ISpanFormattable
	{
		urlBuilder.Append(noQueryParametersEmittedYet ? '?' : '&');
		urlBuilder.Append(key);
		urlBuilder.Append('=');
		urlBuilder.Append<T>(value);
	}

	protected static void AppendQueryParameters(ref ValueStringBuilder urlBuilder, IList<KeyValuePair<string, object>> queryParameters, bool noQueryParametersEmittedYet)
	{
		for (var i = 0; i < queryParameters.Count; i++)
		{
			var queryParameter = queryParameters[i];

			urlBuilder.Append(noQueryParametersEmittedYet ? '?' : '&');
			urlBuilder.Append(queryParameter.Key);
			urlBuilder.Append('=');

			var value = queryParameter.Value.ToString();
			if (value != null)
			{
				bool needsEscaping = (value.AsSpan().IndexOfAny(charactersNeededToBeEscaped) >= 0);
				if (needsEscaping) value = Uri.EscapeDataString(value);
				urlBuilder.Append(value);
			}

			noQueryParametersEmittedYet = false;
		}
	}

	#endregion


	#region Helpers

	protected static IEnumerable<int> CountIterator(int count)
	{
		for (int value = 0; value < count; value = unchecked(value + 1))
		{
			yield return value;
		}
	}

	#endregion
}
