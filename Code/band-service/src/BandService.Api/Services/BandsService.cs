using System.Globalization;
using BandService.Api.Dtos;
using BandService.Api.Repositories;

namespace BandService.Api.Services;

/// <summary>
/// Die Logik des Band-Service. Der Controller nimmt nur die Anfrage an, hier passiert die eigentliche Arbeit.
/// </summary>
public class BandsService(IBandsRepository repository)
{
    public const string KeineBandsMeldung = "Es sind noch keine Bands erfasst.";

    // Sortiert wie im Telefonbuch: gross/klein egal, Umlaute an der richtigen Stelle („Ärzte“ bei A, nicht nach Z).
    private static readonly StringComparer NameComparer =
        StringComparer.Create(CultureInfo.GetCultureInfo("de-CH"), ignoreCase: true);

    /// <summary>
    /// US2: Alle Bands nach Name sortiert. Gibt es keine, ist die Liste leer und es kommt eine Meldung mit.
    /// </summary>
    public async Task<BandListResponse> GetAllAsync(CancellationToken cancellationToken)
    {
        var bands = await repository.GetAllAsync(cancellationToken);

        var sorted = bands
            .OrderBy(b => b.Name, NameComparer)
            .Select(BandResponse.From)
            .ToList();

        var message = sorted.Count == 0 ? KeineBandsMeldung : null;
        return new BandListResponse(sorted.Count, message, sorted);
    }
}
