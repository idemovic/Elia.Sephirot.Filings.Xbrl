using AwesomeAssertions;
using Elia.Sephirot.Filings.Xbrl.Clients;
using System.Text.Json;

namespace Elia.Sephirot.Filings.Xbrl.Tests.Clients;

public class EsefApiRequestMessageTests
{
	private const string BaseUrl = "http://localhost:9999";
	private readonly EsefApiClientHttp client;

	public EsefApiRequestMessageTests()
	{
		var config = new EsefApiClientConfig { ServiceUrl = BaseUrl };
		client = new EsefApiClientHttp(new HttpClient(), new JsonSerializerOptions(), config);
	}

	#region GetFilings

	[Fact]
	public void GetFilings_NoFilters()
	{
		var request = new EsefApiRequestMessage_GetFilings(client, country: null, page: null, pageSize: 100);
		request.Build();

		request.Method.Should().Be(HttpMethod.Get);
		request.RequestUri.Should().Be($"{BaseUrl}/api/filings?page[size]=100&sort=-processed");
		request.Content.Should().BeNull();
	}

	[Fact]
	public void GetFilings_WithCountry()
	{
		var request = new EsefApiRequestMessage_GetFilings(client, country: "LT", page: null, pageSize: 100);
		request.Build();

		request.RequestUri.Should().Be($"{BaseUrl}/api/filings?filter[country]=LT&page[size]=100&sort=-processed");
	}

	[Fact]
	public void GetFilings_WithCountryAndPage()
	{
		var request = new EsefApiRequestMessage_GetFilings(client, country: "LT", page: 3, pageSize: 50);
		request.Build();

		request.RequestUri.Should().Be($"{BaseUrl}/api/filings?filter[country]=LT&page[size]=50&page[number]=3&sort=-processed");
	}

	#endregion


	#region GetFiling

	[Fact]
	public void GetFiling_ById()
	{
		var request = new EsefApiRequestMessage_GetFiling(client, "24045");
		request.Build();

		request.Method.Should().Be(HttpMethod.Get);
		request.RequestUri.Should().Be($"{BaseUrl}/api/filings/24045");
		request.Content.Should().BeNull();
	}

	#endregion


	#region GetEntities

	[Fact]
	public void GetEntities_NoFilters()
	{
		var request = new EsefApiRequestMessage_GetEntities(client, search: null, page: null, pageSize: 100);
		request.Build();

		request.Method.Should().Be(HttpMethod.Get);
		request.RequestUri.Should().Be($"{BaseUrl}/api/entities?page[size]=100");
	}

	[Fact]
	public void GetEntities_WithSearch()
	{
		var request = new EsefApiRequestMessage_GetEntities(client, search: "EPSO", page: null, pageSize: 100);
		request.Build();

		request.RequestUri.Should().Be($"{BaseUrl}/api/entities?filter[name]=EPSO&page[size]=100");
	}

	#endregion


	#region GetEntity

	[Fact]
	public void GetEntity_ById()
	{
		var request = new EsefApiRequestMessage_GetEntity(client, "6574");
		request.Build();

		request.Method.Should().Be(HttpMethod.Get);
		request.RequestUri.Should().Be($"{BaseUrl}/api/entities/6574");
	}

	#endregion


	#region GetEntityFilings

	[Fact]
	public void GetEntityFilings_NoPage()
	{
		var request = new EsefApiRequestMessage_GetEntityFilings(client, "6574", page: null, pageSize: 100);
		request.Build();

		request.Method.Should().Be(HttpMethod.Get);
		request.RequestUri.Should().Be($"{BaseUrl}/api/entities/6574/filings?page[size]=100");
	}

	[Fact]
	public void GetEntityFilings_WithPage()
	{
		var request = new EsefApiRequestMessage_GetEntityFilings(client, "6574", page: 2, pageSize: 100);
		request.Build();

		request.RequestUri.Should().Be($"{BaseUrl}/api/entities/6574/filings?page[size]=100&page[number]=2");
	}

	#endregion


	#region Clone

	[Fact]
	public void Clone_PreservesRequestUri()
	{
		// GetFilings
		var getFilings = new EsefApiRequestMessage_GetFilings(client, "LT", 2, 50);
		getFilings.Build();
		var getFilingsClone = getFilings.Clone();
		getFilingsClone.RequestUri.Should().Be(getFilings.RequestUri);

		// GetFiling
		var getFiling = new EsefApiRequestMessage_GetFiling(client, "24045");
		getFiling.Build();
		var getFilingClone = getFiling.Clone();
		getFilingClone.RequestUri.Should().Be(getFiling.RequestUri);

		// GetEntities
		var getEntities = new EsefApiRequestMessage_GetEntities(client, "EPSO", 1, 100);
		getEntities.Build();
		var getEntitiesClone = getEntities.Clone();
		getEntitiesClone.RequestUri.Should().Be(getEntities.RequestUri);

		// GetEntity
		var getEntity = new EsefApiRequestMessage_GetEntity(client, "6574");
		getEntity.Build();
		var getEntityClone = getEntity.Clone();
		getEntityClone.RequestUri.Should().Be(getEntity.RequestUri);

		// GetEntityFilings
		var getEntityFilings = new EsefApiRequestMessage_GetEntityFilings(client, "6574", 3, 100);
		getEntityFilings.Build();
		var getEntityFilingsClone = getEntityFilings.Clone();
		getEntityFilingsClone.RequestUri.Should().Be(getEntityFilings.RequestUri);
	}

	#endregion
}
