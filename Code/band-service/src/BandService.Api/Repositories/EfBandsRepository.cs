using System.Data.Common;
using BandService.Api.Data;
using BandService.Api.Errors;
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
        try
        {
            return await db.Bands.AsNoTracking().ToListAsync(cancellationToken);
        }
        catch (Exception ex) when (IstDatenbankWeg(ex))
        {
            throw new DatabaseUnavailableException(ex);
        }
    }

    // Npgsql wirft bei „Server nicht erreichbar“, Timeout oder falschem Passwort eine DbException.
    // EF Core packt sie manchmal noch in eine InvalidOperationException („transient failure“) ein.
    // Das haben wir erst beim echten Start ohne Datenbank gesehen, der Mock-Test hat es nicht gezeigt.
    private static bool IstDatenbankWeg(Exception ex)
    {
        return ex is DbException || ex.InnerException is DbException;
    }
}
