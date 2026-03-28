namespace Elia.Sephirot.Filings.Xbrl.CLI;

/// <summary>
/// Structured result emitted as a single JSON line to stdout on exit.
/// Agents parse this to locate downloaded files and check for errors.
/// </summary>
public record CliResult(
	bool Success,
	string Command,
	string[] Files,
	int Count,
	string? Error = null);
