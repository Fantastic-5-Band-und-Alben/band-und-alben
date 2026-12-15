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

### Meeting-Rollen

Die Rollen sind seit dem Projektstart bei allen Meetings gleich.

| Moderation | Protokoll | Timekeeper |
|------------|-----------|------------|
| Leon | Leon | Leart |

## Meetings

Wir arbeiten in Sprints von einer Woche. Das Team-Meeting ist **jeden Freitag**.

| Meeting | Wann | Dauer | Inhalt / Agenda | Wer |
|---------|------|-------|-----------------|-----|
| Sprint-Meeting | Freitag | Daily 15 Min., Retro 15 Min. | 1. Rückblick letzter Sprint (Review) · 2. Was lief gut, was verbessern wir? (Retro) · 3. Planung nächster Sprint (Karten ziehen, zuweisen) | alle |
| Austausch unter der Woche | Mittwoch | nach Bedarf | Wir schauen zusammen an, was fehlt und was noch nicht gemacht wurde. Danach schreibt Leon jeder Person persönlich, was bei ihr noch fehlt. Das muss bis spätestens Donnerstag erledigt sein. | alle |
| Teamtermin mit Lehrperson | wöchentlich, 30 Min. | 30 Min. | Fachgespräche W2, 5, 6, 9 · Lernchecks W3, 7 | alle |

### So läuft ein Freitag (Modultag)

1. **Auftrag lesen und verstehen** (30 Min.): Jede Person liest den Auftrag des Tages für sich.
2. **Pause** (20 Min.)
3. **Daily** (15 Min.): Wir sprechen das Thema zusammen durch, klären Fragen und teilen auf, wer was macht.
4. **Arbeiten** (9:30–11:20): Jede Person arbeitet an ihrem Teil. Den schriftlichen Teil teilen wir auf, verstehen muss aber jede Person alles (Fachgespräch).
5. **Selbst einreichen:** Jede Person committet ihren Teil selbst, auf einem eigenen Branch mit eigenem Pull Request. (Seit 04.12., vorher hat eine Person alles zusammengetragen.)
6. **Retro** (15 Min.) am Ende des Tages: Was lief gut, was machen wir nächstes Mal besser?

## Arbeitsprozess

