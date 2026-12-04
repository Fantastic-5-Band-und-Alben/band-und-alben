# CLAUDE.md – Projektlog und Kontext

Hier schreibt **jede Person nach jeder Arbeit** kurz auf, was gemacht wurde. So weiss das ganze Team (und jedes KI-Tool, das diese Datei liest) jederzeit, wo wir stehen.

KI-Nutzung gehört in den [KI-Nachweis](Dokumentation/KI-Nachweis.md), ein Eintrag pro Abgabe.

## Projekt in Kürze

- Modul 324 (DevOps), Projekt 3 Musikplattform: Web API ohne Frontend.
- Zwei Microservices: **Band-Service** und **Album-Service**. Der Album-Service prüft Bands nur über den Endpoint des Band-Service, nie direkt über die Datenbank.
- Struktur: `Theorie/`, `Dokumentation/`, `Code/band-service`, `Code/album-service`. Einstieg für das Team: [Wegweiser](Wegweiser.md).

## Pflicht bei jeder Arbeit

Jeder Pull Request wird automatisch geprüft (`Pflicht-Check`). Ohne diese Punkte kann nicht gemergt werden:

1. **Projektlog:** Im Pull Request unter „Was wurde gemacht?“ kurz beschreiben, was gemacht wurde.
2. **KI-Nachweis:** Wenn der PR eine Abgabe ändert (`Theorie/` oder `Code/`), den Eintrag der Abgabe in `Dokumentation/KI-Nachweis.md` ergänzen (offizielles Template). Ohne KI dort „keine KI verwendet“ eintragen.

Der **Zeitlog** wird nicht geprüft, der PR erinnert daran. Bei einer ganz kleinen Änderung lässt das Label `kleine-änderung` den PR durch.

## Für KI-Tools in diesem Repository

Wenn du als KI-Assistent in diesem Repository arbeitest:

- Ergänze den Eintrag der passenden Abgabe in `Dokumentation/KI-Nachweis.md` (offizielles Template, keine vollständigen Chats).
- Beschreibe im Pull Request unter „Was wurde gemacht?“, was gemacht wurde.
- Erinnere die Person daran, ihre Zeit im Zeitlog einzutragen. Erfinde keine Minuten.
- Arbeite auf einem Branch, nie direkt auf `main`.
- Theorietexte, Entscheide und Begründungen schreibt das Team selbst – unterstütze mit Erklärungen, Vergleichen und Reviews.

## Regeln

- Nie direkt auf `main` – immer Branch und Pull Request.
- Branchname mit der Task-Nummer vom Board, z. B. `t3/55-thema-1-9`. Dann verknüpft sich der PR automatisch mit dem Task, und beim Merge wird der Task geschlossen.
- Keine Passwörter, Tokens oder Zugangsdaten ins Repo.
- Der API-Contract zwischen den Services wird nur nach Absprache geändert.
- Jede neue Datei in `Theorie/` oder `Dokumentation/` wird im Readme verlinkt.

## Team

| Bereich | Personen |
|---------|----------|
| Product Owner | Leon |
| Entwicklung Band-Service | Leart, Leon |
| Entwicklung Album-Service | Ajna, Levin, Rana |
| CI/CD | Ajna |
| Testing | alle |

## Log

Bis 04.12.2026. Seitdem steht das Log in den Pull Requests.

| Datum | Wer | Was wurde gemacht | Branch / PR |
|-------|-----|-------------------|-------------|
| 04.12.2026 | Leon | Board neu aufgebaut: Stories T1, T2, T3 mit Tasks pro Person. PRs verknüpfen sich automatisch über die Task-Nummer im Branchnamen | `ci/61-pflicht-check-verknuepfen` |
| 04.12.2026 | Leon | Pflicht-Check: „Keine KI verwendet“ entfernt, KI-Nachweis wird nur noch bei Abgaben (Theorie/, Code/) verlangt | `ci/61-pflicht-check-verknuepfen` |
| 04.12.2026 | Leon | Aus dem veralteten PR #31 übernommen: API-Contract-Gerüst und User Stories mit den P2-Vorgaben. PR #31 geschlossen | `p2/62-stories-contract` |
| 04.12.2026 | Leon | T3: Auftrag auf 5 Personen aufgeteilt, Gerüst mit allen Unterfragen, Thema 5 und 8 korrigiert, KI-Nachweis T3 | `docs/t3-gruppenabgabe` |
| 27.11.2026 | Levin | T2: Bild DevOps Lifecycle (liegende Acht, eigene Darstellung mit KI) mit Quelle eingefügt, KI-Nachweis T2 | `docs/t2-bild` |
| 27.11.2026 | Leon | Zeitlog 27.11. für alle und Retro in D3 eingetragen | `t1/culture-automation-leon` |
| 27.11.2026 | Leon | T1: Teile von Leon, Levin, Rana und Leart zusammengeführt. D3: Ablauf eines Freitags und Daily-Protokoll, Regel „Texte von Hand, KI nur für Grammatik“ | `t1/culture-automation-leon` |
| 27.11.2026 | Leon | Feedback Lehrperson umgesetzt: ein gemeinsamer Zeitlog statt einer Datei pro Person, Prompt-Log abgeschafft, nur noch KI-Nachweis mit offiziellem Template | `docs/zeitlog-ki-nachweis` |
| 13.11.2026 | Leon | P1-Abgabe als Übersicht mit allen Links (Dokumentation/P1_Abgabe.md), im Readme verlinkt | `docs/p1-abgabe` |
| 13.11.2026 | Leon | Zeitlog-Dateien für alle angelegt, 150 Minuten gemeinsame Session für alle. Hinweis: Heute haben wir gemeinsam an einem Gerät (Leon) gearbeitet und viel besprochen – deshalb laufen alle Commits von heute über Leon | #25 |
| 13.11.2026 | Leon | Team „Fantastic 5“ mit Schreibrechten auf Repo und Board, Lehrperson eingeladen, GitHub-Namen im Readme | #25 |
| 13.11.2026 | Leon | Pflicht-Check für Pull Requests (Zeitlog, Projektlog, Prompt-Log) und PR-Vorlage | #25 |
| 13.11.2026 | Leon | Teams, Sprints, Epic, Projektlog und Prompt-Log eingerichtet | #25 |
| 13.11.2026 | Leon | Organisation, Repository, Struktur, Kanban Board und Lernjournal-Vorlage eingerichtet | #1 |
