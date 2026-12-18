using BandService.Api.Data;
using BandService.Api.Errors;
using BandService.Api.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BandService.Tests;

/// <summary>
/// Tests für das echte Repository. Es läuft keine Datenbank, wir zeigen absichtlich auf einen Port,
/// auf dem nichts läuft. So prüfen wir, dass aus „Datenbank weg“ wirklich unser eigener Fehler wird.
/// </summary>
public class EfBandsRepositoryTests
{
    /// <summary>
    /// Ist die Datenbank nicht erreichbar, wirft das Repository eine DatabaseUnavailableException
    /// und nicht den Fehler von Npgsql oder EF Core. Nur so wird daraus später 503 und nicht 500.
    /// Erwartet: DatabaseUnavailableException.
    /// </summary>
    [Fact]
    public async Task GetAll_DatenbankNichtErreichbar_WirftDatabaseUnavailable()
    {
        var options = new DbContextOptionsBuilder<BandDbContext>()
            .UseNpgsql("Host=127.0.0.1;Port=1;Database=bands;Username=test;Timeout=2")
            .Options;
        using var db = new BandDbContext(options);
        var repository = new EfBandsRepository(db);

        await Assert.ThrowsAsync<DatabaseUnavailableException>(
            () => repository.GetAllAsync(CancellationToken.None));
    }
}
