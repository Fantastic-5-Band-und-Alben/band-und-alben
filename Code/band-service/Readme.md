# Band-Service

Microservice 1: Verwaltung von Bands – [US1 Band erfassen, US2 Alle Bands auslesen](../../Dokumentation/User_Stories.md#microservice-1-verwaltung-von-bands).

ASP.NET Core Web API mit .NET 10, Datenbank PostgreSQL über Entity Framework Core, Tests mit xUnit. Was genau rein- und rausgeht, steht im [API-Contract](../../Dokumentation/API_Contract.md#band-service).

Aktuelle Version: steht in [`BandService.Api.csproj`](src/BandService.Api/BandService.Api.csproj) unter `<Version>`.

## Endpoints

| Methode | Pfad | User Story | Stand |
|---------|------|------------|-------|
| `POST` | `/bands` | US1 Band erfassen | offen (Leart, #15) |
| `GET` | `/bands` | US2 Alle Bands auslesen | fertig |

## Aufbau

```
band-service/
├── BandService.slnx
├── src/BandService.Api/
│   ├── Controllers/    nimmt die Anfrage an und gibt die Antwort zurück
│   ├── Services/       die eigentliche Logik (sortieren, Status, Meldung)
│   ├── Repositories/   Zugriff auf die Datenbank, mit Interface
│   ├── Data/           EF Core (DbContext)
│   ├── Models/         die Band, wie sie gespeichert wird
│   ├── Dtos/           die Band, wie sie in der Antwort steht
│   └── Errors/         Fehlerformat aus dem Contract, 503 und 500
└── tests/BandService.Tests/
```

Eine Anfrage läuft so: **Controller → Service → Repository → Datenbank**.

Das Repository hat ein Interface (`IBandsRepository`). In den Tests setzen wir dafür `InMemoryBandsRepository` ein, das die Bands nur im Speicher hat. So brauchen die Tests keine Datenbank.

Fehler fängt der `ErrorHandler` an einer Stelle ab. Ist die Datenbank weg, gibt es `503` mit `DATABASE_UNAVAILABLE`, bei allem anderen `500` mit `INTERNAL_ERROR`. Der Stacktrace kommt nur ins Log, nie in die Antwort.

## Lokal starten

Du brauchst das [.NET 10 SDK](https://dotnet.microsoft.com/download) und für die Datenbank [Docker](https://www.docker.com/).

1. Datenbank starten. Das Passwort wählst du selbst, es kommt nicht ins Repo:

   ```
   docker run --name band-db -e POSTGRES_PASSWORD=<dein-passwort> -e POSTGRES_DB=bands -p 5432:5432 -d postgres:17
   ```

2. Die Verbindung mit Passwort einmal in den User Secrets speichern. Die liegen nur auf deinem Laptop, nicht im Repo:

   ```
   cd Code/band-service
   dotnet user-secrets set "ConnectionStrings:BandDb" "Host=localhost;Port=5432;Database=bands;Username=postgres;Password=<dein-passwort>" --project src/BandService.Api
   ```

3. Service starten:

   ```
   dotnet run --project src/BandService.Api
   ```

4. Ausprobieren: <http://localhost:5000/bands> im Browser öffnen oder die Datei [`BandService.Api.http`](src/BandService.Api/BandService.Api.http) benutzen.

Beim ersten Start legt der Service die Tabelle `bands` selbst an. Läuft die Datenbank nicht, startet er trotzdem, und `GET /bands` gibt `503` zurück. So kann man den Fehlerfall auch von Hand ausprobieren.

## Tests ausführen

```
cd Code/band-service
dotnet test
```

Die Tests brauchen weder Datenbank noch Docker. Für den Pull Request die Ausgabe kopieren, zum Beispiel mit mehr Details:

```
dotnet test --logger "console;verbosity=normal"
```

| Testklasse | Was wird geprüft |
|------------|------------------|
| `BandsServiceTests` | Logik von US2 direkt am Service: Sortierung, Anzahl, Meldung, Status |
| `BandsApiTests` | Der ganze Service über HTTP: Antwort wie im Contract, `200`, `503`, `500` |
| `EfBandsRepositoryTests` | Das echte Repository macht aus „Datenbank weg“ unseren eigenen Fehler |

Über jedem Test steht als Kommentar, was geprüft wird und was erwartet wird.
