# Album-Service

## Aufbau

Der Album-Service verwendet Node.js mit TypeScript und Express. Prisma ist für den Datenbankzugriff vorgesehen, Vitest und Supertest werden für die Tests verwendet.

Eine Anfrage läuft später so: **Route → Service → Repository → Datenbank**.

- `src/routes`: Routen der API
- `src/services`: Logik des Album-Service
- `src/repository`: Schnittstelle zur Datenbank und Platz für den Band-Client
- `src/model`: Platz für das Album-Datenmodell
- `prisma`: Vorbereitung für den Datenbankzugriff
- `compose.yaml`: lokale PostgreSQL-Datenbank
- `tests`: Tests mit Vitest und Supertest

## Lokal starten

Benötigt wird Node.js 20 oder neuer.

```powershell
cd Code/album-service
npm install
Copy-Item .env.example .env
docker compose up -d
npm start
```

Der Service läuft danach unter <http://localhost:3000>. Mit <http://localhost:3000/health> kann geprüft werden, ob er gestartet ist.

Die PostgreSQL-Datenbank läuft in Docker auf Port `5433`. Sie kann mit diesem Befehl beendet werden:

```powershell
docker compose down
```

Die gespeicherten Daten bleiben im Docker-Volume `album-data` erhalten.

Die Tests werden so gestartet:

```powershell
npm test
```
