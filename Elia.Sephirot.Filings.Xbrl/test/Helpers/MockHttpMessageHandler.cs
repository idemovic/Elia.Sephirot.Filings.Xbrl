using System.Net;
using System.Text;

namespace Elia.Sephirot.Filings.Xbrl.Tests.Helpers;

/// <summary>
/// A test <see cref="HttpMessageHandler"/> that returns canned JSON responses based on the request URL path.
/// </summary>
public class MockHttpMessageHandler : HttpMessageHandler
{
	private const string AssetContent = "MOCK_ASSET_BYTES";

	protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		var path = request.RequestUri!.AbsolutePath;

		// Single entity
		if (path.StartsWith("/api/entities/") && !path.Contains("/filings"))
		{
			return RespondWithFile("Data/EntityDocument.json");
		}

		// Entity filings
		if (path.StartsWith("/api/entities/") && path.EndsWith("/filings"))
		{
			return RespondWithFile("Data/FilingList.json");
		}

		// Entity list
		if (path == "/api/entities")
		{
			return RespondWithFile("Data/EntityList.json");
		}

		// Single filing
		if (path.StartsWith("/api/filings/"))
		{
			return RespondWithFile("Data/FilingDocument.json");
		}

		// Filing list
		if (path == "/api/filings")
		{
			return RespondWithFile("Data/FilingList.json");
		}

		// Asset download (any other path with a file extension)
		if (path.Contains('.'))
		{
			var response = new HttpResponseMessage(HttpStatusCode.OK)
			{
				Content = new ByteArrayContent(Encoding.UTF8.GetBytes(AssetContent))
			};
			return Task.FromResult(response);
		}

		return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound));
	}

	private static Task<HttpResponseMessage> RespondWithFile(string relativePath)
	{
		var json = File.ReadAllText(relativePath);
		var response = new HttpResponseMessage(HttpStatusCode.OK)
		{
			Content = new StringContent(json, Encoding.UTF8, "application/json")
		};
		return Task.FromResult(response);
	}
}
