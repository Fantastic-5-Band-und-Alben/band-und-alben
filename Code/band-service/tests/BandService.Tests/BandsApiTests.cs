using System.Net;
using System.Text.Json;
using BandService.Api.Errors;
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

    private async Task<(HttpStatusCode Status, JsonElement Body)> GetBands()
    {
        var response = await _client.GetAsync("/bands");
        var json = await response.Content.ReadAsStringAsync();
        return (response.StatusCode, JsonDocument.Parse(json).RootElement);
    }

    /// <summary>
    /// Beispieltest aus dem Gerüst: Der Service startet und /bands antwortet.
    /// Erwartet: 200 und JSON.
    /// </summary>
    [Fact]
    public async Task ServiceStartet_UndBandsAntwortet()
    {
        var response = await _client.GetAsync("/bands");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
    }

    /// <summary>
    /// Mit Bands in der Datenbank sieht die Antwort genau so aus wie das Beispiel im API-Contract.
    /// Erwartet: 200, count 2, message null, Felder in camelCase, Datum als YYYY-MM-DD, richtiger Status.
    /// </summary>
    [Fact]
    public async Task GetBands_MitBands_Gibt200WieImContract()
    {
        _repository.Bands.Add(TestBands.TheOldOnes());
        _repository.Bands.Add(TestBands.GhostDx());

        var (status, body) = await GetBands();

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Equal(2, body.GetProperty("count").GetInt32());
        Assert.Equal(JsonValueKind.Null, body.GetProperty("message").ValueKind);

        var ghost = body.GetProperty("bands")[0];
        Assert.Equal("3f2b8c1e-5d4a-4e7b-9a10-2c6f1e8d7b42", ghost.GetProperty("id").GetString());
        Assert.Equal("Ghost DX", ghost.GetProperty("name").GetString());
        Assert.Equal("Nu Metal", ghost.GetProperty("genre").GetString());
        Assert.Equal("2021-05-15", ghost.GetProperty("foundedOn").GetString());
        Assert.Equal(5, ghost.GetProperty("memberCount").GetInt32());
        Assert.Equal(JsonValueKind.Null, ghost.GetProperty("dissolvedOn").ValueKind);
        Assert.Equal("aktiv", ghost.GetProperty("status").GetString());

        var oldOnes = body.GetProperty("bands")[1];
        Assert.Equal("The Old Ones", oldOnes.GetProperty("name").GetString());
        Assert.Equal("2015-10-31", oldOnes.GetProperty("dissolvedOn").GetString());
        Assert.Equal("aufgelöst", oldOnes.GetProperty("status").GetString());
    }

    /// <summary>
    /// Ohne Bands ist es trotzdem kein Fehler.
    /// Erwartet: 200 mit count 0, leerer Liste und der Meldung „Es sind noch keine Bands erfasst.“
    /// </summary>
    [Fact]
    public async Task GetBands_OhneBands_Gibt200MitMeldung()
    {
        var (status, body) = await GetBands();

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.Equal(0, body.GetProperty("count").GetInt32());
        Assert.Equal("Es sind noch keine Bands erfasst.", body.GetProperty("message").GetString());
        Assert.Equal(0, body.GetProperty("bands").GetArrayLength());
    }

    /// <summary>
    /// Ist die Datenbank nicht erreichbar, kommt eine klare Fehlermeldung statt eines Absturzes.
    /// Erwartet: 503 mit DATABASE_UNAVAILABLE und ohne details.
    /// </summary>
    [Fact]
    public async Task GetBands_DatenbankWeg_Gibt503()
    {
        _repository.FehlerBeimLesen = new DatabaseUnavailableException(new TimeoutException());

        var (status, body) = await GetBands();

        Assert.Equal(HttpStatusCode.ServiceUnavailable, status);
        Assert.Equal("DATABASE_UNAVAILABLE", body.GetProperty("error").GetString());
        Assert.False(string.IsNullOrWhiteSpace(body.GetProperty("message").GetString()));
        Assert.False(body.TryGetProperty("details", out _));
    }

    /// <summary>
    /// Bei einem Fehler, mit dem niemand gerechnet hat, verrät die Antwort nichts über den Code.
    /// Erwartet: 500 mit INTERNAL_ERROR, der festen Meldung und ohne den Text der Exception.
    /// </summary>
    [Fact]
    public async Task GetBands_UnerwarteterFehler_Gibt500OhneDetails()
    {
        _repository.FehlerBeimLesen = new InvalidOperationException("geheimer Stacktrace-Text");

        var response = await _client.GetAsync("/bands");
        var json = await response.Content.ReadAsStringAsync();
        var body = JsonDocument.Parse(json).RootElement;

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal("INTERNAL_ERROR", body.GetProperty("error").GetString());
        Assert.Equal("Es ist ein unerwarteter Fehler aufgetreten.", body.GetProperty("message").GetString());
        Assert.DoesNotContain("geheimer", json);
    }
}
