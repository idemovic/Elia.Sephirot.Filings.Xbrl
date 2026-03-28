using AwesomeAssertions;
using Elia.Sephirot.Filings.Xbrl.Clients;
using Elia.Sephirot.Filings.Xbrl.Tests.Helpers;
using System.Text.Json;

namespace Elia.Sephirot.Filings.Xbrl.Tests.Clients;

public class EsefApiClientHttpTests
{
	private const string BaseUrl = "http://localhost:9999";

	private static EsefApiClientHttp CreateClient()
	{
		var handler = new MockHttpMessageHandler();
		var httpClient = new HttpClient(handler);
		var config = new EsefApiClientConfig { ServiceUrl = BaseUrl, RetryOnTooManyRequests = false };
		return new EsefApiClientHttp(httpClient, new JsonSerializerOptions(), config);
	}

	#region Filings

	[Fact]
	public async Task GetFilingsAsync_ReturnsFilingList()
	{
		// Arrange
		using var client = CreateClient();

		// Act
		var result = await client.GetFilingsAsync(cancellationToken: TestContext.Current.CancellationToken);

		// Assert
		result.Should().NotBeNull();
		result.Data.Should().HaveCount(2);
		result.Data[0].Id.Should().Be("24045");
		result.Data[0].Attributes.Should().NotBeNull();
		result.Data[0].Attributes!.Country.Should().Be("LT");
		result.Data[0].Attributes.FxoId.Should().Be("6488569V3J6X16IIEJ40-2025-12-31-ESEF-LT-0");
		result.Meta.Should().NotBeNull();
		result.Meta!.Count.Should().Be(2);
		result.Links.Should().NotBeNull();
	}

	[Fact]
	public async Task GetFilingsAsync_WithToDateAdded_FiltersOlderFilings()
	{
		// Arrange
		using var client = CreateClient();
		var cutoff = new DateTime(2026, 3, 1);

		// Act
		var result = await client.GetFilingsAsync(toDateAdded: cutoff, cancellationToken: TestContext.Current.CancellationToken);

		// Assert — only the 2026-03-18 filing should survive
		result.Should().NotBeNull();
		result.Data.Should().HaveCount(1);
		result.Data[0].Id.Should().Be("24045");
		result.Meta.Should().NotBeNull();
		result.Meta!.Count.Should().Be(1);
		result.Links.Should().BeNull();
	}

	[Fact]
	public async Task GetFilingsAsync_WithToDateAdded_ReturnsAllWhenAllMatch()
	{
		// Arrange
		using var client = CreateClient();
		var cutoff = new DateTime(2025, 1, 1);

		// Act
		var result = await client.GetFilingsAsync(toDateAdded: cutoff, cancellationToken: TestContext.Current.CancellationToken);

		// Assert — both filings are after 2025-01-01
		result.Should().NotBeNull();
		result.Data.Should().HaveCount(2);
		result.Meta.Should().NotBeNull();
		result.Meta!.Count.Should().Be(2);
		result.Links.Should().BeNull();
	}

	[Fact]
	public async Task GetFilingsAsync_WithToDateAdded_ReturnsEmptyWhenNoneMatch()
	{
		// Arrange
		using var client = CreateClient();
		var cutoff = new DateTime(2027, 1, 1);

		// Act
		var result = await client.GetFilingsAsync(toDateAdded: cutoff, cancellationToken: TestContext.Current.CancellationToken);

		// Assert
		result.Should().NotBeNull();
		result.Data.Should().BeEmpty();
		result.Meta.Should().NotBeNull();
		result.Meta!.Count.Should().Be(0);
		result.Links.Should().BeNull();
	}

