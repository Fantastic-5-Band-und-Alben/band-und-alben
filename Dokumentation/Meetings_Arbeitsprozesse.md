# D3 – Meetings / Arbeitsprozesse

_Themenblock gemäss D1. Muss definiert sein, bevor wir praktisch arbeiten. Laufend verbessern._

## Rollen

### Verantwortungsbereiche

Verantwortlich heisst nicht „macht alles allein“ – Aufgaben rotieren, alle machen auch Code, CI/CD und Theorie.

| Bereich | Personen | Verantwortung |
|---------|----------|---------------|
| Product Owner | Leon | Epic und User Stories, Prioritäten, Board aktuell, Ansprechperson der Lehrperson |
| Entwicklung Band-Service | Leart, Leon | US zu Bands, API-Contract des Band-Service |
| Entwicklung Album-Service | Ajna, Levin, Rana | US zu Alben, Aufruf des Band-Service |
| CI/CD | Ajna | Pipelines, Artefakt-Repository, Deployment, Rollback |
| Testing | alle | Unit Tests zum eigenen Code, Review der Tests der anderen |

### Meeting-Rollen (wechseln jede Woche)

| Sprint | Moderation | Protokoll | Timekeeper |
|--------|------------|-----------|------------|
| Sprint 1 | | | |
| Sprint 2 | | | |
| Sprint 3 | | | |

## Meetings

Wir arbeiten in Sprints von einer Woche. Das Team-Meeting ist **jeden Freitag**.

| Meeting | Wann | Dauer | Inhalt / Agenda | Wer |
|---------|------|-------|-----------------|-----|
| Sprint-Meeting | Freitag | | 1. Rückblick letzter Sprint (Review) · 2. Was lief gut, was verbessern wir? (Retro) · 3. Planung nächster Sprint (Karten ziehen, zuweisen) | alle |
| Austausch unter der Woche | | | | |
| Teamtermin mit Lehrperson | wöchentlich, 30 Min. | 30 Min. | Fachgespräche W2, 5, 6, 9 · Lernchecks W3, 7 | alle |

### So läuft ein Freitag (Modultag)

1. **Auftrag lesen und verstehen** (30 Min.): Jede Person liest den Auftrag des Tages für sich.
2. **Pause** (20 Min.)
3. **Daily** (15 Min.): Wir sprechen das Thema zusammen durch, klären Fragen und teilen auf, wer was macht.
4. **Arbeiten** (9:30–11:20): Jede Person arbeitet an ihrem Teil. Den schriftlichen Teil teilen wir auf, verstehen muss aber jede Person alles (Fachgespräch).
5. **Selbst einreichen:** Jede Person committet ihren Teil selbst, auf einem eigenen Branch mit eigenem Pull Request. (Seit 04.12., vorher hat eine Person alles zusammengetragen.)
6. **Retro** (ca. 10 Min.) am Ende des Tages: Was lief gut, was machen wir nächstes Mal besser?

## Arbeitsprozess

- Aufgaben stehen auf dem [Kanban Board](https://github.com/orgs/Fantastic-5-Band-und-Alben/projects/1) mit Sprint und Team.
- Phasen: Backlog → To Do → In Progress → Review → Done
- **Nie direkt auf `main`**: immer Branch mit Task-Nummer → Pull Request (verknüpft sich automatisch mit dem Task) → Review durch eine andere Person → Merge.
- Was gemacht wurde, kommt ins [CLAUDE.md](../CLAUDE.md), KI-Nutzung pro Abgabe in den [KI-Nachweis](KI-Nachweis.md).
- Die Services arbeiten gegen einen festgelegten API-Contract; Änderungen nur nach Absprache.
- **Texte schreiben wir von Hand.** KI darf nur Grammatik und Satzstellung überarbeiten. Das steht jeweils in der Abgabe und im [KI-Nachweis](KI-Nachweis.md).
- Immer genug Tasks in To Do, damit niemand Leerlauf hat.
- Weg einer Anforderung bis zur Auslieferung: _ergänzen_

## Daily-Protokolle

Daily am Anfang des Tages: Wer macht was, was blockiert uns?

| Datum | Thema | Wer macht was |
|-------|-------|---------------|
| 04.12.2026 | T3 Continuous Integration | Leon hat als PO den Auftrag gleich am Anfang aufgeteilt und macht das Gerüst. Ajna Thema 1 und 9, Rana 2 und 7, Levin 3, Leart 4 und 6, Leon 5 und 8. Besprochen: Bei T2 fehlten die Quellen. Leart hatte sie geschrieben und mir die Datei geschickt, damit ich sie committe, das ist im Missverständnis untergegangen. Neue Regel: Jeder macht alles selbst. Das gibt mehr Arbeit beim Review, ist aber sicherer. |
| 27.11.2026 | T1 DevOps-Kultur und T2 DevOps-Prozesse | T1: Leon Culture und Automation, Levin Lean, Rana Measurement und Sharing, Leart The Three Ways. T2: Ajna zusammen mit Leart. Am Schluss trägt Leon alles zusammen und macht den Pull Request. |

## Retro-Protokolle

Retro am Ende des Tages: Was lief gut, was machen wir nächstes Mal besser?

| Datum | Was lief gut? | Was verbessern wir? | Massnahme |
|-------|---------------|---------------------|-----------|
| 04.12.2026 | Diesmal wusste jeder, was er zu tun hat. Gut fanden wir, dass Leon als PO gleich am Anfang die Aufgaben verteilt hat. Jeder konnte seinen Teil konzentriert erledigen. | Die Zeit hat für T3 nicht ganz gereicht, wir müssen nach der Schule nacharbeiten. Wir vermuten, es liegt daran, dass jetzt jeder seinen eigenen Pull Request macht. Am Anfang, wenn im Projekt noch wenig da ist, gibt das viele Merge-Konflikte. Beispiel: Beim Zeitlog hat jeder die Tabelle neu erstellt. Beim Review müssen wir besser werden, damit keine Abgaben vergessen gehen. | Wie wir das Review verbessern, damit nichts vergessen geht, ist noch in Absprache. |
| 27.11.2026 | Der Anfang war schwer und langsam, viele Fragen waren offen. Nach der Pause konnten wir im Daily viel besprechen und haben den Auftrag zusammen angepackt. Durch die Aufteilung des schriftlichen Teils konnten wir sehr effizient arbeiten. | Gegen Ende wurde es stressig, wir hatten wenig Zeit zum Dokumentieren. Jeder Push erzeugt einen Pull Request, und jedes Mal kleine Sachen approven braucht viel Zeit. | Bis nächste Woche: Daily-Einträge machen, T1 und T2 verstehen und erklären können. |

## Feedback aus Fachgesprächen

| Datum | Feedback | Nächster Lernschritt / Aufgabe |
|-------|----------|--------------------------------|
| | | |
