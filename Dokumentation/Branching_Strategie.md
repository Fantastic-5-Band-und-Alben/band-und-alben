# D2 – Branching-Strategie und Semantic Versioning

_Themenblock gemäss D1. Erste anwendbare Fassung: Woche 3 · Finale Fassung: Woche 9 (mit P4). Laufend anpassen, sobald CI, CD oder Reviews dazukommen._

## Branching-Strategie

### Gewählte Strategie

…

### Visualisierung

_Diagramm einfügen (z.B. Mermaid oder Bild)._

### Branch-Typen und Verwendungszweck

| Branch | Zweck | Erstellt von | Merge nach |
|--------|-------|--------------|------------|
| `main` | | | |
| | | | |

### Namenskonventionen

…

### Erlaubte Merge-Wege und Reviews

- Nach `main` kommt alles nur über einen Pull Request. Eine andere Person reviewt und approved, und der Pflicht-Check muss grün sein.
- **Squash and merge** nehmen wir zum Beispiel bei Doku-Änderungen. Alle Commits vom Branch werden zu einem Commit auf `main`, so bleibt die Historie übersichtlich.
- _Welche Strategie wir bei Code-Änderungen nehmen, ist noch offen. Das entscheiden wir mit P2._

**Ausnahme bei kleinen Änderungen:** Manchmal ist eine Änderung so klein, dass sie nicht alle Anforderungen an den Pull Request erfüllen kann, zum Beispiel ein Tippfehler ohne Zeitlog-Eintrag. Dann schreibt die Person, die approved, im Kommentar beim Approve, warum die Ausnahme in Ordnung ist. Weil der Pflicht-Check rot bleibt, kann nur ein Admin mergen (Bypass).

### Anwendungsbeispiele

…

## Semantic Versioning

### Vorgehen

…

### Zusammenhang mit der Branching-Strategie

…

### Beispiele

…

## Änderungsverlauf

| Datum | Änderung | Grund |
|-------|----------|-------|
| 04.12.2026 | Merge-Wege und Ausnahme bei kleinen Änderungen festgehalten | Bisher nur gelebt, nirgends aufgeschrieben |
