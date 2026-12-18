using BandService.Api.Models;
using BandService.Api.Repositories;

namespace BandService.Tests;

/// <summary>
/// Repository im Speicher statt in der Datenbank. So laufen die Tests ohne PostgreSQL.
/// Mit FehlerBeimLesen kann ein Test so tun, als wäre die Datenbank weg.
/// </summary>
public class InMemoryBandsRepository : IBandsRepository
{
    public List<Band> Bands { get; } = [];

    public Exception? FehlerBeimLesen { get; set; }

    public Task<IReadOnlyList<Band>> GetAllAsync(CancellationToken cancellationToken)
    {
        if (FehlerBeimLesen is not null)
        {
            throw FehlerBeimLesen;
        }

        return Task.FromResult<IReadOnlyList<Band>>(Bands.ToList());
    }
}
