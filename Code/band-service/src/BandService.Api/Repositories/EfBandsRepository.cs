using BandService.Api.Data;
using BandService.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BandService.Api.Repositories;

/// <summary>
/// Das echte Repository mit PostgreSQL über Entity Framework Core.
/// </summary>
public class EfBandsRepository(BandDbContext db) : IBandsRepository
{
    public async Task<IReadOnlyList<Band>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await db.Bands.AsNoTracking().ToListAsync(cancellationToken);
    }
}
