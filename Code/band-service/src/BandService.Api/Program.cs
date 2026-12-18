using BandService.Api.Data;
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

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // Legt die Tabelle an, wenn es sie noch nicht gibt.
    using var scope = app.Services.CreateScope();
    scope.ServiceProvider.GetRequiredService<BandDbContext>().Database.EnsureCreated();
}

app.MapControllers();

app.Run();

// Damit die Tests den Service mit WebApplicationFactory<Program> starten können.
public partial class Program;
