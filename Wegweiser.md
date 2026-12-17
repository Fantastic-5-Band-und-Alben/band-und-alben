# Wegweiser – wo ist was?

Kurz und einfach für uns im Team. Das [Readme](Readme.md) ist für die Lehrperson und verlinkt alles. Hier steht, wie wir damit arbeiten.

## Worum geht es?

Wir bauen ein **Web API ohne Frontend** für eine Musikplattform, bestehend aus zwei Teilen:

- **Band-Service:** Bands erfassen (US1) und alle Bands auslesen (US2)
- **Album-Service:** Alben erfassen (US3) – prüft die Band über den Band-Service

Die genauen Anforderungen stehen in den [User Stories](Dokumentation/User_Stories.md).

## Wo ist was?

| Ich suche … | Hier |
|-------------|------|
| Aufgaben – was ist zu tun, wer macht was | [Kanban Board](https://github.com/orgs/Fantastic-5-Band-und-Alben/projects/1) |
| Theorieaufträge T1–T4 | Ordner [`Theorie/`](Theorie) – eine Datei pro Auftrag |
| Unsere Dokumentation (Meetings, Branching, Technologie …) | Ordner [`Dokumentation/`](Dokumentation) – eine Datei pro Thema |
| Zeiterfassung | [`Dokumentation/Zeitlog.md`](Dokumentation/Zeitlog.md) – ein Dokument für alle, pro Tag ein Abschnitt |
| Den Code | Ordner [`Code/`](Code/Readme.md) – `band-service` und `album-service` |
| Termine und Abgaben | [Readme](Readme.md#termine-und-abgaben) |
| Was wurde zuletzt gemacht? | Gemergte [Pull Requests](https://github.com/Fantastic-5-Band-und-Alben/band-und-alben/pulls?q=is%3Apr+is%3Amerged), Abschnitt „Was wurde gemacht?“ |
| KI-Nutzung dokumentieren | [`Dokumentation/KI-Nachweis.md`](Dokumentation/KI-Nachweis.md) – ein Eintrag pro Abgabe, offizielles Template |
| Mein Lernjournal (freiwillig) | eigenes privates Repo `m324-lernjournal-Vorname` – Links im [Readme](Readme.md#andere-links) |

## Erste Schritte (einmalig)

1. **Einladung annehmen:** Du bekommst eine Mail von GitHub für die Organisation *Fantastic-5-Band-und-Alben* → annehmen.
2. **Repo klonen:**
   ```
   git clone https://github.com/Fantastic-5-Band-und-Alben/band-und-alben.git
   ```
3. **Zeitlog:** Im gemeinsamen [Zeitlog](Dokumentation/Zeitlog.md) steht oben, wie man einträgt.
4. **Im Readme** deinen Namen, dein GitHub-Konto und deine Rolle in die Team-Tabelle eintragen.
5. **Lernjournal (freiwillig):** Jede Person hat ihr eigenes privates Repo `m324-lernjournal-Vorname` in der Organisation. Lehrperson dort unter *Settings → Collaborators* einladen.

## So arbeiten wir

Wir arbeiten in **Sprints von einer Woche**. Jeden **Freitag** ist Sprint-Meeting: Rückblick, Retro, Planung des nächsten Sprints.

1. **Aufgabe nehmen:** Auf dem Board eine Karte aus dem aktuellen Sprint in *To Do* nehmen, dich zuweisen (*Assignees*) und auf *In Progress* schieben.
2. **Branch erstellen:** Nie direkt auf `main` – `main` ist geschützt. Am einfachsten direkt in der Karte: rechts unter *Development* → *Create a branch* → *Checkout locally*. So steht die Task-Nummer automatisch im Branchnamen (z. B. `55-t3-thema-1-und-9`). Von Hand: Nummer in den Namen, z. B. `t3/55-thema-1-9`.
3. **Arbeiten und committen.**
4. **Pull Request öffnen:** `Closes #Nummer` wird automatisch aus dem Branchnamen ergänzt (Action *PR mit Task verknüpfen*). Fehlt die Nummer im Branch, selbst hinschreiben. Beim Merge schliesst sich die Karte dann automatisch. Karte auf *Review* schieben.
5. **Review:** Jemand anderes schaut den PR an und merged ihn → Karte landet auf *Done*.
6. **Pflicht in jedem Pull Request** – wird automatisch geprüft, sonst kein Merge:
   - **Zeit loggen** im [Zeitlog](Dokumentation/Zeitlog.md) beim richtigen Tag (pro Task, auf 15 Minuten genau, ca. 160–180 Min. pro Modultag)
   - **Was wurde gemacht?** Im Pull Request kurz beschreiben, was du gemacht hast
   - **KI:** Bei einer Abgabe (`Theorie/` oder `Code/`) den Eintrag im [KI-Nachweis](Dokumentation/KI-Nachweis.md) ergänzen – auch ohne KI („keine KI verwendet“)

## Wer macht was?

| Bereich | Personen |
|---------|----------|
| Product Owner | Leon |
| Entwicklung Band-Service | Leart, Leon |
| Entwicklung Album-Service | Ajna, Levin, Rana |
| CI/CD | Ajna |
| Testing | alle |

Auf dem Board hat jede Karte ein Feld **Team** und ein Feld **Sprint**.

## Board-Phasen

| Phase | Bedeutung |
|-------|-----------|
| Backlog | erfasst, noch nicht bereit |
| To Do | bereit, kann jemand nehmen |
| In Progress | jemand arbeitet daran |
| Review | Pull Request offen, wartet auf Review |
| Done | gemergt und erledigt |

## Regeln

- Jede neue Datei in `Theorie/` oder `Dokumentation/` wird im [Readme](Readme.md) verlinkt.
- Keine Passwörter, Tokens oder Zugangsdaten ins Repo (auch nicht in `.env`).
- KI darf helfen (erklären, vergleichen, reviewen), aber nicht die Abgabe schreiben. Jede Abgabe hat einen kurzen [KI-Nachweis](Dokumentation/KI-Nachweis.md) – auch „keine KI verwendet“.
- In den Fachgesprächen muss **jede Person** selbst erklären können – auch Teile, die andere gemacht haben.
