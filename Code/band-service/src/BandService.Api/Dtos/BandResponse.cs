using BandService.Api.Models;

namespace BandService.Api.Dtos;

/// <summary>
/// Eine Band, wie sie in der Antwort steht. Gleich wie im API-Contract, also mit ID und Status.
/// </summary>
public record BandResponse(
    Guid Id,
    string Name,
    string Genre,
    DateOnly FoundedOn,
    int MemberCount,
    DateOnly? DissolvedOn,
    string Status)
{
    public const string Aktiv = "aktiv";
    public const string Aufgeloest = "aufgelöst";

    /// <summary>
    /// Baut die Antwort aus der gespeicherten Band. Ohne Auflösungsdatum ist die Band aktiv, sonst aufgelöst.
    /// </summary>
    public static BandResponse From(Band band) => new(
        band.Id,
        band.Name,
        band.Genre,
        band.FoundedOn,
        band.MemberCount,
        band.DissolvedOn,
        band.DissolvedOn is null ? Aktiv : Aufgeloest);
}

/// <summary>
/// Die Antwort von GET /bands: Anzahl, Meldung (nur wenn es keine Bands gibt) und die Liste.
/// </summary>
public record BandListResponse(int Count, string? Message, IReadOnlyList<BandResponse> Bands);
