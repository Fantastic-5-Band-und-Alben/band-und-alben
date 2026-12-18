# API-Contract

Hier steht, wie die beiden Services aussehen und miteinander reden. Wir legen das gemeinsam fest (#27), bevor programmiert wird. Danach ändern wir es nur nach Absprache.

## Kurz erklärt

- Der **Band-Service** hat zwei Endpoints: Band erfassen (US1) und alle Bands auslesen (US2).
- Der **Album-Service** hat einen Endpoint: Album erfassen (US3).
- Bevor ein Album gespeichert wird, fragt der Album-Service beim Band-Service nach, ob es die Band gibt. Er schaut nie direkt in die Datenbank der Bands.

| Service | Lokal erreichbar unter | Methode und Pfad | User Story |
|---------|------------------------|------------------|------------|
| Band-Service | `http://localhost:5000` | `POST /bands` | US1 |
| Band-Service | `http://localhost:5000` | `GET /bands` | US2 |
| Album-Service | `http://localhost:3000` | `POST /albums` | US3 |

## Gemeinsame Regeln

Damit beide Teams gleich arbeiten, gelten für beide Services dieselben Regeln.

- **Format:** Alles ist JSON. Die Feldnamen sind englisch und in camelCase, zum Beispiel `memberCount`.
- **Datum:** Immer `YYYY-MM-DD`, zum Beispiel `2021-05-15`. In den User Stories steht „15.05.2021“. So tippt es der Administrator ein, aber über die API schicken wir das internationale Format. Das verstehen C# und TypeScript ohne Umwege, und es gibt keine Verwechslung zwischen Tag und Monat.
- **ID:** Jede Band und jedes Album bekommt beim Speichern automatisch eine UUID, zum Beispiel `3f2b8c1e-5d4a-4e7b-9a10-2c6f1e8d7b42`. Man kann sie nicht selbst mitschicken.
- **Preis:** Eine Zahl in CHF mit höchstens zwei Stellen nach dem Komma, zum Beispiel `24.90`.
- **Meldungen:** Fehlermeldungen sind auf Deutsch und sagen, was man ändern muss. Also nicht „invalid input“, sondern „Das Auflösungsdatum muss nach dem Gründungsdatum liegen.“

### Aufbau einer Fehlermeldung

Jeder Fehler sieht bei beiden Services gleich aus. So kann der Album-Service die Fehler vom Band-Service lesen, und die Tests prüfen überall dasselbe.

```json
{
  "error": "VALIDATION_ERROR",
  "message": "Die Eingabe ist ungültig.",
  "details": [
    { "field": "dissolvedOn", "message": "Das Auflösungsdatum muss nach dem Gründungsdatum liegen." }
  ]
}
```

- `error`: ein fester Code, auf den man im Code und in den Tests prüfen kann
- `message`: ein Satz für den Menschen
- `details`: nur bei Eingabefehlern, ein Eintrag pro falsches Feld

### Statuscodes

| Code | Wann | `error` |
|------|------|---------|
| `200` | Abfrage hat geklappt | – |
| `201` | Etwas wurde neu gespeichert | – |
| `400` | Die Eingabe ist falsch, zum Beispiel ein Pflichtfeld fehlt | `VALIDATION_ERROR`, `INVALID_JSON`, `BAND_NOT_FOUND` |
| `503` | Etwas, das wir brauchen, ist nicht erreichbar (Datenbank oder Band-Service) | `DATABASE_UNAVAILABLE`, `BAND_SERVICE_UNAVAILABLE` |
| `500` | Ein Fehler, mit dem niemand gerechnet hat | `INTERNAL_ERROR` |

Bei `500` steht in `message` nur „Es ist ein unerwarteter Fehler aufgetreten.“ Details wie Stacktraces gehören ins Log, nicht in die Antwort.

## Band-Service

### US1 – Band erfassen

`POST /bands`

**Was man schickt**

| Feld | Typ | Pflicht | Regel |
|------|-----|---------|-------|
| `name` | Text | ja | 1–100 Zeichen, nicht nur Leerzeichen |
| `genre` | Text | ja | 1–50 Zeichen |
| `foundedOn` | Datum | ja | nicht in der Zukunft |
| `memberCount` | ganze Zahl | ja | mindestens 1 |
| `dissolvedOn` | Datum oder `null` | nein | nach `foundedOn` und nicht in der Zukunft. Fehlt es oder ist es `null`, ist die Band aktiv. |

```json
{
  "name": "Ghost DX",
  "genre": "Nu Metal",
  "foundedOn": "2021-05-15",
  "memberCount": 5,
  "dissolvedOn": null
}
```

**Antwort bei Erfolg:** `201`, mit der gespeicherten Band. Die ID und den Status setzt der Service selbst.

```json
{
  "id": "3f2b8c1e-5d4a-4e7b-9a10-2c6f1e8d7b42",
  "name": "Ghost DX",
  "genre": "Nu Metal",
  "foundedOn": "2021-05-15",
  "memberCount": 5,
  "dissolvedOn": null,
  "status": "aktiv"
}
```

`status` ist `aktiv`, wenn `dissolvedOn` leer ist, sonst `aufgelöst`. Gespeichert wird der Status nicht, er wird jedes Mal aus `dissolvedOn` berechnet.

**Fehlerfälle**

| Fall | Code | `error` | Beispiel für die Meldung im Feld |
|------|------|---------|----------------------------------|
| Name fehlt oder ist leer | `400` | `VALIDATION_ERROR` | „Der Name ist ein Pflichtfeld.“ |
| Anzahl Mitglieder ist 0 oder negativ | `400` | `VALIDATION_ERROR` | „Eine Band hat mindestens ein Mitglied.“ |
| Datum im falschen Format, z. B. `15.05.2021` | `400` | `VALIDATION_ERROR` | „Das Datum muss im Format YYYY-MM-DD sein.“ |
| Auflösungsdatum vor dem Gründungsdatum | `400` | `VALIDATION_ERROR` | „Das Auflösungsdatum muss nach dem Gründungsdatum liegen.“ |
| Gründungsdatum in der Zukunft | `400` | `VALIDATION_ERROR` | „Das Gründungsdatum darf nicht in der Zukunft liegen.“ |
| Der Body ist kein gültiges JSON | `400` | `INVALID_JSON` | – |
| Datenbank nicht erreichbar | `503` | `DATABASE_UNAVAILABLE` | – |

Sind mehrere Felder falsch, kommen alle auf einmal in `details`. So muss der Administrator nicht fünfmal neu schicken.

### US2 – Alle Bands auslesen

`GET /bands`

**Antwort bei Erfolg:** `200`, alle Bands nach Name sortiert. Jede Band hat alle Felder wie bei US1, auch die ID und den Status.

```json
{
  "count": 2,
  "message": null,
  "bands": [
    {
      "id": "3f2b8c1e-5d4a-4e7b-9a10-2c6f1e8d7b42",
      "name": "Ghost DX",
      "genre": "Nu Metal",
      "foundedOn": "2021-05-15",
      "memberCount": 5,
      "dissolvedOn": null,
      "status": "aktiv"
    },
    {
      "id": "9c1d2e3f-4a5b-4c6d-8e7f-0a1b2c3d4e5f",
      "name": "The Old Ones",
      "genre": "Rock",
      "foundedOn": "1998-03-01",
      "memberCount": 4,
      "dissolvedOn": "2015-10-31",
      "status": "aufgelöst"
    }
  ]
}
```

**Noch keine Bands:** Auch `200`, mit leerer Liste und einer Meldung. Das ist kein Fehler, es gibt einfach noch nichts.

```json
{
  "count": 0,
  "message": "Es sind noch keine Bands erfasst.",
  "bands": []
}
```

**Fehlerfälle**

| Fall | Code | `error` |
|------|------|---------|
| Datenbank nicht erreichbar | `503` | `DATABASE_UNAVAILABLE` |
| Unerwarteter Fehler | `500` | `INTERNAL_ERROR` |

**Viele Bands:** In der Version 1.0 geben wir alle Bands auf einmal zurück. Wird das zu langsam, kommt später eine Seitenaufteilung dazu, zum Beispiel `GET /bands?page=2`. Das wäre eine neue Funktion, also eine neue MINOR-Version (siehe [D2](Branching_Strategie.md#semantic-versioning)).

## Album-Service

### US3 – Album erfassen

`POST /albums`

**Was man schickt**

| Feld | Typ | Pflicht | Regel |
|------|-----|---------|-------|
| `title` | Text | ja | 1–200 Zeichen |
| `releaseDate` | Datum | ja | Format `YYYY-MM-DD` |
| `bandId` | UUID | ja | Die Band muss es im Band-Service geben |
| `label` | Text | ja | 1–100 Zeichen |
| `price` | Zahl | ja | grösser als 0, höchstens zwei Stellen nach dem Komma |

```json
{
  "title": "School Rocks",
  "releaseDate": "2024-06-21",
  "bandId": "3f2b8c1e-5d4a-4e7b-9a10-2c6f1e8d7b42",
  "label": "Zurich Musics AG",
  "price": 24.90
}
```

**Antwort bei Erfolg:** `201`, mit dem gespeicherten Album und dem Namen der Band. So sieht man direkt, zu welcher Band das Album gehört.

```json
{
  "id": "7a8b9c0d-1e2f-4a3b-8c4d-5e6f7a8b9c0d",
  "title": "School Rocks",
  "releaseDate": "2024-06-21",
  "label": "Zurich Musics AG",
  "price": 24.90,
  "band": {
    "id": "3f2b8c1e-5d4a-4e7b-9a10-2c6f1e8d7b42",
    "name": "Ghost DX"
  }
}
```

**Fehlerfälle**

| Fall | Code | `error` | Beispiel für die Meldung |
|------|------|---------|--------------------------|
| Titel, Label oder Datum fehlt | `400` | `VALIDATION_ERROR` | „Der Titel ist ein Pflichtfeld.“ |
| Preis ist 0 oder negativ | `400` | `VALIDATION_ERROR` | „Der Preis muss grösser als 0 sein.“ |
| `bandId` ist keine gültige UUID | `400` | `VALIDATION_ERROR` | „Die Band-ID hat ein ungültiges Format.“ |
| Die Band gibt es nicht | `400` | `BAND_NOT_FOUND` | „Es gibt keine Band mit dieser ID.“ |
| Band-Service nicht erreichbar | `503` | `BAND_SERVICE_UNAVAILABLE` | „Der Band-Service ist gerade nicht erreichbar. Bitte später nochmals versuchen.“ |
| Datenbank nicht erreichbar | `503` | `DATABASE_UNAVAILABLE` | – |

Zuerst prüft der Album-Service die eigenen Felder. Erst wenn die stimmen, fragt er beim Band-Service nach. So gibt es keinen unnötigen Aufruf, wenn sowieso etwas fehlt.

## Wie der Album-Service die Band prüft

Das ist der Teil, an dem die beiden Services zusammenhängen (#80).

1. Der Album-Service ruft `GET {BAND_SERVICE_URL}/bands` auf, also den Endpoint von US2.
2. Er sucht in der Liste nach der `bandId`.
3. Danach gibt es drei Fälle:

| Fall | Was der Album-Service macht |
|------|------------------------------|
| Band gefunden | Album speichern, Antwort `201` |
| Band nicht in der Liste | Nichts speichern, Antwort `400` mit `BAND_NOT_FOUND` |
| Band-Service antwortet nicht innert 3 Sekunden, ist nicht erreichbar oder gibt `5xx` zurück | Nichts speichern, Antwort `503` mit `BAND_SERVICE_UNAVAILABLE` |

- Die Adresse steht in der Umgebungsvariable `BAND_SERVICE_URL`, lokal `http://localhost:5000`. Fest im Code steht sie nicht, weil sie beim Deployment anders ist.
- **In den Unit Tests** wird der Band-Service durch einen Mock ersetzt. So laufen die Tests ohne Band-Service.
- **Im Integrationstest** (#30) reden die beiden Services wirklich miteinander.

**Warum die ganze Liste?** Die Vorgabe sagt, dass US3 den Endpoint von US2 benutzt. US2 liefert aber nur alle Bands auf einmal. Bei wenigen Bands ist das kein Problem. Bei sehr vielen Bands wäre ein eigener Endpoint `GET /bands/{id}` schneller. Den haben wir im Epic (#24) schon als mögliche Erweiterung.

