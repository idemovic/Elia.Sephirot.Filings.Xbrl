using LinkDotNet.StringBuilder;

namespace Elia.Sephirot.Filings.Xbrl.Clients;

/// <summary>
/// Base request message for the ESEF Registry API.
/// No authentication header is required — the API is publicly accessible.
/// </summary>
public abstract class EsefApiRequestMessage(HttpAPIClient client) : HttpAPIRequestMessage(client)
{
}


#region Filings

/// <summary>
/// <c>GET /api/filings</c> — list filings with optional country filter and pagination.
/// Entity-filtered filings must use <see cref="EsefApiRequestMessage_GetEntityFilings"/> instead.
/// </summary>
public class EsefApiRequestMessage_GetFilings(
	HttpAPIClient client,
	string? country,
	int? page,
	int pageSize) : EsefApiRequestMessage(client)
{
	protected override bool BuildUrlPathAndQuery(ref ValueStringBuilder urlBuilder)
	{
		urlBuilder.Append("/api/filings");

		var noQueryEmitted = true;

		if (!string.IsNullOrWhiteSpace(country))
		{
			AppendQueryParameter(ref urlBuilder, "filter[country]", country, noQueryEmitted);
			noQueryEmitted = false;
		}

		AppendQueryParameter(ref urlBuilder, "page[size]", pageSize, noQueryEmitted);
		noQueryEmitted = false;

		if (page.HasValue)
		{
			AppendQueryParameter(ref urlBuilder, "page[number]", page.Value, noQueryEmitted);
			noQueryEmitted = false;
		}

		AppendQueryParameter(ref urlBuilder, "sort", "-processed", noQueryEmitted);

        return noQueryEmitted;
	}

	public override HttpAPIRequestMessage Clone() =>
		new EsefApiRequestMessage_GetFilings(Client, country, page, pageSize).CopyCloneFrom(this);
}

/// <summary>
/// <c>GET /api/filings/{id}</c> — fetch a single filing by numeric ID.
/// </summary>
public class EsefApiRequestMessage_GetFiling(
	HttpAPIClient client,
	string filingId) : EsefApiRequestMessage(client)
{
	protected override bool BuildUrlPathAndQuery(ref ValueStringBuilder urlBuilder)
	{
		urlBuilder.Append("/api/filings/");
		urlBuilder.Append(filingId);
		return true;
	}

	public override HttpAPIRequestMessage Clone() =>
		new EsefApiRequestMessage_GetFiling(Client, filingId).CopyCloneFrom(this);
}

#endregion


#region Entities

/// <summary>
/// <c>GET /api/entities</c> — list entities with optional name search and pagination.
/// </summary>
public class EsefApiRequestMessage_GetEntities(
	HttpAPIClient client,
	string? search,
	int? page,
	int pageSize) : EsefApiRequestMessage(client)
{
	protected override bool BuildUrlPathAndQuery(ref ValueStringBuilder urlBuilder)
	{
		urlBuilder.Append("/api/entities");

		var noQueryEmitted = true;

		if (!string.IsNullOrWhiteSpace(search))
		{
			AppendQueryParameter(ref urlBuilder, "filter[name]", search, noQueryEmitted);
			noQueryEmitted = false;
		}

		AppendQueryParameter(ref urlBuilder, "page[size]", pageSize, noQueryEmitted);
		noQueryEmitted = false;

		if (page.HasValue)
		{
			AppendQueryParameter(ref urlBuilder, "page[number]", page.Value, noQueryEmitted);
			noQueryEmitted = false;
		}

		return noQueryEmitted;
	}

	public override HttpAPIRequestMessage Clone() =>
		new EsefApiRequestMessage_GetEntities(Client, search, page, pageSize).CopyCloneFrom(this);
}

/// <summary>
/// <c>GET /api/entities/{id}</c> — fetch a single entity by numeric ID or LEI.
/// </summary>
public class EsefApiRequestMessage_GetEntity(
	HttpAPIClient client,
	string entityId) : EsefApiRequestMessage(client)
{
	protected override bool BuildUrlPathAndQuery(ref ValueStringBuilder urlBuilder)
	{
		urlBuilder.Append("/api/entities/");
		urlBuilder.Append(entityId);
		return true;
	}

	public override HttpAPIRequestMessage Clone() =>
		new EsefApiRequestMessage_GetEntity(Client, entityId).CopyCloneFrom(this);
}

/// <summary>
/// <c>GET /api/entities/{id}/filings</c> — list filings for a specific entity, with pagination.
/// </summary>
public class EsefApiRequestMessage_GetEntityFilings(
	HttpAPIClient client,
	string entityId,
	int? page,
	int pageSize) : EsefApiRequestMessage(client)
{
	protected override bool BuildUrlPathAndQuery(ref ValueStringBuilder urlBuilder)
	{
		urlBuilder.Append("/api/entities/");
		urlBuilder.Append(entityId);
		urlBuilder.Append("/filings");

		var noQueryEmitted = true;

		AppendQueryParameter(ref urlBuilder, "page[size]", pageSize, noQueryEmitted);
		noQueryEmitted = false;

		if (page.HasValue)
		{
			AppendQueryParameter(ref urlBuilder, "page[number]", page.Value, noQueryEmitted);
			noQueryEmitted = false;
		}

		return noQueryEmitted;
	}

	public override HttpAPIRequestMessage Clone() =>
		new EsefApiRequestMessage_GetEntityFilings(Client, entityId, page, pageSize).CopyCloneFrom(this);
}

#endregion
