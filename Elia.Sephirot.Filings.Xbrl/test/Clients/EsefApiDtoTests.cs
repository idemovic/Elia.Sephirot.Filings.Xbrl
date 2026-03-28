using AwesomeAssertions;
using Elia.Sephirot.Filings.Xbrl.Clients.Models;
using System.Text.Json;

namespace Elia.Sephirot.Filings.Xbrl.Tests.Clients;

public class EsefApiDtoTests
{
	private readonly JsonSerializerOptions options = new();

	[Fact]
	public void EntityDocumentDto_Deserialization_Works()
	{
		// Arrange
		var json = File.ReadAllText(Path.Combine("Data", "EntityDocument.json"));

		// Act
		var doc = JsonSerializer.Deserialize<EsefEntityDocumentDto>(json, options);

		// Assert
		doc.Should().NotBeNull();
		doc!.Data.Should().NotBeNull();

		var entity = doc.Data!;
		entity.Type.Should().Be("entity");
		entity.Id.Should().Be("6574");

		// Attributes
		entity.Attributes.Should().NotBeNull();
		entity.Attributes!.Name.Should().Be("UAB \"EPSO-G\"");
		entity.Attributes.Identifier.Should().Be("6488569V3J6X16IIEJ40");

		// Relationships
		entity.Relationships.Should().NotBeNull();
		entity.Relationships!.Filings.Should().NotBeNull();
		entity.Relationships.Filings!.Links.Should().NotBeNull();
		entity.Relationships.Filings.Links!.Related.Should().Be("/api/entities/6488569V3J6X16IIEJ40/filings");

		// Links
		entity.Links.Should().NotBeNull();
		entity.Links!.Self.Should().Be("/api/entities/6488569V3J6X16IIEJ40");
	}

	[Fact]
	public void FilingDocumentDto_Deserialization_Works()
	{
		// Arrange
		var json = File.ReadAllText(Path.Combine("Data", "FilingDocument.json"));

		// Act
		var doc = JsonSerializer.Deserialize<EsefFilingDocumentDto>(json, options);

		// Assert
		doc.Should().NotBeNull();
		doc!.Data.Should().NotBeNull();

		var filing = doc.Data!;
		filing.Type.Should().Be("filing");
		filing.Id.Should().Be("24045");

		// Attributes
		var attrs = filing.Attributes;
		attrs.Should().NotBeNull();
		attrs!.Country.Should().Be("LT");
		attrs.Processed.Should().NotBeNull();
		attrs.Processed!.Value.Year.Should().Be(2026);
		attrs.Processed.Value.Month.Should().Be(3);
		attrs.Processed.Value.Day.Should().Be(18);
		attrs.FxoId.Should().Be("6488569V3J6X16IIEJ40-2025-12-31-ESEF-LT-0");
		attrs.ErrorCount.Should().Be(0);
		attrs.WarningCount.Should().Be(0);
		attrs.DateAdded.Year.Should().Be(2026);
		attrs.DateAdded.Month.Should().Be(3);
		attrs.DateAdded.Day.Should().Be(18);
		attrs.PackageUrl.Should().Be("/6488569V3J6X16IIEJ40/2025-12-31/ESEF/LT/0/6488569V3J6X16IIEJ40-2025-12-31.zip");
		attrs.Sha256.Should().Be("102da0a9ce3b53525ded9d6e448a325564ce1c239f1351fbc70e80ebd34bb069");
		attrs.ViewerUrl.Should().Be("/6488569V3J6X16IIEJ40/2025-12-31/ESEF/LT/0/uabepsog-2025-12-31-en/reports/ixbrlviewer.html");
		attrs.JsonUrl.Should().Be("/6488569V3J6X16IIEJ40/2025-12-31/ESEF/LT/0/uabepsog-2025-12-31-en (1).json");
		attrs.ReportUrl.Should().Be("/6488569V3J6X16IIEJ40/2025-12-31/ESEF/LT/0/uabepsog-2025-12-31-en/reports/uabepsog-2025-12-31-en (1).xhtml");
		attrs.InconsistencyCount.Should().Be(0);
		attrs.PeriodEnd.Should().Be("2025-12-31");

		// Relationships — entity
		filing.Relationships.Should().NotBeNull();
		filing.Relationships!.Entity.Should().NotBeNull();
		filing.Relationships.Entity!.Data.Should().NotBeNull();
		filing.Relationships.Entity.Data!.Type.Should().Be("entity");
		filing.Relationships.Entity.Data.Id.Should().Be("6574");
		filing.Relationships.Entity.Links.Should().NotBeNull();
		filing.Relationships.Entity.Links!.Related.Should().Be("/api/entities/6488569V3J6X16IIEJ40");

		// Relationships — validation_messages
		filing.Relationships.ValidationMessages.Should().NotBeNull();
		filing.Relationships.ValidationMessages!.Links.Should().NotBeNull();
		filing.Relationships.ValidationMessages.Links!.Related.Should().Be("/api/filings/24045/validation_messages");

		// Links
		filing.Links.Should().NotBeNull();
		filing.Links!.Self.Should().Be("/api/filings/24045");
	}

