# Elia.Sephirot.Filings.Xbrl

.NET 10 library and CLI for downloading ESEF (iXBRL) annual report filings from the [XBRL ESEF Registry](https://filings.xbrl.org).

## Projects

| Project | Type | Description |
|---|---|---|
| `Elia.Sephirot.Filings.Xbrl` | Library | JSON:API client, domain models, HTTP base classes |
| `Elia.Sephirot.Filings.Xbrl.CLI` | Executable (`esef`) | Command-line tool for discovering and downloading filings |
| `Elia.Sephirot.Filings.Xbrl.Tests` | Test | xUnit tests for the library |

## CLI Usage

```
esef entities --output-dir <path> [--search <text>] [--id <id-or-lei>] [--all-pages] [--page <n>]
esef filings  --output-dir <path> [--entity <id-or-lei>] [--country <cc>] [--id <id>] [--all-pages] [--page <n>]
esef download --output-dir <path> (--id <id> | --entity <id-or-lei> | --country <cc>) [--all-pages] [--package] [--json] [--report]
```

### Commands

**`entities`** — list or fetch reporting entities.

```sh
# All entities, paginated
esef entities --output-dir ./data --all-pages

# Search by name
esef entities --output-dir ./data --search "Telekom"

# Single entity by LEI
esef entities --output-dir ./data --id 529900KCNFQU5OJH7L33
```

**`filings`** — list or fetch filing metadata.

```sh
# All Austrian filings
esef filings --output-dir ./data --country AT --all-pages

# Filings for a specific entity
esef filings --output-dir ./data --entity 529900KCNFQU5OJH7L33 --all-pages

# Single filing by ID
esef filings --output-dir ./data --id 24045
```

**`download`** — download filing assets (`.zip` package, `.json` data, `.xhtml` report).

```sh
# Download all assets for a single filing
esef download --output-dir ./data --id 24045

# Download only the .zip package for all Austrian filings
esef download --output-dir ./data --country AT --all-pages --package

# Download JSON data for all filings of an entity
esef download --output-dir ./data --entity 529900KCNFQU5OJH7L33 --all-pages --json
```

Assets are saved as `{output-dir}/{lei}/{fxo_id}/{filename}`.

### Flags

| Flag | Description |
|---|---|
| `--output-dir` | Output directory (required) |
| `--id` | Numeric ID or LEI to fetch a single resource |
| `--search` | `entities`: partial name filter |
| `--entity` | `filings`/`download`: entity numeric ID or LEI |
| `--country` | `filings`/`download`: ISO 3166-1 alpha-2 country code |
| `--all-pages` | Auto-paginate through all result pages |
| `--page <n>` | Fetch a specific page (default: 1) |
| `--package` | `download`: include `.zip` package |
| `--json` | `download`: include `.json` data file |
| `--report` | `download`: include `.xhtml` report |
| `--url` | Override API base URL (default: `https://filings.xbrl.org`) |

### Output

Every invocation writes a single JSON line to stdout:

```json
{ "success": true, "command": "filings", "files": ["./data/filings_20260328T120000.json"], "count": 42 }
```

Exit codes: `0` = success, `1` = error, `130` = cancelled (Ctrl+C).

## Library

### `IEsefApiClient`

```csharp
// Inject or construct directly
var client = new EsefApiClientHttp(httpClient, jsonOptions, new EsefApiClientConfig
{
    ServiceUrl = "https://filings.xbrl.org",
    RetryOnTooManyRequests = true,
});

// List filings filtered by country
EsefFilingListDto filings = await client.GetFilingsAsync(country: "AT", pageSize: 100);

// Get filings for an entity
EsefFilingListDto entityFilings = await client.GetEntityFilingsAsync("529900KCNFQU5OJH7L33");

// Download a filing package as a stream
await using Stream zip = await client.DownloadAssetStreamAsync(filing.Attributes.PackageUrl);
```

### Domain Models

**`EsefFiling`** — an ESEF annual report filing.

| Property | Description |
|---|---|
| `Id` | Numeric API ID |
| `FxoId` | Globally unique ID: `{LEI}-{PERIOD_END}-ESEF-{COUNTRY}-{SEQUENCE}` |
| `EntityId` | Numeric ID of the reporting entity |
| `Country` | ISO 3166-1 alpha-2 country code |
| `PeriodEnd` | Fiscal year-end date |
| `PackageUrl` | Relative URL to the `.zip` iXBRL package |
| `Sha256` | SHA-256 checksum of the package |
| `ErrorCount` / `WarningCount` / `InconsistencyCount` | XBRL validation result counts |

**`EsefEntity`** — a reporting entity.

| Property | Description |
|---|---|
| `Id` | Numeric API ID |
| `Name` | Legal name |
| `Identifier` | 20-character LEI (ISO 17442) |

## Building

```sh
dotnet build
dotnet test
dotnet publish Elia.Sephirot.Filings.Xbrl/cli/Elia.Sephirot.Filings.Xbrl.CLI.csproj -c Release
```
