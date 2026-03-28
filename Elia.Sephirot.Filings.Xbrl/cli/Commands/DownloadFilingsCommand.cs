using Elia.Sephirot.Filings.Xbrl.Clients;
using Elia.Sephirot.Filings.Xbrl.Clients.Models;
using System.Text.Json;

namespace Elia.Sephirot.Filings.Xbrl.CLI.Commands;

/// <summary>
/// Implements the <c>filings</c> command.
/// Downloads one filing (--id), entity-scoped filings (--entity), or a filtered/paginated list,
/// writing JSON files to the output directory.
/// </summary>
public class DownloadFilingsCommand(CliOptions opts)
{
	public async Task<CliResult> RunAsync(CancellationToken cancellationToken)
	{
		using var httpClient = new HttpClient();
		var clientJsonOpts = new JsonSerializerOptions();
		var config = new EsefApiClientConfig { ServiceUrl = opts.BaseUrl };
		using var client = new EsefApiClientHttp(httpClient, clientJsonOpts, config);

		Directory.CreateDirectory(opts.OutputDir);

		// ── Single filing ──────────────────────────────────────────────────────
		if (opts.Id != null)
		{
			Console.Error.WriteLine($"[INFO] Fetching filing {opts.Id}...");
			var doc = await client.GetFilingAsync(opts.Id, cancellationToken);
			var filePath = Path.Combine(opts.OutputDir, $"filing_{opts.Id}.json");
			await WriteJsonAsync(filePath, doc, cancellationToken);
			return new CliResult(true, "filings", [filePath], doc.Data != null ? 1 : 0);
		}

		// ── Entity-scoped filings (GET /api/entities/{id}/filings) ────────────
		if (opts.EntityId != null)
		{
			var allData = new List<EsefFilingResourceDto>();
			var pageNum = opts.AllPages ? 1 : opts.Page;
			var hasMore = true;

			while (hasMore)
			{
				Console.Error.WriteLine($"[INFO] Fetching filings for entity {opts.EntityId} page {pageNum}...");
				var page = await client.GetEntityFilingsAsync(opts.EntityId, pageNum, 100, cancellationToken);
				allData.AddRange(page.Data);

				hasMore = opts.AllPages && page.Links?.Next != null;
				pageNum++;
				if (hasMore) await Task.Delay(500, cancellationToken);
			}

			var timestamp = DateTime.UtcNow.ToString("yyyyMMddTHHmmss");
			var filePath = Path.Combine(opts.OutputDir, $"filings_entity_{opts.EntityId}_{timestamp}.json");
			var envelope = new { data = allData, meta = new { count = allData.Count } };
			await WriteJsonAsync(filePath, envelope, cancellationToken);
			return new CliResult(true, "filings", [filePath], allData.Count);
		}

		// ── List (filtered, single page or all pages) ─────────────────────────
		var listData = new List<EsefFilingResourceDto>();
		var listPageNum = opts.AllPages ? 1 : opts.Page;
		var listHasMore = true;

		while (listHasMore)
		{
			Console.Error.WriteLine($"[INFO] Fetching filings page {listPageNum}...");
			var page = await client.GetFilingsAsync(opts.Country, toDateAdded: null, listPageNum, 100, cancellationToken);
			listData.AddRange(page.Data);

			listHasMore = opts.AllPages && page.Links?.Next != null;
			listPageNum++;
			if (listHasMore) await Task.Delay(500, cancellationToken);
		}

		var ts = DateTime.UtcNow.ToString("yyyyMMddTHHmmss");
		var listFilePath = Path.Combine(opts.OutputDir, $"filings_{ts}.json");
		var listEnvelope = new { data = listData, meta = new { count = listData.Count } };
		await WriteJsonAsync(listFilePath, listEnvelope, cancellationToken);

		return new CliResult(true, "filings", [listFilePath], listData.Count);
	}

	private static async Task WriteJsonAsync<T>(string path, T value, CancellationToken ct)
	{
		var json = JsonSerializer.Serialize(value, new JsonSerializerOptions { WriteIndented = true });
		await File.WriteAllTextAsync(path, json, ct);
		Console.Error.WriteLine($"[INFO] Written: {path}");
	}
}
