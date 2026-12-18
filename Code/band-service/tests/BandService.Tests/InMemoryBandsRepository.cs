using BandService.Api.Models;
using BandService.Api.Repositories;

namespace BandService.Tests;

/// <summary>
/// Repository im Speicher statt in der Datenbank. So laufen die Tests ohne PostgreSQL.
/// </summary>
public class InMemoryBandsRepository : IBandsRepository
{
    public List<Band> Bands { get; } = [];

    public Task<IReadOnlyList<Band>> GetAllAsync(CancellationToken cancellationToken)
    {
        return Task.FromResult<IReadOnlyList<Band>>(Bands.ToList());
    }
}
