using System.Net;
using System.Text.Json;
using BandService.Api.Repositories;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace BandService.Tests;

/// <summary>
/// Tests über HTTP: Der ganze Service läuft im Speicher (WebApplicationFactory),
/// nur das Repository ist durch die Variante im Speicher ersetzt. Keine echte Datenbank.
/// </summary>
public class BandsApiTests : IDisposable
{
    private readonly InMemoryBandsRepository _repository = new();
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public BandsApiTests()
    {
        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            // „Testing“ statt „Development“: so wird beim Start keine Datenbank angelegt.
            builder.UseEnvironment("Testing");
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<IBandsRepository>();
                services.AddSingleton<IBandsRepository>(_repository);
            });
        });
        _client = _factory.CreateClient();
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    /// <summary>
    /// Mit Bands in der Datenbank kommt die Liste zurück.
    /// Erwartet: 200, count 2 und die erste Band mit Name und Status.
    /// </summary>
    [Fact]
    public async Task GetBands_MitBands_Gibt200()
    {
        _repository.Bands.Add(TestBands.TheOldOnes());
        _repository.Bands.Add(TestBands.GhostDx());

        var response = await _client.GetAsync("/bands");
        var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement;

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2, body.GetProperty("count").GetInt32());
        Assert.Equal("Ghost DX", body.GetProperty("bands")[0].GetProperty("name").GetString());
        Assert.Equal("aktiv", body.GetProperty("bands")[0].GetProperty("status").GetString());
    }

    /// <summary>
    /// Ohne Bands ist es trotzdem kein Fehler.
    /// Erwartet: 200 mit count 0 und der Meldung „Es sind noch keine Bands erfasst.“
    /// </summary>
    [Fact]
    public async Task GetBands_OhneBands_Gibt200MitMeldung()
    {
        var response = await _client.GetAsync("/bands");
        var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement;

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(0, body.GetProperty("count").GetInt32());
        Assert.Equal("Es sind noch keine Bands erfasst.", body.GetProperty("message").GetString());
    }
}