- Aufgaben stehen auf dem [Kanban Board](https://github.com/orgs/Fantastic-5-Band-und-Alben/projects/1) mit Sprint und Team.
- Phasen: Backlog → To Do → In Progress → Review → Done
- **Nie direkt auf `main`**: immer Branch mit Task-Nummer → Pull Request (verknüpft sich automatisch mit dem Task) → Review durch eine andere Person → Merge.
- Was gemacht wurde, steht im Pull Request unter „Was wurde gemacht?“, KI-Nutzung pro Abgabe im [KI-Nachweis](KI-Nachweis.md).
- Die Services arbeiten gegen einen festgelegten API-Contract; Änderungen nur nach Absprache.
- **Texte schreiben wir von Hand.** KI darf nur Grammatik und Satzstellung überarbeiten. Das steht jeweils in der Abgabe und im [KI-Nachweis](KI-Nachweis.md).
- Immer genug Tasks in To Do, damit niemand Leerlauf hat.

### Weg einer Anforderung bis zur Auslieferung

1. **User Story:** Der PO erfasst die Anforderung als User Story auf dem Board und teilt sie in Tasks auf.
2. **Planung:** Im Sprint-Meeting am Freitag ziehen wir die Tasks nach To Do und teilen sie einer Person zu.
3. **Branch:** Die Person erstellt den Branch direkt aus der Karte, mit der Task-Nummer im Namen (z. B. `t3/55-thema-1-9`). Die Karte geht auf In Progress.
4. **Arbeiten:** Zeit im Zeitlog eintragen und bei Abgaben den KI-Nachweis ausfüllen.
5. **Pull Request:** Unter „Was wurde gemacht?“ kurz beschreiben, was gemacht wurde. Der PR wird automatisch mit dem Task verknüpft. Die Karte geht auf Review.
6. **Check und Review:** Der Pflicht-Check muss grün sein, und eine andere Person reviewt und approvt.
7. **Merge:** Nach dem Merge auf `main` wird der Task automatisch geschlossen und geht auf Done.
8. **Auslieferung:** Ab P3 baut und testet die Pipeline bei jedem Pull Request automatisch. Ab P4 wird nach dem Merge automatisch deployt.

## Daily-Protokolle

Daily am Anfang des Tages: Wer macht was, was blockiert uns?

| Datum | Thema | Wer macht was |
|-------|-------|---------------|
| 11.12.2026 | Stand der Aufgaben, Technologieentscheid und D2 | Bei T3 fehlen noch einige Sachen, und es fehlen Lernjournale. Wir haben besprochen, woran es liegt: Es wurde vergessen. So wie bisher, wo jeder selbst schaut, ob er alles erledigt hat, funktioniert es nicht. Neue Regel: Jeden Mittwoch schauen wir zusammen, ob alles erledigt ist. Wenn nicht, schreibt Leon die Personen privat an und erinnert sie. Bis spätestens Donnerstag muss es dann erledigt sein. Positiv: Pull Requests und Reviews werden jetzt gemacht, und das funktioniert. Wir sind zufrieden, dass sich das verbessert hat. Den Rest des Tages haben wir an D2 gearbeitet und laufend zusammen besprochen. |
| 04.12.2026 | T3 Continuous Integration | Leon hat als PO den Auftrag gleich am Anfang aufgeteilt und macht das Gerüst. Ajna Thema 1 und 9, Rana 2 und 7, Levin 3, Leart 4 und 6, Leon 5 und 8. Besprochen: Bei T2 fehlten die Quellen. Leart hatte sie geschrieben und mir die Datei geschickt, damit ich sie committe, das ist im Missverständnis untergegangen. Neue Regel: Jeder macht alles selbst. Das gibt mehr Arbeit beim Review, ist aber sicherer. |
| 27.11.2026 | T1 DevOps-Kultur und T2 DevOps-Prozesse | T1: Leon Culture und Automation, Levin Lean, Rana Measurement und Sharing, Leart The Three Ways. T2: Ajna zusammen mit Leart. Am Schluss trägt Leon alles zusammen und macht den Pull Request. |

## Retro-Protokolle

Retro am Ende des Tages: Was lief gut, was machen wir nächstes Mal besser?

| Datum | Was lief gut? | Was verbessern wir? | Massnahme |
|-------|---------------|---------------------|-----------|
| 11.12.2026 | Wir konnten heute viel zur Architektur besprechen und haben endlich entschieden, welche Technologien wir nehmen. Das ist jetzt auch schriftlich festgehalten. Alle sind sehr zufrieden. Leon ist zufrieden mit der Gruppendynamik. | Levin tut es leid wegen dem Lernjournal und dem Zeitlog, und Leart will sich beim Lernjournal bessern. Leon ist noch nicht zufrieden damit, wie wir die Deadlines der Aufgaben einhalten. Da gibt es noch Verbesserungspotenzial. Ausserdem ist aufgefallen, dass einige noch Schwierigkeiten haben, Pull Requests zu reviewen. Sie haben mit GitHub noch wenig Erfahrung, weil sie im Betrieb andere Tools nutzen. | Ab jetzt gibt es jeden Mittwoch den gemeinsamen Check mit Erinnerung durch Leon, erledigt bis Donnerstag. Wie wir beim Reviewen in GitHub helfen, besprechen wir noch. |
| 04.12.2026 | Diesmal wusste jeder, was er zu tun hat. Gut fanden wir, dass Leon als PO gleich am Anfang die Aufgaben verteilt hat. Jeder konnte seinen Teil konzentriert erledigen. | Die Zeit hat für T3 nicht ganz gereicht, wir müssen nach der Schule nacharbeiten. Wir vermuten, es liegt daran, dass jetzt jeder seinen eigenen Pull Request macht. Am Anfang, wenn im Projekt noch wenig da ist, gibt das viele Merge-Konflikte. Beispiel: Beim Zeitlog hat jeder die Tabelle neu erstellt. Beim Review müssen wir besser werden, damit keine Abgaben vergessen gehen. | Wie wir das Review verbessern, damit nichts vergessen geht, ist noch in Absprache. |
| 27.11.2026 | Der Anfang war schwer und langsam, viele Fragen waren offen. Nach der Pause konnten wir im Daily viel besprechen und haben den Auftrag zusammen angepackt. Durch die Aufteilung des schriftlichen Teils konnten wir sehr effizient arbeiten. | Gegen Ende wurde es stressig, wir hatten wenig Zeit zum Dokumentieren. Jeder Push erzeugt einen Pull Request, und jedes Mal kleine Sachen approven braucht viel Zeit. | Bis nächste Woche: Daily-Einträge machen, T1 und T2 verstehen und erklären können. |

## Feedback aus Fachgesprächen

| Datum | Feedback | Nächster Lernschritt / Aufgabe |
|-------|----------|--------------------------------|
| 27.11.2026 (FG1) | Die Gruppendynamik ist gut. Der Lehrperson gefällt, wie wir zusammenarbeiten, und wir sind auf einem guten Weg. Verbessern sollen wir: Prompt-Log und KI-Nachweis sind doppelt, und es ist nicht klar, was gilt. Wir sollen keine eigene Vorlage nehmen, sondern das offizielle KI-Nachweis-Template. Ins Lernjournal gehört keine technische Dokumentation. Beim Zeitlog sollen wir eine gemeinsame Sicht machen, die auch uns selbst hilft. Die Technologiewahl mit Begründung müssen wir noch finalisieren. | Prompt-Log gestrichen, es gilt nur noch der [KI-Nachweis](KI-Nachweis.md) nach dem offiziellen Template. Im Lernjournal schreiben wir nur noch die persönliche Reflexion. Es gibt nur noch einen gemeinsamen [Zeitlog](Zeitlog.md) mit einer Übersicht für alle. Die Technologiewahl ist am 11.12. finalisiert ([Applikation/Technologie](Applikation_Technologie.md)). |
