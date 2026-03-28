namespace Elia.Sephirot.Filings.Xbrl.CLI;

/// <summary>Top-level command verb.</summary>
public enum CliCommand
{
	None,
	Entities,
	Filings,
	Download,
}

/// <summary>
/// Parsed CLI options for a single invocation.
/// Use <see cref="Parse"/> to build from <c>string[] args</c>,
/// then <see cref="Validate"/> to check for required/conflicting flags.
/// </summary>
public class CliOptions
{
	public CliCommand Command { get; set; }

	/// <summary>ESEF registry base URL. Defaults to <c>https://filings.xbrl.org</c>.</summary>
	public string BaseUrl { get; set; } = "https://filings.xbrl.org";

	/// <summary>Directory where JSON output files are written. Required.</summary>
	public string OutputDir { get; set; } = string.Empty;

	/// <summary>Single-resource ID (numeric or LEI). When set, fetches one entity or filing.</summary>
	public string? Id { get; set; }

	/// <summary>entities: partial name search filter.</summary>
	public string? Search { get; set; }

	/// <summary>filings: entity numeric ID or LEI filter.</summary>
	public string? EntityId { get; set; }

	/// <summary>filings: ISO 3166-1 alpha-2 country code filter.</summary>
	public string? Country { get; set; }

	/// <summary>When true, auto-paginate through all result pages.</summary>
	public bool AllPages { get; set; }

	/// <summary>Specific page number to fetch (1-based). Default: 1. Ignored when <see cref="AllPages"/> is true.</summary>
	public int Page { get; set; } = 1;

	/// <summary>download: include the .zip package asset.</summary>
	public bool DownloadPackage { get; set; }

	/// <summary>download: include the .json data asset.</summary>
	public bool DownloadJson { get; set; }

	/// <summary>download: include the .xhtml report asset.</summary>
	public bool DownloadReport { get; set; }


	/// <summary>
	/// Parses <paramref name="args"/> into a <see cref="CliOptions"/> instance.
	/// Unknown flags are silently stored in the error list returned by <see cref="Validate"/>.
	/// </summary>
	public static CliOptions Parse(string[] args)
	{
		var opts = new CliOptions();

		if (args.Length == 0)
			return opts;

		// First positional arg is the command verb
		opts.Command = args[0].ToLowerInvariant() switch
		{
			"entities" => CliCommand.Entities,
			"filings"  => CliCommand.Filings,
			"download" => CliCommand.Download,
			_          => CliCommand.None,
		};

		// Remaining args are --flag [value] pairs
		for (var i = 1; i < args.Length; i++)
		{
			switch (args[i])
			{
				case "--url"        when i + 1 < args.Length: opts.BaseUrl   = args[++i]; break;
				case "--output-dir" when i + 1 < args.Length: opts.OutputDir = args[++i]; break;
				case "--id"         when i + 1 < args.Length: opts.Id        = args[++i]; break;
				case "--search"     when i + 1 < args.Length: opts.Search    = args[++i]; break;
				case "--entity"     when i + 1 < args.Length: opts.EntityId  = args[++i]; break;
				case "--country"    when i + 1 < args.Length: opts.Country   = args[++i]; break;
				case "--page"       when i + 1 < args.Length:
					if (int.TryParse(args[++i], out var p) && p >= 1) opts.Page = p;
					break;
				case "--all-pages": opts.AllPages = true; break;
			case "--package":   opts.DownloadPackage = true; break;
			case "--json":      opts.DownloadJson    = true; break;
			case "--report":    opts.DownloadReport  = true; break;
			}
		}

		// Default: download all asset types if none explicitly selected
		if (opts.Command == CliCommand.Download && !opts.DownloadPackage && !opts.DownloadJson && !opts.DownloadReport)
		{
			opts.DownloadPackage = true;
			opts.DownloadJson = true;
			opts.DownloadReport = true;
		}

		return opts;
	}

	/// <summary>
	/// Validates required fields for the selected command.
	/// Returns an error message if validation fails, or <c>null</c> if all is well.
	/// </summary>
	public string? Validate()
	{
		if (Command == CliCommand.None)
			return "Unknown or missing command. Expected: entities | filings | download";

		if (string.IsNullOrWhiteSpace(OutputDir))
			return "--output-dir is required.";

		if (Command == CliCommand.Download && Id == null && EntityId == null && Country == null)
			return "download requires at least one of --id, --entity, or --country.";

		return null;
	}

	/// <summary>Writes usage information to stderr.</summary>
	public static void PrintUsage()
	{
		Console.Error.WriteLine("Usage:");
		Console.Error.WriteLine("  esef entities --output-dir <path> [--search <text>] [--id <id-or-lei>] [--all-pages] [--page <n>]");
		Console.Error.WriteLine("  esef filings  --output-dir <path> [--entity <id-or-lei>] [--country <cc>] [--id <id>] [--all-pages] [--page <n>]");
		Console.Error.WriteLine("  esef download --output-dir <path> (--id <id> | --entity <id-or-lei> | --country <cc>) [--all-pages] [--package] [--json] [--report]");
		Console.Error.WriteLine();
		Console.Error.WriteLine("Flags:");
		Console.Error.WriteLine("  --output-dir   Directory for output files (required)");
		Console.Error.WriteLine("  --id           Fetch a single resource by numeric ID or LEI");
		Console.Error.WriteLine("  --search       [entities] Filter by name substring");
		Console.Error.WriteLine("  --entity       [filings/download] Filter by entity numeric ID or LEI");
		Console.Error.WriteLine("  --country      [filings/download] Filter by ISO 3166-1 alpha-2 country code");
		Console.Error.WriteLine("  --all-pages    Paginate through all result pages");
		Console.Error.WriteLine("  --page <n>     Fetch specific page number (default: 1)");
		Console.Error.WriteLine("  --package      [download] Include .zip package (default: all)");
		Console.Error.WriteLine("  --json         [download] Include .json data file (default: all)");
		Console.Error.WriteLine("  --report       [download] Include .xhtml report (default: all)");
		Console.Error.WriteLine();
		Console.Error.WriteLine("stdout: single JSON line  { success, command, files, count, error? }");
		Console.Error.WriteLine("exit:   0 = success  |  1 = error  |  130 = cancelled");
	}
}
