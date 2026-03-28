using Elia.Sephirot.Filings.Xbrl.Clients;
using Elia.Sephirot.Filings.Xbrl.Clients.Models;
using System.Text.Json;

namespace Elia.Sephirot.Filings.Xbrl.CLI.Commands;

/// <summary>
/// Implements the <c>entities</c> command.
/// Downloads one entity (--id) or a page/all-pages list, writing JSON files to the output directory.
/// </summary>
public class DownloadEntitiesCommand(CliOptions opts)
{
	public async Task<CliResult> RunAsync(CancellationToken cancellationToken)
	{
		using var httpClient = new HttpClient();
		var clientJsonOpts = new JsonSerializerOptions();
		var config = new EsefApiClientConfig { ServiceUrl = opts.BaseUrl };
		using var client = new EsefApiClientHttp(httpClient, clientJsonOpts, config);

		Directory.CreateDirectory(opts.OutputDir);

		// ── Single entity ──────────────────────────────────────────────────────
		if (opts.Id != null)
		{
			Console.Error.WriteLine($"[INFO] Fetching entity {opts.Id}...");
			var doc = await client.GetEntityAsync(opts.Id, cancellationToken);
			var filePath = Path.Combine(opts.OutputDir, $"entity_{opts.Id}.json");
			await WriteJsonAsync(filePath, doc, cancellationToken);
			return new CliResult(true, "entities", [filePath], doc.Data != null ? 1 : 0);
		}

		// ── List (single page or all pages) ───────────────────────────────────
		var allData = new List<EsefEntityResourceDto>();
		var pageNum = opts.AllPages ? 1 : opts.Page;
		var hasMore = true;

		while (hasMore)
		{
			Console.Error.WriteLine($"[INFO] Fetching entities page {pageNum}...");
			var page = await client.GetEntitiesAsync(opts.Search, pageNum, 100, cancellationToken);
			allData.AddRange(page.Data);

			hasMore = opts.AllPages && page.Links?.Next != null;
			pageNum++;
			if (hasMore) await Task.Delay(500, cancellationToken);
		}

		var timestamp = DateTime.UtcNow.ToString("yyyyMMddTHHmmss");
		var listFilePath = Path.Combine(opts.OutputDir, $"entities_{timestamp}.json");
		var envelope = new { data = allData, meta = new { count = allData.Count } };
		await WriteJsonAsync(listFilePath, envelope, cancellationToken);

		return new CliResult(true, "entities", [listFilePath], allData.Count);
	}

	private static async Task WriteJsonAsync<T>(string path, T value, CancellationToken ct)
	{
		var json = JsonSerializer.Serialize(value, new JsonSerializerOptions { WriteIndented = true });
		await File.WriteAllTextAsync(path, json, ct);
		Console.Error.WriteLine($"[INFO] Written: {path}");
	}
}
