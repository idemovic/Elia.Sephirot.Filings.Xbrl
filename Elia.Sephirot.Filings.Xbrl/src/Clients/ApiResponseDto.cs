namespace Elia.Sephirot.Filings.Xbrl.Clients;

/// <summary>
/// A wrapper for API responses that preserves both the statically typed DTO
/// and the exact, raw JSON payload returned by the server to prevent serialization drift.
/// </summary>
/// <typeparam name="T">The parsed DTO type.</typeparam>
/// <param name="Data">The statically typed DTO explicitly bound by ASP.NET/JsonSerializer.</param>
/// <param name="RawJson">The exact raw JSON string body returned by the HTTP API.</param>
public record ApiResponseDto<T>(T Data, string RawJson);
