using Elia.Sephirot.Filings.Xbrl.Extensions;
using Elia.Sephirot.Filings.Xbrl.Helpers;
using LinkDotNet.StringBuilder;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Elia.Sephirot.Filings.Xbrl.Clients;

public abstract class HttpAPIRequestMessage : HttpRequestMessage
{
	#region Constants

	/// Buffer size to use for Url creation
	protected const int DefaultUrlBufferSize = 200;

	/// JSON Media type
	protected readonly static MediaTypeHeaderValue JsonMediaType = new("application/json", Encoding.UTF8.WebName);

	#endregion


	#region Properties

	public HttpAPIClient Client { get; set; }

	#endregion


	#region Constructor

	public HttpAPIRequestMessage(HttpAPIClient client)
	{
		this.Client = client;
	}

	#endregion


	#region URL Build Methods

	/// Builds the internal URL for the request.
	public virtual void Build()
	{
		var urlBuilder = new ValueStringBuilder(stackalloc char[DefaultUrlBufferSize]);
		BuildUrl(ref urlBuilder);
		RequestUri = new Uri(urlBuilder.ToString(), UriKind.Absolute);
	}

	/// Builds the URL for the request message, that uses the client's base url and query parameters
	protected virtual void BuildUrl(ref ValueStringBuilder urlBuilder)
	{
		// get base url
		var baseUrl = Client.GetServiceBaseUrl();
		urlBuilder.Append(baseUrl);

		// build query parameters
		var noQueryParametersEmittedYet = BuildUrlPathAndQuery(ref urlBuilder);

		// add additional query parameters, if present
		var clientQueryParameters = Client.GetQueryParameters();
		if (clientQueryParameters != null)
		{
			AppendQueryParameters(ref urlBuilder, clientQueryParameters, noQueryParametersEmittedYet);
		}
	}

	/// <summary>
	/// Build the path and query part of URL. Override in subclass to actually create the endpoint address and parameters.
	/// </summary>
	/// <param name="urlBuilder"></param>
	/// <returns>Predicated whether no query parameters were emitted. If any were, returns false.</returns>
	protected virtual bool BuildUrlPathAndQuery(ref ValueStringBuilder urlBuilder)
	{
		return true; // no query parameters
	}

	#endregion


	#region Query Parameters Helpers

	private static readonly System.Buffers.SearchValues<char> charactersNeededToBeEscaped = System.Buffers.SearchValues.Create("?&/%=#");

	public static void AppendQueryParameter(ref ValueStringBuilder urlBuilder, string key, string? value, bool noQueryParametersEmittedYet)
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

	public static void AppendQueryParameter(ref ValueStringBuilder urlBuilder, string key, bool value, bool noQueryParametersEmittedYet)
	{
		urlBuilder.Append(noQueryParametersEmittedYet ? '?' : '&');
		urlBuilder.Append(key);
		urlBuilder.Append('=');
		urlBuilder.Append(value);
	}

	public static void AppendQueryParameter<T>(ref ValueStringBuilder urlBuilder, string key, T value, bool noQueryParametersEmittedYet) where T : ISpanFormattable
	{
		urlBuilder.Append(noQueryParametersEmittedYet ? '?' : '&');
		urlBuilder.Append(key);
		urlBuilder.Append('=');
		urlBuilder.Append<T>(value);
	}

	// NOTE: This method should have precedence over the generic method.
	public static void AppendQueryParameter(ref ValueStringBuilder urlBuilder, string key, DateTime value, bool noQueryParametersEmittedYet)
	{
		urlBuilder.Append(noQueryParametersEmittedYet ? '?' : '&');
		urlBuilder.Append(key);
		urlBuilder.Append('=');

		// NOTE: no transformation to UTC is done here with the DateTime value

		// unescaped, string formatted
		//urlBuilder.Append(value, "yyyy-MM-ddTHH:mm:ss");

		// escaped explicit
		urlBuilder.Append(value.Year); // year
		urlBuilder.Append('-');
		AppendZeroPaddedByte(ref urlBuilder, unchecked((byte)value.Month), 2); // month
		urlBuilder.Append('-');
		AppendZeroPaddedByte(ref urlBuilder, unchecked((byte)value.Day), 2); // day
		urlBuilder.Append('T');
		AppendZeroPaddedByte(ref urlBuilder, unchecked((byte)value.Hour), 2); // hour
		urlBuilder.Append("%3A"); // escaped ':'
		AppendZeroPaddedByte(ref urlBuilder, unchecked((byte)value.Minute), 2); // minute
		urlBuilder.Append("%3A"); // escaped ':'
		AppendZeroPaddedByte(ref urlBuilder, unchecked((byte)value.Second), 2); // second
	}

