using Elia.Sephirot.Filings.Xbrl.CLI;
using Elia.Sephirot.Filings.Xbrl.CLI.Commands;
using System.Text.Json;

// ── Ctrl+C handling ───────────────────────────────────────────────────────────
using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
	e.Cancel = true;
	cts.Cancel();
	Console.Error.WriteLine("[INFO] Cancellation requested...");
};

// ── Argument parsing ──────────────────────────────────────────────────────────
var opts = CliOptions.Parse(args);
var validationError = opts.Validate();

if (validationError != null)
{
	CliOptions.PrintUsage();
	Console.Error.WriteLine($"[ERROR] {validationError}");
	return 1;
}

// ── Dispatch ──────────────────────────────────────────────────────────────────
var resultJsonOpts = new JsonSerializerOptions
{
	PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase,
};

try
{
	CliResult result = opts.Command switch
	{
		CliCommand.Entities => await new DownloadEntitiesCommand(opts).RunAsync(cts.Token),
		CliCommand.Filings  => await new DownloadFilingsCommand(opts).RunAsync(cts.Token),
		CliCommand.Download => await new DownloadAssetsCommand(opts).RunAsync(cts.Token),
		_                   => throw new InvalidOperationException("Unknown command."),
	};

	Console.WriteLine(JsonSerializer.Serialize(result, resultJsonOpts));
	return result.Success ? 0 : 1;
}
catch (OperationCanceledException)
{
	Console.Error.WriteLine("[INFO] Cancelled.");
	return 130; // standard SIGINT exit code
}
catch (Exception ex)
{
	var errorResult = new CliResult(
		Success: false,
		Command: opts.Command.ToString().ToLowerInvariant(),
		Files: [],
		Count: 0,
		Error: ex.Message);

	Console.WriteLine(JsonSerializer.Serialize(errorResult, resultJsonOpts));
	return 1;
}
