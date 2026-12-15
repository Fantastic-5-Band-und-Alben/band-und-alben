# D2 – Branching-Strategie und Semantic Versioning

_Themenblock gemäss D1. Erste anwendbare Fassung: Woche 3 · Finale Fassung: Woche 9 (mit P4). Laufend anpassen, sobald CI, CD oder Reviews dazukommen._

> **Hinweis:** Die Diagramme sind von Claude generiert. 

## Kurzfassung für neue Teammitglieder

Wenn du neu im Team bist, reicht das hier für den Anfang:

1. Nimm eine Karte auf dem [Board](https://github.com/orgs/Fantastic-5-Band-und-Alben/projects/1) und erstell den Branch direkt aus der Karte.
2. Der Branch heisst `<bereich>/<task-nummer>-<kurz-beschreibung>`, zum Beispiel `p2/15-band-erfassen`.
3. Arbeite nur auf deinem Branch, nie direkt auf `main`.
4. Mach einen Pull Request und schreib unter „Was wurde gemacht?“, was du gemacht hast.
5. Eine andere Person reviewt, der Check muss grün sein, dann wird mit **Squash and merge** gemergt.
6. Änderst du Code in einem Service, erhöhst du im gleichen Pull Request die Version (siehe [Semantic Versioning](#semantic-versioning)).

## Branching-Strategie

### Gewählte Strategie

Wir arbeiten nach **GitHub Flow**. Es gibt nur einen dauerhaften Branch, `main`. Alles andere passiert auf kurzen Branches, die über einen Pull Request zurück nach `main` kommen.

Warum GitHub Flow:

- **GitFlow ist uns zu schwer.** Mit `develop`, `release` und `hotfix` hätten wir viel mehr Branches und mehr Merges. Für fünf Leute und eine Woche pro Sprint lohnt sich das nicht.
- **Trunk-Based ist noch zu früh.** Dafür bräuchten wir gute automatische Tests, die bei jedem Commit laufen. Die haben wir erst mit P2 und P3.
- **GitHub Flow passt genau dazwischen.** `main` ist geschützt, jede Änderung wird reviewt, und die Branches leben nur kurz. So bleiben die Merge-Konflikte klein.

Wenn unsere Tests und die Pipeline gut laufen, schauen wir, ob wir näher Richtung Trunk-Based gehen.

### Visualisierung

_Diagramm generiert von Claude (KI):_

```mermaid
gitGraph
    commit id: "Start"
    branch "p2/28-band-geruest"
    checkout "p2/28-band-geruest"
    commit id: "Gerüst"
    commit id: "Tests"
    checkout main
    merge "p2/28-band-geruest" id: "PR #28" tag: "band-service/v0.1.0"
    branch "p2/15-band-erfassen"
    checkout "p2/15-band-erfassen"
    commit id: "US1"
    checkout main
    branch "d2/branching"
    checkout "d2/branching"
    commit id: "Doku"
    checkout main
    merge "p2/15-band-erfassen" id: "PR #15" tag: "band-service/v0.2.0"
    merge "d2/branching" id: "PR Doku"
    branch "fix/80-leerer-name"
    checkout "fix/80-leerer-name"
    commit id: "Fix"
    checkout main
    merge "fix/80-leerer-name" id: "PR #80" tag: "band-service/v0.2.1"
```

So liest man das Bild: Jede Aufgabe bekommt einen eigenen Branch von `main`. Nach dem Review kommt sie über einen Pull Request zurück. Wenn sich Code geändert hat, bekommt `main` danach einen Tag mit der neuen Version. Die Doku-Änderung bekommt keine Version.

### Branch-Typen und Verwendungszweck

| Branch | Zweck | Erstellt von | Lebt wie lange | Merge nach |
|--------|-------|--------------|----------------|------------|
| `main` | Der aktuelle, funktionierende Stand. Von hier wird später deployt. | – | immer | – |
| `t1/` … `t4/` | Theorieaufträge | der Person mit der Karte | bis zur Abgabe, höchstens ein Sprint | `main` |
| `p1/` … `p4/` | Projektaufträge, also auch der Code für die Services | der Person mit der Karte | ein paar Tage, höchstens ein Sprint | `main` |
| `d1/` … `d5/` | Dokumentation (D2, D3 usw.) | der Person mit der Karte | ein paar Tage | `main` |
| `ci/` | Änderungen an GitHub Actions, Vorlagen und Regeln im Repo | der Person mit der Karte | ein paar Tage | `main` |
| `fix/` | Fehler beheben, die schon auf `main` sind | der Person, die den Fehler behebt | so kurz wie möglich | `main` |
| `hotfix/` | Ab P4: dringender Fehler, der schon deployt ist | der Person, die den Fehler behebt | Stunden | `main`, sofort deployen |

Es gibt keine Branches, die von einem anderen Arbeitsbranch abzweigen. Jeder Branch startet vom aktuellen `main`.

### Namenskonventionen

Aufbau: **`<bereich>/<task-nummer>-<kurz-beschreibung>`**

- **Bereich:** einer der Typen aus der Tabelle oben, zum Beispiel `t3`, `p2` oder `fix`.
- **Task-Nummer:** die Nummer der Karte auf dem Board. Daraus ergänzt unsere GitHub Action automatisch `Closes #Nummer` im Pull Request, und der Task wird beim Merge geschlossen.
- **Kurzbeschreibung:** ein paar Wörter, klein geschrieben, mit Bindestrichen. Keine Umlaute und keine Leerzeichen, also `ae`, `oe`, `ue` statt ä, ö, ü.

| Gut | Nicht gut | Warum nicht |
|-----|-----------|-------------|
| `p2/15-band-erfassen` | `band erfassen` | Kein Bereich, keine Nummer, Leerzeichen |
| `t3/55-thema-1-9` | `t3/thema-1-9` | Ohne Nummer wird der PR nicht mit dem Task verknüpft |
| `fix/80-leerer-name` | `Fix/80-Leerer_Name` | Gross geschrieben, Unterstrich |
| `p2/29-album-geruest` | `p2/29-album-gerüst` | Umlaute machen in Git und in Links Probleme |

### Erlaubte Merge-Wege und Reviews

- **Nach `main` kommt alles nur über einen Pull Request.** Direkt auf `main` pushen geht nicht, das verhindert unser Ruleset.
- **Eine andere Person reviewt und approvt.** Den eigenen Pull Request kann man nicht selbst approven.
- **Der Pflicht-Check muss grün sein.** Er prüft, ob „Was wurde gemacht?“ ausgefüllt ist und ob bei Abgaben der KI-Nachweis da ist. Ab P3 muss zusätzlich die Pipeline mit Build und Tests grün sein.
- **Wir mergen immer mit Squash and merge.** Alle Commits vom Branch werden zu einem Commit auf `main`, mit der PR-Nummer im Titel. So gehört auf `main` genau ein Commit zu einer Aufgabe, und man findet über die Nummer sofort den Pull Request und den Task. Die einzelnen Zwischencommits sieht man weiterhin im Pull Request auf GitHub.
- **Merge-Commit und Rebase nutzen wir nicht.** Bisher haben wir manchmal noch mit einem Merge-Commit gemergt. Ab jetzt gilt nur noch Squash, damit die Historie überall gleich aussieht.
- **Nach dem Merge wird der Branch gelöscht.** So sieht man nur die Branches, an denen gerade jemand arbeitet.

**Ausnahme bei kleinen Änderungen:** Manchmal ist eine Änderung so klein, dass ein voller Pull Request übertrieben ist, zum Beispiel ein Tippfehler. Dann setzt man das Label `kleine-änderung`, und der Pflicht-Check lässt den Pull Request durch. Ein Review braucht es trotzdem. Die Person, die approvt, schreibt im Kommentar kurz, warum die Ausnahme in Ordnung ist. Den Admin-Bypass nutzen wir nur noch im Notfall.

### Anwendungsbeispiele

**1. Theorieauftrag (so haben wir T3 gemacht)**
Ajna nimmt die Karte #55 „T3: Thema 1 und 9“ und erstellt daraus den Branch `t3/55-thema-1-9`. Sie schreibt ihre Themen, trägt den KI-Nachweis ein und öffnet einen Pull Request. Die Action ergänzt `Closes #55`. Nach dem Review wird mit Squash gemergt, und #55 geht auf Done. Weil kein Code dabei ist, gibt es keine neue Version.

**2. Neue Funktion im Code**
Leart baut US1 „Band erfassen“ im Band-Service auf dem Branch `p2/15-band-erfassen`. Weil eine neue Funktion dazukommt, erhöht er im gleichen Pull Request die Version von `0.1.0` auf `0.2.0`. Nach dem Merge bekommt `main` den Tag `band-service/v0.2.0`.

**3. Fehler beheben**
Rana merkt, dass man eine Band ohne Namen speichern kann. Sie erstellt eine Karte, zum Beispiel #80, und daraus den Branch `fix/80-leerer-name`. Nach dem Fix geht die Version von `0.2.0` auf `0.2.1`.

**4. Kleine Änderung**
Levin findet einen Tippfehler im Readme. Für so eine Kleinigkeit gibt es keine Karte, darum hat der Branch `d1/tippfehler-readme` auch keine Nummer. Die Action zeigt dann nur eine Warnung. Er öffnet den Pull Request und setzt das Label `kleine-änderung`. Jemand approvt mit einem kurzen Kommentar, dann wird gemergt.

**5. Die API ändert sich so, dass der andere Service kaputtgeht**
Wir benennen im Band-Service ein Feld um, das der Album-Service benutzt. Das ist eine inkompatible Änderung, also geht die Version auf die nächste Hauptversion, zum Beispiel von `1.3.0` auf `2.0.0`. Vorher passen wir den [API-Contract](API_Contract.md) an und sprechen uns mit dem Album-Team ab, damit beide Services gleichzeitig angepasst werden.

## Semantic Versioning

### Vorgehen

Wir versionieren nach [Semantic Versioning](https://semver.org/lang/de/): **`MAJOR.MINOR.PATCH`**, zum Beispiel `1.4.2`.

| Teil | Wann erhöhen | Beispiel bei uns |
|------|--------------|------------------|
| **MAJOR** | Die API ändert sich so, dass ein anderer Service oder Client nicht mehr funktioniert | Feld umbenannt, Endpoint entfernt |
| **MINOR** | Neue Funktion, die alte funktioniert weiter wie bisher | Neue User Story, neuer Endpoint, neues optionales Feld |
| **PATCH** | Fehler behoben, sonst ändert sich nichts | Validierung korrigiert, Absturz behoben |

_Diagramm generiert von Claude (KI):_

```mermaid
flowchart TD
    start["Ich ändere Code in einem Service"] --> q1{"Funktioniert der andere Service<br/>oder ein Client danach nicht mehr?"}
    q1 -->|ja| major["MAJOR erhöhen<br/>1.3.0 → 2.0.0"]
    q1 -->|nein| q2{"Kommt eine neue Funktion dazu?"}
    q2 -->|ja| minor["MINOR erhöhen<br/>1.3.0 → 1.4.0"]
    q2 -->|nein| patch["PATCH erhöhen<br/>1.3.0 → 1.3.1"]
```

Weitere Regeln:

- **Jeder Service hat seine eigene Version.** Der Band-Service und der Album-Service werden unabhängig voneinander veröffentlicht. Darum kann der Band-Service bei `1.2.0` sein und der Album-Service bei `1.0.3`.
- **Wir starten mit `0.1.0`.** Solange P2 nicht fertig ist, bleiben wir bei `0.x`. Das heisst nach Semantic Versioning: noch in Entwicklung, es kann sich noch alles ändern.
- **`1.0.0` ist P2 fertig.** Sobald US1 bis US3 mit Tests umgesetzt sind, ist das unsere „Applikation Version 1.0“.
- **Die Version steht im Projekt.** Beim Band-Service in der `.csproj` (`<Version>`), beim Album-Service in der `package.json` (`"version"`). So sieht man sie im Code und im Review.
- **Reine Doku-Änderungen bekommen keine Version.** Versioniert werden nur die Services.

### Zusammenhang mit der Branching-Strategie

- **Die Version wird auf dem Arbeitsbranch erhöht**, im gleichen Pull Request wie die Änderung. Die Person im Review prüft, ob die richtige Zahl erhöht wurde.
- **Eine Version gibt es nur auf `main`.** Nach dem Merge bekommt der Commit auf `main` einen Git-Tag mit dem Namen des Service: `band-service/v1.2.0` oder `album-service/v1.0.3`. Weil wir ein Monorepo haben, steht der Service im Tag, sonst wüsste man nicht, zu welchem Service die Version gehört.
- **Arbeitsbranches bekommen keine Version.** Was nicht auf `main` ist, wird nicht veröffentlicht.
- **Ein `fix/` oder `hotfix/` ist immer ein PATCH**, ausser die Korrektur ändert die API.
- **Bis P3b setzen wir den Tag von Hand.** Ab P3b übernimmt das die Pipeline: Sie liest die Version aus der `.csproj` oder der `package.json`, setzt den Tag und veröffentlicht das Docker-Image mit der gleichen Version, zum Beispiel `band-service:1.2.0`. So kann man beim Deployment eine bestimmte Version wählen und bei Problemen auf die vorherige zurück.

### Beispiele

So könnte der Band-Service über das Projekt wachsen:

| Version | Was ist passiert | Branch |
|---------|------------------|--------|
| `0.1.0` | Projektgerüst mit Testprojekt | `p2/28-band-geruest` |
| `0.2.0` | US1: Band erfassen | `p2/15-band-erfassen` |
| `0.2.1` | Fehler: Band ohne Namen konnte gespeichert werden | `fix/80-leerer-name` |
| `0.3.0` | US2: Alle Bands auslesen | `p2/16-bands-auslesen` |
| `1.0.0` | P2 fertig, Applikation Version 1.0 | `p2/18-version-1` |
| `1.1.0` | Neuer Endpoint: eine einzelne Band abrufen | `p4/…` |
| `2.0.0` | Feld `name` heisst neu `bandName`, der Album-Service muss angepasst werden | `p4/…` |

Von Hand setzt man den Tag nach dem Merge so:

```bash
git switch main
git pull
git tag band-service/v0.2.0
git push origin band-service/v0.2.0
```

## Änderungsverlauf

| Datum | Änderung | Grund |
|-------|----------|-------|
| 11.12.2026 | Erste anwendbare Fassung: GitHub Flow, Branch-Typen, Namenskonventionen, nur noch Squash, Label `kleine-änderung` statt Admin-Bypass, Semantic Versioning pro Service, Beispiele und Diagramme | Abgabe der ersten Fassung, Technologie ist entschieden |
| 04.12.2026 | Merge-Wege und Ausnahme bei kleinen Änderungen festgehalten | Bisher nur gelebt, nirgends aufgeschrieben |
