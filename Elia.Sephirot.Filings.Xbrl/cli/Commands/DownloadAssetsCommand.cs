using Elia.Sephirot.Filings.Xbrl.Clients;
using Elia.Sephirot.Filings.Xbrl.Clients.Models;
using System.Text.Json;

namespace Elia.Sephirot.Filings.Xbrl.CLI.Commands;

/// <summary>
/// Implements the <c>download</c> command.
/// Downloads filing assets (package .zip, JSON data, XHTML report) to disk,
/// organized as <c>{output-dir}/{lei}/{fxo_id}/{filename}</c>.
/// </summary>
public class DownloadAssetsCommand(CliOptions opts)
{
	public async Task<CliResult> RunAsync(CancellationToken cancellationToken)
	{
		using var httpClient = new HttpClient();
		var clientJsonOpts = new JsonSerializerOptions();
		var config = new EsefApiClientConfig { ServiceUrl = opts.BaseUrl };
		using var client = new EsefApiClientHttp(httpClient, clientJsonOpts, config);

		Directory.CreateDirectory(opts.OutputDir);

		// ── Resolve filings to download ──────────────────────────────────────
		var filings = await ResolveFilingsAsync(client, cancellationToken);

		Console.Error.WriteLine($"[INFO] Resolved {filings.Count} filing(s) to download.");

		// ── Download assets for each filing ──────────────────────────────────
		var downloadedFiles = new List<string>();

		for (var i = 0; i < filings.Count; i++)
		{
			var filing = filings[i];
			var attrs = filing.Attributes;
			if (attrs == null)
			{
				Console.Error.WriteLine($"[WARN] Filing {filing.Id} has no attributes, skipping.");
				continue;
			}

			var fxoId = attrs.FxoId;
			if (string.IsNullOrEmpty(fxoId))
			{
				Console.Error.WriteLine($"[WARN] Filing {filing.Id} has no fxo_id, skipping.");
				continue;
			}

			var lei = ExtractLei(attrs.PackageUrl);
			var filingDir = Path.Combine(opts.OutputDir, lei, fxoId);
			Directory.CreateDirectory(filingDir);

			Console.Error.WriteLine($"[INFO] ({i + 1}/{filings.Count}) Filing {fxoId}");

			if (opts.DownloadPackage && !string.IsNullOrEmpty(attrs.PackageUrl))
			{
				var file = await DownloadAssetAsync(client, attrs.PackageUrl, filingDir, cancellationToken);
				if (file != null) downloadedFiles.Add(file);
			}

			if (opts.DownloadJson && !string.IsNullOrEmpty(attrs.JsonUrl))
			{
				var file = await DownloadAssetAsync(client, attrs.JsonUrl, filingDir, cancellationToken);
				if (file != null) downloadedFiles.Add(file);
			}

			if (opts.DownloadReport && !string.IsNullOrEmpty(attrs.ReportUrl))
			{
				var file = await DownloadAssetAsync(client, attrs.ReportUrl, filingDir, cancellationToken);
				if (file != null) downloadedFiles.Add(file);
			}

			// Rate-limit between filings
			if (i < filings.Count - 1)
				await Task.Delay(500, cancellationToken);
		}

		return new CliResult(true, "download", [.. downloadedFiles], downloadedFiles.Count);
	}


	#region Filing Resolution

	/// <summary>
	/// Resolves the list of filings to download based on CLI options:
	/// <c>--id</c> (single), <c>--entity</c> (entity-scoped), or <c>--country</c> / global list.
	/// </summary>
	private async Task<List<EsefFilingResourceDto>> ResolveFilingsAsync(
		EsefApiClientHttp client, CancellationToken cancellationToken)
	{
		// ── Single filing ──────────────────────────────────────────────────
		if (opts.Id != null)
		{
			Console.Error.WriteLine($"[INFO] Fetching filing {opts.Id}...");
			var doc = await client.GetFilingAsync(opts.Id, cancellationToken);
			return doc.Data != null ? [doc.Data] : [];
		}

		// ── Entity-scoped filings ──────────────────────────────────────────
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

			return allData;
		}

		// ── Filtered / global list ─────────────────────────────────────────
		{
			var allData = new List<EsefFilingResourceDto>();
			var pageNum = opts.AllPages ? 1 : opts.Page;
			var hasMore = true;

			while (hasMore)
			{
				Console.Error.WriteLine($"[INFO] Fetching filings page {pageNum}...");
				var page = await client.GetFilingsAsync(opts.Country, toDateAdded: null, pageNum, 100, cancellationToken);
				allData.AddRange(page.Data);

				hasMore = opts.AllPages && page.Links?.Next != null;
				pageNum++;
				if (hasMore) await Task.Delay(500, cancellationToken);
			}

			return allData;
		}
	}

	#endregion


	#region Asset Download

	/// <summary>
	/// Downloads a single asset to <paramref name="targetDir"/>, skipping if the file already exists.
	/// Returns the full path of the written (or existing) file, or <c>null</c> on failure.
	/// </summary>
	private static async Task<string?> DownloadAssetAsync(
		EsefApiClientHttp client, string relativeUrl, string targetDir, CancellationToken cancellationToken)
	{
		var fileName = Path.GetFileName(relativeUrl);
		var targetPath = Path.Combine(targetDir, fileName);

		if (File.Exists(targetPath))
		{
			Console.Error.WriteLine($"[INFO] Exists, skipping: {targetPath}");
			return targetPath;
		}

		Console.Error.WriteLine($"[INFO] Downloading: {relativeUrl}...");

		await using var stream = await client.DownloadAssetStreamAsync(relativeUrl, cancellationToken);
		await using var fileStream = new FileStream(
			targetPath, FileMode.CreateNew, FileAccess.Write,
			FileShare.None, bufferSize: 81920, useAsync: true);
		await stream.CopyToAsync(fileStream, cancellationToken);

		Console.Error.WriteLine($"[INFO] Written: {targetPath}");
		return targetPath;
	}

	#endregion


	#region Helpers

	/// <summary>
	/// Extracts the entity LEI from a package URL.
	/// The LEI is always the first path segment, e.g.
	/// <c>/96950020QIOHAAK9V551/2025-12-31/ESEF/FR/0/file.zip</c> → <c>96950020QIOHAAK9V551</c>.
	/// </summary>
	private static string ExtractLei(string packageUrl)
		=> packageUrl.Split('/')[1];

	#endregion
}