	[Fact]
	public async Task GetFilingAsync_ReturnsSingleFiling()
	{
		// Arrange
		using var client = CreateClient();

		// Act
		var result = await client.GetFilingAsync("24045", TestContext.Current.CancellationToken);

		// Assert
		result.Should().NotBeNull();
		result.Data.Should().NotBeNull();
		result.Data!.Id.Should().Be("24045");
		result.Data.Type.Should().Be("filing");

		var attrs = result.Data.Attributes;
		attrs.Should().NotBeNull();
		attrs!.Country.Should().Be("LT");
		attrs.FxoId.Should().Be("6488569V3J6X16IIEJ40-2025-12-31-ESEF-LT-0");
		attrs.ErrorCount.Should().Be(0);
		attrs.WarningCount.Should().Be(0);
		attrs.InconsistencyCount.Should().Be(0);
		attrs.PeriodEnd.Should().Be("2025-12-31");
		attrs.PackageUrl.Should().Contain("6488569V3J6X16IIEJ40-2025-12-31.zip");
		attrs.Sha256.Should().Be("102da0a9ce3b53525ded9d6e448a325564ce1c239f1351fbc70e80ebd34bb069");
		attrs.JsonUrl.Should().NotBeNull();
		attrs.ReportUrl.Should().NotBeNull();
		attrs.ViewerUrl.Should().NotBeNull();

		// Relationships
		result.Data.Relationships.Should().NotBeNull();
		result.Data.Relationships!.Entity.Should().NotBeNull();
		result.Data.Relationships.Entity!.Data.Should().NotBeNull();
		result.Data.Relationships.Entity.Data!.Id.Should().Be("6574");
	}

	#endregion


	#region Entities

	[Fact]
	public async Task GetEntitiesAsync_ReturnsEntityList()
	{
		// Arrange
		using var client = CreateClient();

		// Act
		var result = await client.GetEntitiesAsync(cancellationToken: TestContext.Current.CancellationToken);

		// Assert
		result.Should().NotBeNull();
		result.Data.Should().HaveCount(1);
		result.Data[0].Id.Should().Be("6574");
		result.Data[0].Attributes.Should().NotBeNull();
		result.Data[0].Attributes!.Name.Should().Be("UAB \"EPSO-G\"");
		result.Data[0].Attributes.Identifier.Should().Be("6488569V3J6X16IIEJ40");
		result.Meta.Should().NotBeNull();
		result.Meta!.Count.Should().Be(1);
	}

	[Fact]
	public async Task GetEntityAsync_ReturnsSingleEntity()
	{
		// Arrange
		using var client = CreateClient();

		// Act
		var result = await client.GetEntityAsync("6574", TestContext.Current.CancellationToken);

		// Assert
		result.Should().NotBeNull();
		result.Data.Should().NotBeNull();
		result.Data!.Id.Should().Be("6574");
		result.Data.Type.Should().Be("entity");
		result.Data.Attributes.Should().NotBeNull();
		result.Data.Attributes!.Name.Should().Be("UAB \"EPSO-G\"");
		result.Data.Attributes.Identifier.Should().Be("6488569V3J6X16IIEJ40");

		// Links
		result.Data.Links.Should().NotBeNull();
		result.Data.Links!.Self.Should().Be("/api/entities/6488569V3J6X16IIEJ40");
	}

	[Fact]
	public async Task GetEntityFilingsAsync_ReturnsFilingList()
	{
		// Arrange
		using var client = CreateClient();

		// Act
		var result = await client.GetEntityFilingsAsync("6574", cancellationToken: TestContext.Current.CancellationToken);

		// Assert
		result.Should().NotBeNull();
		result.Data.Should().HaveCount(2);
		result.Data[0].Id.Should().Be("24045");
		result.Data[0].Attributes.Should().NotBeNull();
		result.Data[0].Attributes!.FxoId.Should().Be("6488569V3J6X16IIEJ40-2025-12-31-ESEF-LT-0");
	}

	#endregion


	#region Downloads

	[Fact]
	public async Task DownloadAssetStreamAsync_ReturnsStream()
	{
		// Arrange
		using var client = CreateClient();
		var relativeUrl = "/6488569V3J6X16IIEJ40/2025-12-31/ESEF/LT/0/6488569V3J6X16IIEJ40-2025-12-31.zip";

		// Act
		await using var stream = await client.DownloadAssetStreamAsync(relativeUrl, TestContext.Current.CancellationToken);
		using var reader = new StreamReader(stream);
		var content = await reader.ReadToEndAsync(TestContext.Current.CancellationToken);

		// Assert
		content.Should().Be("MOCK_ASSET_BYTES");
	}

	#endregion
}
