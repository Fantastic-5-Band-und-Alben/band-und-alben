# Applikation / Technologie

_Themenblock gemäss D1. Vom Team zu entscheiden und zu begründen – die Begründung muss im Fachgespräch verteidigt werden können._

> **Hinweis:** Die Sprachen haben wir im Team selbst festgelegt.  Die Architekturskizze ist ebenfalls von Claude generiert.

## Architektur

Wir bauen zwei Microservices, die wir wie zwei eigene Projekte behandeln. Jeder Service hat seine eigene Datenbank. Der Album-Service schaut nie direkt in die Datenbank der Bands, sondern fragt den Band-Service über seine API, ob es die Band gibt.

| Microservice | Ordner | User Stories | Sprache | Datenbank |
|--------------|--------|--------------|---------|-----------|
| Bands | [Code/band-service](../Code/band-service/Readme.md) | C# | PostgreSQL (eigene DB) |
| Alben | [Code/album-service](../Code/album-service/Readme.md) | TypeScript | PostgreSQL (eigene DB) |

_Skizze generiert von Claude (KI):_

```mermaid
flowchart LR
    client["Client<br/>(z. B. Postman, Tests)"]

    subgraph band["Band-Service · C# / ASP.NET Core"]
        bandApi["API Bands<br/>US1 erfassen · US2 auslesen"]
    end

    subgraph album["Album-Service · TypeScript / Express"]
        albumApi["API Alben<br/>US3 erfassen"]
    end

    bandDb[("PostgreSQL<br/>Bands")]
    albumDb[("PostgreSQL<br/>Alben")]

    client -->|"Band erfassen / auslesen"| bandApi
    client -->|"Album erfassen"| albumApi
    albumApi -->|"Gibt es die Band? (US2)"| bandApi
    bandApi --> bandDb
    albumApi --> albumDb
```

Die genauen Endpoints legen wir im [API-Contract](API_Contract.md) fest.

## Programmiersprache und Framework

| | Band-Service | Album-Service |
|---|---|---|
| **Wer** | Leon, Leart | Ajna, Levin, Rana |
| **Sprache** | C# | TypeScript |
| **Framework** | ASP.NET Core Web API (.NET 10, LTS) | Node.js mit Express |
| **Datenbank-Zugriff** | Entity Framework Core | Prisma |
| **API-Doku** | OpenAPI/Swagger (in .NET eingebaut) | swagger-ui-express |

**Entscheid:** Der Band-Service wird in C# geschrieben, der Album-Service in TypeScript.

**Begründung:** Jeder arbeitet in der Sprache, die er schon kennt. So können wir uns auf das konzentrieren, worum es im Modul eigentlich geht: Tests, CI und Deployment. Bei Microservices ist es normal, dass jeder Service seine eigene Technologie haben darf, solange die API klar ist. Dass wir dadurch zwei Pipelines brauchen, nehmen wir bewusst in Kauf (siehe Risiken).

Bei den Frameworks haben wir das genommen, was am meisten verbreitet ist. Dazu findet man am meisten Hilfe, und es braucht am wenigsten Einrichtung. ASP.NET Core bringt fast alles schon mit. Express ist sehr einfach und für eine kleine API völlig genug.

## Datenbank

| Kriterium | PostgreSQL | MongoDB |
|-----------|------------|---------|
| Cloud-Hosting | Neon, Supabase (gratis) oder Azure | MongoDB Atlas (gratis) |
| Lokale Entwicklung (Docker) | offizielles Image, einfach | offizielles Image, einfach |
| Passend zum Datenmodell | ja, ein Album gehört zu einer Band | geht auch, passt aber weniger gut |
| Unterstützt von EF Core und Prisma | ja, bei beiden | bei EF Core nur eingeschränkt |

**Entscheid:** PostgreSQL für beide Services, aber jeder Service bekommt seine eigene Datenbank.

**Begründung:** Unsere Daten sind einfach und haben eine klare Beziehung: Ein Album gehört zu einer Band. Das passt gut zu einer relationalen Datenbank. Wenn beide Services die gleiche Datenbank-Technik nutzen, müssen wir nur eine lernen, und in der CI und in Docker brauchen wir nur ein Image. Getrennte Datenbanken sind wichtig, weil die Services sonst nicht mehr unabhängig voneinander sind.

## Tests

| | Band-Service | Album-Service |
|---|---|---|
| **Unit-Tests** | xUnit | Vitest |
| **API-Tests** | `WebApplicationFactory` (in .NET dabei) | Supertest |

- **Unit-Tests:** Jede User Story bekommt Tests für den normalen Fall und für Fehlerfälle, zum Beispiel wenn ein Pflichtfeld fehlt.
- **Weitere Teststufen:** Beim Album-Service ersetzen wir den Band-Service in den Unit-Tests durch einen Mock. Zusätzlich planen wir einen Integrationstest, bei dem beide Services wirklich miteinander reden (#30).

## Weitere Werkzeuge

- **Docker:** Jeder Service bekommt ein Dockerfile. Mit einem `docker-compose.yml` starten wir beide Services mit ihren Datenbanken auf einmal. Das brauchen wir spätestens für das Deployment in P4.
- **GitHub Actions:** Jeder Service bekommt einen eigenen Job mit einem Pfadfilter. Eine Änderung im Album-Service baut und testet also nur den Album-Service.

## Risiken

| Risiko | Was wir dagegen tun |
|--------|---------------------|
| **Zwei Sprachen heisst doppelter Aufwand.** Wir brauchen zwei Pipelines, zwei Arten von Tests und zwei Dockerfiles. | Wir haben uns trotzdem dafür entschieden, weil jeder in seiner Sprache schneller ist. Die Pipeline bauen wir einmal sauber auf und übernehmen den Aufbau dann für den zweiten Service. |
| **Der Album-Service hängt vom Band-Service ab.** Wenn der Band-Service nicht läuft, kann man keine Alben speichern. | Der Album-Service gibt dann eine klare Fehlermeldung zurück, statt abzustürzen. In den Unit-Tests nutzen wir einen Mock, damit die Tests auch ohne Band-Service laufen. |
| **Die Services passen nicht zusammen.** Wenn jedes Team die API anders versteht, funktioniert die Abfrage der Band nicht. | Zuerst legen wir den API-Contract fest (#27), erst dann fangen wir mit dem Code an. |
| **Neue Werkzeuge.** Nicht alle kennen EF Core, Prisma oder Vitest. | Wir bauen das Projektgerüst früh (#28, #29) und helfen uns gegenseitig. |
| **Gratis-Datenbanken in der Cloud haben Grenzen.** Sie schlafen zum Beispiel ein oder haben wenig Speicher. | Wir entwickeln und testen lokal mit Docker. Die Cloud brauchen wir erst beim Deployment. |
| **Im Fachgespräch müssen alle beide Services erklären können.** Durch die Aufteilung kennt jeder vor allem seinen eigenen Service. | Reviews machen wir über Kreuz: Jemand vom C#-Team reviewt TypeScript und umgekehrt. |