	public static void AppendQueryParameters(ref ValueStringBuilder urlBuilder, IList<KeyValuePair<string, object>> queryParameters, bool noQueryParametersEmittedYet)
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

	public static void AppendZeroPaddedByte(ref ValueStringBuilder urlBuilder, byte value, int digits)
	{
		int prefixDigits = digits;
		if (value < 10) prefixDigits -= 1;
		else if (value < 100) prefixDigits -= 2;
		else prefixDigits -= 3;

		for (var i = 0; i < prefixDigits; i++) urlBuilder.Append('0');
		urlBuilder.Append(value);
	}

	#endregion


	#region Content Helpers

	/// Create request JSON body as a simple element list
	protected void SetSequenceAsJsonContent<T>(IEnumerable<T>? sequence, bool doEnquoteElementsInSequence = false) where T : ISpanFormattable
	{
		if (sequence == null) return;
		if (sequence is IList<T> sequenceList)
		{
			SetSequenceAsJsonContent<T>(sequenceList, doEnquoteElementsInSequence);
			return;
		}

		var urlBuilder = new ValueStringBuilder(stackalloc char[DefaultUrlBufferSize]);

		var estimatedJsonLength = 12;
		foreach (var element in sequence) estimatedJsonLength += 5 + ((doEnquoteElementsInSequence) ? 3 : 1);
		urlBuilder.EnsureCapacity(estimatedJsonLength);

		urlBuilder.Append('[');
		bool isFirst = true;
		foreach (var element in sequence)
		{
			if (!isFirst) urlBuilder.Append(',');
			if (doEnquoteElementsInSequence) urlBuilder.Append('"');
			urlBuilder.Append(element);
			if (doEnquoteElementsInSequence) urlBuilder.Append('"');
			isFirst = false;
		}
		urlBuilder.Append(']');

		Content = new StringContent(urlBuilder.ToString(), Encoding.UTF8, JsonMediaType);
	}

	protected void SetSequenceAsJsonContent<T>(IList<T>? sequence, bool doEnquoteElementsInSequence = false) where T : ISpanFormattable
	{
		if (sequence == null) return;
		var sequenceCount = sequence.Count;

		var urlBuilder = new ValueStringBuilder(stackalloc char[DefaultUrlBufferSize]);

		var estimatedJsonLength = 12;
		estimatedJsonLength += (5 * sequenceCount) + ((doEnquoteElementsInSequence) ? 3 : 1);
		urlBuilder.EnsureCapacity(estimatedJsonLength);

		urlBuilder.Append('[');
		bool isFirst = true;
		for (var i = 0; i < sequenceCount; i++)
		{
			var element = sequence[i];
			if (!isFirst) urlBuilder.Append(',');
			if (doEnquoteElementsInSequence) urlBuilder.Append('"');
			urlBuilder.Append(element);
			if (doEnquoteElementsInSequence) urlBuilder.Append('"');
			isFirst = false;
		}
		urlBuilder.Append(']');

		Content = new StringContent(urlBuilder.ToString(), Encoding.UTF8, JsonMediaType);
	}

