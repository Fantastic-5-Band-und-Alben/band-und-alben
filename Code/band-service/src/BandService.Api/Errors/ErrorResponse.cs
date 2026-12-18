using System.Text.Json.Serialization;

namespace BandService.Api.Errors;

/// <summary>
/// So sieht jeder Fehler aus, genau wie im API-Contract unter „Aufbau einer Fehlermeldung“.
/// </summary>
public record ErrorResponse(
    string Error,
    string Message,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    IReadOnlyList<ErrorDetail>? Details = null);

/// <summary>
/// Ein falsches Feld. Gibt es nur bei Eingabefehlern (400 VALIDATION_ERROR).
/// </summary>
public record ErrorDetail(string Field, string Message);

/// <summary>
/// Die festen Fehlercodes aus dem API-Contract, damit wir sie nicht überall von Hand tippen.
/// </summary>
public static class ErrorCodes
{
    public const string ValidationError = "VALIDATION_ERROR";
    public const string InvalidJson = "INVALID_JSON";
    public const string DatabaseUnavailable = "DATABASE_UNAVAILABLE";
    public const string InternalError = "INTERNAL_ERROR";
}
