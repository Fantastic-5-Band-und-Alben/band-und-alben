# Band-Service

Microservice 1: Verwaltung von Bands – [US1 Band erfassen, US2 Alle Bands auslesen](../../Dokumentation/User_Stories.md#microservice-1-verwaltung-von-bands).

ASP.NET Core Web API mit .NET 10, Datenbank PostgreSQL über Entity Framework Core, Tests mit xUnit. Was genau rein- und rausgeht, steht im [API-Contract](../../Dokumentation/API_Contract.md#band-service).

## Endpoints

| Methode | Pfad | User Story |
|---------|------|------------|
| `POST` | `/bands` | US1 Band erfassen (Leart, #15) |
| `GET` | `/bands` | US2 Alle Bands auslesen |

## Aufbau

Eine Anfrage läuft so: **Controller → Service → Repository → Datenbank**. Das Repository hat ein Interface (`IBandsRepository`), damit die Tests es durch eine Variante im Speicher ersetzen können.

## Lokal starten

Du brauchst das .NET 10 SDK und Docker für die Datenbank.

```
docker run --name band-db -e POSTGRES_PASSWORD=<dein-passwort> -e POSTGRES_DB=bands -p 5432:5432 -d postgres:17
cd Code/band-service
dotnet user-secrets set "ConnectionStrings:BandDb" "Host=localhost;Port=5432;Database=bands;Username=postgres;Password=<dein-passwort>" --project src/BandService.Api
dotnet run --project src/BandService.Api
```

Danach <http://localhost:5000/bands> öffnen. Das Passwort steht nur in den User Secrets auf deinem Laptop, nicht im Repo.

## Tests ausführen

```
cd Code/band-service
dotnet test
```

Die Tests brauchen keine Datenbank.
