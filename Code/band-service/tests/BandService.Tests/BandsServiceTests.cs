using BandService.Api.Dtos;
using BandService.Api.Services;

namespace BandService.Tests;

/// <summary>
/// Unit Tests für die Logik von US2, direkt am Service, ohne HTTP und ohne Datenbank.
/// </summary>
public class BandsServiceTests
{
    private readonly InMemoryBandsRepository _repository = new();
    private readonly BandsService _service;

    public BandsServiceTests()
    {
        _service = new BandsService(_repository);
    }

    /// <summary>
    /// Die Bands kommen nach Name sortiert zurück, egal in welcher Reihenfolge sie gespeichert sind.
    /// Erwartet: alphabetisch.
    /// </summary>
    [Fact]
    public async Task GetAll_SortiertNachName()
    {
        _repository.Bands.Add(TestBands.MitName("Zebra"));
        _repository.Bands.Add(TestBands.MitName("Abba"));
        _repository.Bands.Add(TestBands.MitName("Metallica"));

        var result = await _service.GetAllAsync(CancellationToken.None);

        Assert.Equal(["Abba", "Metallica", "Zebra"], result.Bands.Select(b => b.Name));
    }

    /// <summary>
    /// Gibt es noch keine Bands, ist das kein Fehler.
    /// Erwartet: count 0, leere Liste und die Meldung „Es sind noch keine Bands erfasst.“
    /// </summary>
    [Fact]
    public async Task GetAll_OhneBands_GibtLeereListeMitMeldung()
    {
        var result = await _service.GetAllAsync(CancellationToken.None);

        Assert.Equal(0, result.Count);
        Assert.Empty(result.Bands);
        Assert.Equal("Es sind noch keine Bands erfasst.", result.Message);
    }

    /// <summary>
    /// Eine Band ohne Auflösungsdatum ist aktiv.
    /// Erwartet: status „aktiv“.
    /// </summary>
    [Fact]
    public async Task GetAll_BandOhneAufloesungsdatum_IstAktiv()
    {
        _repository.Bands.Add(TestBands.GhostDx());

        var result = await _service.GetAllAsync(CancellationToken.None);

        Assert.Equal(BandResponse.Aktiv, Assert.Single(result.Bands).Status);
    }

    /// <summary>
    /// Eine Band mit Auflösungsdatum ist aufgelöst.
    /// Erwartet: status „aufgelöst“.
    /// </summary>
    [Fact]
    public async Task GetAll_BandMitAufloesungsdatum_IstAufgeloest()
    {
        _repository.Bands.Add(TestBands.TheOldOnes());

        var result = await _service.GetAllAsync(CancellationToken.None);

        Assert.Equal(BandResponse.Aufgeloest, Assert.Single(result.Bands).Status);
    }
}
