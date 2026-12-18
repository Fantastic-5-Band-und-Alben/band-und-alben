using BandService.Api.Models;

namespace BandService.Api.Repositories;

/// <summary>
/// Alles, was der Service von der Datenbank braucht. Weil es ein Interface ist,
/// können die Tests eine Variante im Speicher einsetzen und brauchen keine echte Datenbank.
/// Ist die Datenbank nicht erreichbar, wirft jede Methode eine DatabaseUnavailableException.
/// </summary>
public interface IBandsRepository
{
    /// <summary>Alle Bands, ohne bestimmte Reihenfolge. Sortiert wird im Service.</summary>
    Task<IReadOnlyList<Band>> GetAllAsync(CancellationToken cancellationToken);

    // US1 (Leart): hier kommt AddAsync dazu.
}
