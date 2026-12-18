using BandService.Api.Data;
using BandService.Api.Errors;
using BandService.Api.Repositories;
using BandService.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Controller, Service und Repository. Die Tests ersetzen das Repository durch eine Variante im Speicher.
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddScoped<BandsService>();
builder.Services.AddScoped<IBandsRepository, EfBandsRepository>();

// Datenbank. Die Verbindung steht in appsettings.json, das Passwort kommt aus den User Secrets (siehe Readme).
builder.Services.AddDbContext<BandDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("BandDb")));

// Jeder Fehler kommt im Format aus dem API-Contract zurück, nie mit Stacktrace.
builder.Services.AddExceptionHandler<ErrorHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    await CreateDatabaseIfMissing(app);
}

app.MapControllers();

app.Run();

// Legt die Tabelle an, wenn es sie noch nicht gibt. Läuft die Datenbank nicht, startet der Service trotzdem
// und GET /bands gibt 503 zurück.
static async Task CreateDatabaseIfMissing(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<BandDbContext>();
    try
    {
        await db.Database.EnsureCreatedAsync();
    }
    catch (Exception ex) when (ex is System.Data.Common.DbException or InvalidOperationException)
    {
        app.Logger.LogWarning(ex, "Die Datenbank ist nicht erreichbar. Der Service startet trotzdem.");
    }
}

// Damit die Tests den Service mit WebApplicationFactory<Program> starten können.
public partial class Program;