	[Fact]
	public void EntityListDto_Deserialization_Works()
	{
		// Arrange
		var json = File.ReadAllText(Path.Combine("Data", "EntityList.json"));

		// Act
		var list = JsonSerializer.Deserialize<EsefEntityListDto>(json, options);

		// Assert
		list.Should().NotBeNull();
		list!.Data.Should().HaveCount(1);
		list.Data[0].Id.Should().Be("6574");
		list.Data[0].Attributes.Should().NotBeNull();
		list.Data[0].Attributes!.Name.Should().Be("UAB \"EPSO-G\"");

		// Pagination links
		list.Links.Should().NotBeNull();
		list.Links!.Self.Should().NotBeNullOrEmpty();
		list.Links.First.Should().NotBeNullOrEmpty();
		list.Links.Last.Should().NotBeNullOrEmpty();
		list.Links.Next.Should().BeNull();

		// Meta
		list.Meta.Should().NotBeNull();
		list.Meta!.Count.Should().Be(1);
	}

	[Fact]
	public void FilingListDto_Deserialization_Works()
	{
		// Arrange
		var json = File.ReadAllText(Path.Combine("Data", "FilingList.json"));

		// Act
		var list = JsonSerializer.Deserialize<EsefFilingListDto>(json, options);

		// Assert
		list.Should().NotBeNull();
		list!.Data.Should().HaveCount(2);
		list.Data[0].Id.Should().Be("24045");
		list.Data[0].Attributes.Should().NotBeNull();
		list.Data[0].Attributes!.FxoId.Should().Be("6488569V3J6X16IIEJ40-2025-12-31-ESEF-LT-0");
		list.Data[0].Attributes.Country.Should().Be("LT");
		list.Data[1].Id.Should().Be("20000");
		list.Data[1].Attributes.Should().NotBeNull();
		list.Data[1].Attributes!.Country.Should().Be("DE");

		// Pagination links
		list.Links.Should().NotBeNull();
		list.Links!.Self.Should().NotBeNullOrEmpty();
		list.Links.Next.Should().BeNull();

		// Meta
		list.Meta.Should().NotBeNull();
		list.Meta!.Count.Should().Be(2);
	}

	[Theory]
	[InlineData("2021-12-31", 2021, 12, 31, 0, 0, 0)]
	[InlineData("2022-03-22 00:00:00", 2022, 3, 22, 0, 0, 0)]
	[InlineData("2026-03-18 15:20:13.431812", 2026, 3, 18, 15, 20, 13)]
	[InlineData("2026-03-18T15:20:13", 2026, 3, 18, 15, 20, 13)]
	public void FlexibleDateTimeConverter_Parses_AllFormats(
		string dateString, int year, int month, int day, int hour, int minute, int second)
	{
		// Arrange — wrap in a JSON object with date_added field
		var json = $$"""{"date_added": "{{dateString}}", "country": "", "fxo_id": "", "error_count": 0, "warning_count": 0, "package_url": "", "inconsistency_count": 0, "period_end": ""}""";

		// Act
		var attrs = JsonSerializer.Deserialize<EsefFilingAttributesDto>(json, new JsonSerializerOptions());

		// Assert
		attrs.Should().NotBeNull();
		attrs!.DateAdded.Year.Should().Be(year);
		attrs.DateAdded.Month.Should().Be(month);
		attrs.DateAdded.Day.Should().Be(day);
		attrs.DateAdded.Hour.Should().Be(hour);
		attrs.DateAdded.Minute.Should().Be(minute);
		attrs.DateAdded.Second.Should().Be(second);
	}

	[Fact]
	public void NullableFlexibleDateTimeConverter_ReturnsNull_ForNullValue()
	{
		// Arrange
		var json = """{"processed": null, "country": "", "fxo_id": "", "date_added": "2021-01-01", "error_count": 0, "warning_count": 0, "package_url": "", "inconsistency_count": 0, "period_end": ""}""";

		// Act
		var attrs = JsonSerializer.Deserialize<EsefFilingAttributesDto>(json, new JsonSerializerOptions());

		// Assert
		attrs.Should().NotBeNull();
		attrs!.Processed.Should().BeNull();
	}
}