	/// Create request JSON body as a simple string list
	protected void SetSequenceAsJsonContent(IEnumerable<string> sequence)
	{
		if (sequence == null) return;
		if (sequence is IList<string> sequenceList)
		{
			SetSequenceAsJsonContent(sequenceList);
			return;
		}

		var urlBuilder = new ValueStringBuilder(stackalloc char[DefaultUrlBufferSize]);

		var estimatedJsonLength = 12;
		foreach (var element in sequence) estimatedJsonLength += element.Length + 3;
		urlBuilder.EnsureCapacity(estimatedJsonLength);

		urlBuilder.Append('[');
		bool isFirst = true;
		foreach (var element in sequence)
		{
			if (!isFirst) urlBuilder.Append(',');
			urlBuilder.Append('"');
			urlBuilder.Append(element);
			urlBuilder.Append('"');
			isFirst = false;
		}
		urlBuilder.Append(']');

		Content = new StringContent(urlBuilder.ToString(), Encoding.UTF8, JsonMediaType);
	}


	/// Create request JSON body as a simple string list
	protected void SetSequenceAsJsonContent(IList<string> sequence)
	{
		if (sequence == null) return;
		var sequenceCount = sequence.Count;

		var urlBuilder = new ValueStringBuilder(stackalloc char[DefaultUrlBufferSize]);

		var estimatedJsonLength = 12;
		for (var i = 0; i < sequenceCount; i++) estimatedJsonLength += sequence[i].Length + 3;
		urlBuilder.EnsureCapacity(estimatedJsonLength);


		urlBuilder.Append('[');
		bool isFirst = true;
		for (var i = 0; i < sequenceCount; i++)
		{
			var element = sequence[i];
			if (!isFirst) urlBuilder.Append(',');
			urlBuilder.Append('"');
			urlBuilder.Append(element);
			urlBuilder.Append('"');
			isFirst = false;
		}
		urlBuilder.Append(']');

		Content = new StringContent(urlBuilder.ToString(), Encoding.UTF8, JsonMediaType);
	}

	/// Create request JSON body by serializing contentValue
	protected void SetAsJsonContent<T>(T contentValue)
	{
		// variant 1: using string
		//var jsonContentValue = JsonSerializer.Serialize(contentValue, JsonHelpers.SharedDefaultOptions);
		//Content = new StringContent(jsonContentValue, Encoding.UTF8, JsonMediaType);

		// variant 2: using stream
		var utf8JsonStream = new MemoryStream(DefaultUrlBufferSize);
		JsonSerializer.Serialize(utf8JsonStream, contentValue, JsonHelpers.SharedDefaultOptions);
		utf8JsonStream.Position = 0;
		Content = new StreamContent(utf8JsonStream);
		Content.Headers.ContentType = JsonMediaType;
	}

	#endregion


	#region Resilience

	public virtual bool? IsRetryable()
	{
		return null;
	}

	#endregion


	#region Clone

	/// <summary>
	/// Creates a clone of the current request message. The clone mechanism is due to .NET HttpClient doesn't allow resending the same message.
	/// The clone mechanism is used in the resilience retry logic. Needs to reimplemented in each subclass in the pattern `return new T(params).CopyCloneFrom(this)`.
	/// </summary>
	public abstract HttpAPIRequestMessage Clone(); //new HttpAPIRequestMessage().CopyCloneFrom(this);

	/// <summary>
	/// Copies properties from the sourceMessage for newly request message that is cloned.
	/// Needs to reimplemented in every subclass, where new fields or properties are used,
	/// that are not part of the constructor in Clone() method.
	/// </summary>
	/// <returns>Returns the current cloned instance.</returns>
	protected virtual HttpAPIRequestMessage CopyCloneFrom(HttpAPIRequestMessage sourceMessage)
	{
		this.Method = sourceMessage.Method;
		this.RequestUri = sourceMessage.RequestUri;
		this.Content = sourceMessage.Content;
		this.Version = sourceMessage.Version;
		sourceMessage.Options.ForEach(o => this.Options.TryAdd(o.Key, o.Value));
		sourceMessage.Headers.ForEach(h => this.Headers.TryAddWithoutValidation(h.Key, h.Value));

		//this.Client = sourceMessage.Client; // copied in the constructor by Clone()

		return this;
	}

	#endregion
}
