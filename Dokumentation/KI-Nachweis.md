# KI-Nachweis

Das ist die **einzige Datei** für unsere KI-Nutzung. Ein separates Prompt-Log gibt es nicht mehr.

**So funktioniert es**

- Pro Abgabe (T1–T4, P1–P4) gibt es **einen** Eintrag mit dem [offiziellen Template](https://ch-tbz-it.gitlab.io/Stud/m324/Projekt/KI-Nachweis_Template/). Darin steht ein aussagekräftiger KI-Einsatz mit Beleg, keine vollständigen Chats.
- Wenn mehrere Personen an einer Abgabe mit KI gearbeitet haben, ergänzt jede Person den Eintrag dieser Abgabe.
- Ohne KI: In der Tabelle „Nein – keine KI verwendet“ eintragen. Der Verständnisnachweis im Fachgespräch gilt trotzdem.

**Bevor du deinen Eintrag machst**

1. Die [Vorlage ganz unten](#vorlage-offizielles-template-pro-abgabe-kopieren) kopieren, nicht den Eintrag über dir. Der kann selbst unvollständig sein.
2. Alle Abschnitte ausfüllen: KI-Nachweis, KI-Nutzung, Validierung, Eigenleistung, Reflexion, Selbstprüfung ohne KI. Am häufigsten fehlen „Was kann ich … erklären?“ und „Wo war KI falsch …?“.
3. Die Feldnamen nicht ändern, auch nicht durch die KI. Die Antworten schreibst du selbst, in deinen Worten.

| Abgabe                    | KI verwendet? | Eintrag                                    |
| ------------------------- | ------------- | ------------------------------------------ |
| P1 Infrastruktur          | Ja            | [P1](#p1--projekt-setup-und-infrastruktur) |
| T1 DevOps-Kultur          | Ja            | [T1](#t1--devops-kultur)                   |
| T2 DevOps-Prozesse        | Ja            | [T2](#t2--devops-prozesse)                 |
| T3 Continuous Integration | Ja            | [T3](#t3--continuous-integration)          |
| D1–D3 Dokumentation       | Ja            | [D1–D3](#d1d3--dokumentation)              |
| P2 Applikation v1         | Ja            | [P2](#p2--applikation-v1)                  |
| P3 / P3b CI und Artefakte |               |                                            |
| T4 Continuous Deployment  |               |                                            |
| P4 Continuous Deployment  |               |                                            |

---

## P1 – Projekt-Setup und Infrastruktur

_Eintrag von Leon_

### KI-Nachweis

- Auftrag: P1 Projekt Setup und Infrastruktur
- KI-Tool: Claude Code
- Zweck der Nutzung: Struktur, Board und Vorlagen nach den Modulunterlagen aufsetzen, Fragen zur Aufgabenstellung klären
- Eigener Startplan ohne KI: GitHub-Organisation selbst angelegt, ein Repo für die Gruppe, Rollen im Team besprochen, Meetings am Freitag, C# für den Band-Service

### KI-Nutzung

- Promptauszug oder Kurzfassung: Struktur nach P1 vorbereiten, Lernjournal pro Person, Wegweiser fürs Team, Sprints und Epic aufs Board, automatischer Check für Zeitlog und Projektlog. Fragen: Was ist Ziel und Fokus des Projekts? Welche Rollen braucht es? Eine oder zwei Datenbanken? Ein oder mehrere Repos?
- Wichtigste KI-Antwort: Ordnerstruktur, Board mit Phasen und Sprints, Vorlagen für T1–T4 und D2–D4, automatischer Check bei jedem Pull Request. Der Fokus liegt auf dem DevOps-Prozess, nicht auf der App.
- Übernommene Vorschläge: Struktur, Board, Vorlagen, Pflicht-Check
- Angepasste oder verworfene Vorschläge:
  - Lernjournal-Vorlage verworfen, jede Person hat ihr eigenes Repo angelegt
  - User Stories zuerst vom Board genommen, dann für P2 wieder eingeplant
  - P1-Übersicht war zu lang und zu formell, wir haben sie vereinfacht
  - Eigenes Prompt-Log wieder abgeschafft (Feedback der Lehrperson: redundant), jetzt nur noch dieser KI-Nachweis
  - Technologie und Rollen hat das Team entschieden, nicht die KI

### Validierung

- Prüfung durch Tests, Logs, Pipeline, Review, Screenshot oder Quelle: Abgleich mit P1, D1–D5 und Projekt 3, Links in der P1-Übersicht geprüft, Pflicht-Check mit grünem und rotem Fall getestet, Rechte pro Person auf GitHub kontrolliert
- Resultat der Prüfung: Die Members hatten nur Leserechte und konnten nicht pushen
- Korrekturen nach der Prüfung: Team „Fantastic 5“ mit Schreibrechten angelegt

### Eigenleistung

- Was habe ich selbst entschieden? Rollen, Sprints von einer Woche, Meetings am Freitag, C# für den Band-Service, Absprache über einen API-Contract, Verteilung der Stories auf die Sprints
- Was kann ich in einem Code-Walkthrough, Pipeline-Walkthrough oder Fachgespräch erklären? Wie Org, Repo, Team und Rechte zusammenhängen. Warum `main` geschützt ist (kein direkter Push, nur über Pull Request), wie der Pflicht-Check vor dem Merge greift und wie unser Board aufgebaut ist

### Reflexion

- Wo hat KI geholfen? Beim Lesen der vielen Unterlagen und beim schnellen Aufsetzen von Repo und Board
- Wo war KI falsch, unvollständig oder zu allgemein? Die ersten Texte waren zu lang und zu formell, und eine Vorlage war unnötig
- Was habe ich durch den KI-Einsatz fachlich gelernt? Wie Rulesets, GitHub Actions, Team-Rechte und Projects zusammenspielen, vor allem wie ein Action-Job als Pflicht-Check mit dem Ruleset verknüpft wird

### Selbstprüfung ohne KI

- Welchen Zusammenhang habe ich nach dem Schliessen des Chats selbst erklärt oder auf einen veränderten Fall angewendet? Ich habe im Team erklärt, warum man nicht direkt auf `main` pushen kann, und selbst Rechte für Teammitglieder vergeben
- Was gelang bereits, und wobei brauchte ich noch Unterstützung? Repo, Team-Rechte und Board liefen schon gut. Hilfe brauchte ich vor allem bei den Ruleset-Details und bei der GitHub-Actions-Datei
- Was übe ich als Nächstes? Einen einfachen Actions-Workflow und ein Ruleset komplett ohne KI schreiben

---

## T1 – DevOps-Kultur

_Eintrag von Leon. Andere aus dem Team ergänzen, falls sie KI genutzt haben._

### KI-Nachweis

- Auftrag: T1 DevOps-Kultur: CALMS und The Three Ways
- KI-Tool: Claude Code
- Zweck der Nutzung: Eigene Antworten reviewen lassen (Korrektheit, was fehlt), Grammatik und Satzstellung verbessern, die Teile des Teams in einem Dokument zusammenführen.
- Eigener Startplan ohne KI: Aufgaben im Team aufgeteilt (Leon Culture und Automation, Levin Lean, Rana Measurement und Sharing, Leart The Three Ways), Unterlagen gelesen, Antworten selbst geschrieben

### KI-Nutzung

- Promptauszug oder Kurzfassung: „Hier meine Antworten zu Culture und Automation in meinen Worten. Grammatik anpassen, Struktur verbessern, aber es sollen meine Worte bleiben. Sag mir, was ich vergessen habe.“
- Wichtigste KI-Antwort: Die Antwort auf „Warum ist eine Pipeline allein kein DevOps?“ trifft den Punkt der Unterlage nicht. Automation umfasst mehr als Tests (Artefakte, Deployment, Monitoring). Die wöchentlichen Releases bei TechNova sind das stärkste Beispiel. Bei Lean und The Three Ways fehlt noch der Bezug zu TechNova.
- Übernommene Vorschläge: Lücken selbst ergänzt (Fehler werden mitautomatisiert, Deployment und Monitoring, wöchentliche Releases, Rolle des Managements)
- Angepasste oder verworfene Vorschläge: Zu allgemeine Lehrbuch-Beispiele habe ich gestrichen oder angepasst, wenn sie nicht zu TechNova gepasst haben

### Validierung

- Prüfung durch Tests, Logs, Pipeline, Review, Screenshot oder Quelle: Hinweise mit der Unterlage [CALMS](https://ch-tbz-it.gitlab.io/Stud/m324/Kultur/CALMS/) und der Fallstudie abgeglichen
- Resultat der Prüfung: Die Unterlage sagt bei Automation, wer nur automatisiert, „automatisiert im Wesentlichen die Fehler komplett durch“. Meine erste Antwort ging in eine andere Richtung.
- Korrekturen nach der Prüfung: Antwort zu „Pipeline allein ist kein DevOps“ neu geschrieben

### Eigenleistung

- Was habe ich selbst entschieden? Inhalt und Beispiele meiner Abschnitte, Aufteilung im Team. Die KI hat nur Grammatik und Satzstellung überarbeitet.
- Was kann ich in einem Code-Walkthrough, Pipeline-Walkthrough oder Fachgespräch erklären? CALMS und warum eine Pipeline allein noch kein DevOps ist. An Beispielen kann ich zeigen, was Culture und Automation bei TechNova konkret bedeuten

### Reflexion

- Wo hat KI geholfen? Beim Finden von Lücken in meinen Antworten
- Wo war KI falsch, unvollständig oder zu allgemein? Bei TechNova oft zu allgemein. Sie hat Automation stark in den Fokus gestellt, statt auch Zusammenarbeit und Verantwortung zu zeigen
- Was habe ich durch den KI-Einsatz fachlich gelernt? Wie alle fünf CALMS-Bereiche zusammenhängen und dass DevOps nicht nur aus Tools besteht

### Selbstprüfung ohne KI

- Welchen Zusammenhang habe ich nach dem Schliessen des Chats selbst erklärt oder auf einen veränderten Fall angewendet? Im FG1 habe ich ohne KI erklärt, warum eine Pipeline allein noch kein DevOps ist, und eigene Beispiele für TechNova gebracht
- Was gelang bereits, und wobei brauchte ich noch Unterstützung? CALMS und die Beispiele zu TechNova liefen schon gut. Hilfe brauchte ich noch dabei, Culture und Sharing knapp und klar abzugrenzen
- Was übe ich als Nächstes? Alle fünf CALMS-Buchstaben frei und mit je einem konkreten TechNova-Beispiel erklären

### Ergänzung Levin (Lean)

- Zweck: Eigenen Lean-Abschnitt reviewen lassen (Korrektheit, was fehlt). Text selbst geschrieben.
- Wichtigste KI-Hinweise: Fachbegriff „Waste“ fehlt; begründen, warum Warten Waste ist; bei TechNova „CI/CD-Pipeline“ statt „Automatisierung“; das Frontend-Beispiel gibt das Modul vor und ist kein eigener Lean-Entscheid; Verbesserung als konkrete, überprüfbare Regel formulieren.
- Übernommen: Waste mit Begründung, CI/CD-Pipeline, Review-Regel (zwei Arbeitstage). Verworfen: Frontend-Beispiel gestrichen.
- Validierung: Abgleich mit der Unterlage [CALMS](https://ch-tbz-it.gitlab.io/Stud/m324/Kultur/CALMS/) und der Fallstudie TechNova.

---

## T2 – DevOps-Prozesse

\_Eintrag von Levin (Bild). Ajna Text

### KI-Nachweis

**Levin**

- Auftrag: T2 DevOps-Prozesse, Bildunterstützung (DevOps Lifecycle als liegende Acht)
- KI-Tool: Claude
- Zweck der Nutzung: Ein Bild des DevOps-Kreislaufs erstellen, das wir ohne Urheberrechtsprobleme verwenden dürfen
- Eigener Startplan ohne KI: Bestehende Grafik suchen und mit Quelle einfügen

**Ajna**

- Auftrag: T2 DevOps-Prozesse – SDLC und DevOps Lifecycle
- KI-Tool: ChatGPT
- Zweck der Nutzung: Die selbst erstellte Dokumentation sprachlich und fachlich überprüfen und korrigieren lassen.
- Eigener Startplan ohne KI: Die Lernziele selbstständig beantworten und in einer Markdown-Datei dokumentieren.

**Leart**

- Auftrag: T2 DevOps-Prozesse – Teil 4 MVP und Transfer auf unser Projekt, Ergänzungen in Teil 1 und 3
- KI-Tool: Claude
- Zweck der Nutzung: Als Tutor zum Verstehen und bei der Recherche zum SDLC, danach meinen Text sprachlich verfeinern
- Eigener Startplan ohne KI: Quellen selbst suchen und vergleichen, den Text zuerst von Hand schreiben

### KI-Nutzung

**Levin**

- Promptauszug oder Kurzfassung: Bild vom DevOps-Kreislauf als liegende Acht mit Plan, Code, Build, Test, Release, Deploy, Operate, Monitor einfügen und angeben, woher es ist.
- Wichtigste KI-Antwort: Die bekannten Grafiken (z. B. Atlassian, IBM) sind urheberrechtlich geschützt, und auf Wikimedia Commons gibt es nur Varianten mit anderen Phasennamen. Deshalb eine eigene Darstellung als SVG, mit dem Phasenmodell von IBM als Quelle.
- Übernommene Vorschläge: Eigene SVG-Grafik unter `Theorie/Bilder/devops-lifecycle.svg`, Bildunterschrift mit Quelle
- Angepasste oder verworfene Vorschläge: Fremde Grafik einbinden verworfen (Urheberrecht)

**Ajna**

- Promptauszug oder Kurzfassung: Die bestehende Dokumentation überprüfen, sprachlich korrigieren und kontrollieren, ob alle Lernziele beantwortet werden.
- Wichtigste KI-Antwort: Rückmeldung zu fehlenden Informationen und unklaren Formulierungen.
- Übernommene Vorschläge: Sprachliche Korrekturen und verständlichere Formulierungen.
- Angepasste oder verworfene Vorschläge: Die vorgeschlagene Vergleichstabelle wurde durch Stichpunkte ersetzt.

**Leart**

- Promptauszug oder Kurzfassung: SDLC und MVP erklären lassen, danach meinen von Hand geschriebenen Text gegenlesen lassen
- Wichtigste KI-Antwort: Erklärungen zum SDLC und Hinweise auf unklare Formulierungen in meinem Text
- Übernommene Vorschläge: Sprachliche Verbesserungen
- Angepasste oder verworfene Vorschläge: Den Inhalt und meine Beispiele zum Projekt Band und Alben habe ich selbst behalten

### Validierung

**Levin**

- Prüfung durch Tests, Logs, Pipeline, Review, Screenshot oder Quelle: Phasen und Reihenfolge mit der IBM-Seite und mit der Phasentabelle in T2 abgeglichen, Bild in der Vorschau angeschaut
- Resultat der Prüfung: Acht Phasen und Reihenfolge stimmen überein
- Korrekturen nach der Prüfung: Pfeilrichtungen im Bild korrigiert

**Ajna**

- Prüfung durch Quelle: Die korrigierte Dokumentation erneut durchgelesen und mit den Lernzielen abgeglichen.
- Resultat der Prüfung: Alle Lernziele werden in der Dokumentation behandelt.
- Korrekturen nach der Prüfung: Einzelne Formulierungen angepasst und verständlicher gestaltet.

**Leart**

- Prüfung durch Tests, Logs, Pipeline, Review, Screenshot oder Quelle: Meinen Text mit den Quellen in T2 abgeglichen
- Resultat der Prüfung: Die Inhalte zu SDLC und MVP stimmen mit den Quellen überein
- Korrekturen nach der Prüfung: Formulierungen angepasst. Nach dem Review den Satz zur fehlenden Quelle angepasst (die Zuordnung zu den Phasen ist meine eigene Überlegung) und „Suche und Design“ beim MVP korrigiert, weil wir eine API ohne Frontend bauen

### Eigenleistung

**Levin**

- Was habe ich selbst entschieden? Eigenes Bild statt einer fremden Grafik, IBM als Quelle, wo das Bild im Text steht
- Was kann ich in einem Code-Walkthrough, Pipeline-Walkthrough oder Fachgespräch erklären? Die acht Phasen des DevOps-Kreislaufs und warum er als liegende Acht gezeigt wird

**Leart**

- Was habe ich selbst entschieden? Welche Quellen ich nehme, den Text zu MVP und Transfer von Hand geschrieben und das MVP-Beispiel für Band und Alben (eine Band anlegen und anzeigen) selbst gewählt
- Was kann ich in einem Code-Walkthrough, Pipeline-Walkthrough oder Fachgespräch erklären? Was ein MVP ist, warum es ein Prozess mit Feedbackschleifen ist, wie es in den DevOps Lifecycle passt und warum unser MVP nur aus dem Anlegen und Anzeigen einer Band besteht

### Reflexion

**Levin**

- Wo hat KI geholfen? Beim Erstellen des Bildes
- Wo war KI falsch, unvollständig oder zu allgemein? Die Pfeilrichtungen waren zuerst falsch
- Was habe ich durch den KI-Einsatz fachlich gelernt? Die Phasen und ihre Reihenfolge im DevOps-Lifecycle, und dass man fremde Grafiken nicht einfach übernehmen darf

**Leart**

- Wo hat KI geholfen? Beim Verstehen des SDLC und beim Verbessern meiner Formulierungen
- Wo war KI falsch, unvollständig oder zu allgemein? Die Erklärungen zum SDLC waren eher allgemein und hatten keinen Bezug zu unserem Projekt. Den Transfer auf Band und Alben habe ich selbst gemacht
- Was habe ich durch den KI-Einsatz fachlich gelernt? Dass ein MVP kein halbes Produkt ist, sondern ein Prozess mit Feedbackschleifen. Und dass ich Quellen direkt beim Schreiben eintragen sollte und nicht erst später

---

## T3 – Continuous Integration

_Eintrag von Leon (Thema 5 und 8). Die anderen ergänzen ihren Teil, falls sie KI nutzen._

### KI-Nachweis

- Auftrag: T3 Continuous Integration, Thema 5 (Commits und Branches mit User Stories verknüpfen) und Thema 8 (Mono- und Multirepo bei Microservices)
- KI-Tool: Claude Code
- Zweck der Nutzung: Auftrag aufs Team aufteilen, Gerüst für das Dokument, mich mit Fragen durch meine zwei Themen führen, meine Antworten reviewen
- Eigener Startplan ohne KI: Eigene Erfahrung aus dem Betrieb (Azure DevOps, Umbau von Multirepo zu Monorepo), unser Entscheid für ein Monorepo

### KI-Nutzung

- Promptauszug oder Kurzfassung: „Frag mich zu Thema 5 und 8 ab.“ Danach: „Hier meine Antworten, bau sie ein und sag mir, was fehlt.“
- Wichtigste KI-Antwort: Bei Thema 5 fehlten Quellen.

### Validierung

- Prüfung durch Tests, Logs, Pipeline, Review, Screenshot oder Quelle: GitHub-Doku zu „Linking a pull request to an issue“ und zu den Closing Keywords gelesen, Thoughtworks-Artikel zu Monorepo vs. Multirepo, Abgleich mit der Erfahrung aus dem Betrieb
- Resultat der Prüfung: Die GitHub-Doku bestätigt, dass `Closes #Nummer` das Issue beim Merge automatisch schliesst.
- Korrekturen nach der Prüfung: Aussage zu Merge-Konflikten im Monorepo korrigiert

### Eigenleistung

- Was habe ich selbst entschieden? Beispiele aus dem Betrieb (vergessene Infrastruktur beim Release, Umbau zum Monorepo wegen KI), Vorliebe für Nummern im Branchnamen, Begründung für unser Monorepo meine texte alle selbst geschrieben in meinen Worten. ( KI korrektur der Satzstellung und Rechtschreibung)

### Reflexion

- Wo hat KI geholfen? Beim Finden von Lücken und beim Strukturieren
- Was habe ich durch den KI-Einsatz fachlich gelernt? Das nächste mal vorher checken ob quellen drin sind dann sparr ich mir ein commit.

_Ergänzung von Leart (Thema 4 und 6)_

### KI-Nachweis

- Auftrag: T3 Continuous Integration, Thema 4 (Branching-Strategien, mit Trunk Based Development im Vergleich) und Thema 6 (Merge-Strategien)
- KI-Tool: Claude Code
- Zweck der Nutzung: Gruppen-Repo auswerten (Pull Requests, Commits, Ruleset), Stand meiner Themen prüfen, Gerüst mit den Unterfragen anlegen, meine Quellen den Themen zuordnen, Unterfragen erklären
- Eigener Startplan ohne KI: Quellen aus dem Auftrag selbst gelesen und eigene Notizen zu Thema 4 und 6 gemacht

### KI-Nutzung

- Promptauszug oder Kurzfassung: „Prüf im Repo, was für mich bei T3 noch offen ist.“ Danach: „Bereite unter Thema 4 und 6 ein Gerüst vor, ordne meine Quellen zu und erklär mir die Unterfragen. Den Text schreibe ich selbst.“
- Wichtigste KI-Antwort: Auswertung des Repos. Wir arbeiten nach GitHub Flow, mergen fast immer mit Squash, und einzelne PRs (#33, #37) wurden trotz rotem Check oder ohne Approval gemergt. Ein Textentwurf der KI für „Bei uns im Projekt“ in meinen Notizen wird nicht übernommen.

### Validierung

- Prüfung durch Tests, Logs, Pipeline, Review, Screenshot oder Quelle: Die Angaben der KI zu PRs und Commits auf GitHub nachgeschaut (z.B. PR #33, #37 und die Squash-Commits)
- Resultat der Prüfung: Die Angaben stimmen. Zusätzlich wurden #38 und #66 mit einem Merge Commit gemergt
- Korrekturen nach der Prüfung: Die Aussage, dass nur einmal mit Merge Commit gemergt wurde, korrigiert

### Eigenleistung

- Was habe ich selbst entschieden? Welche Quellen ich nehme und was ich unter Thema 4 und 6 schreibe. Den Text schreibe ich selbst, einen KI-Entwurf in meinen Notizen übernehme ich nicht

### Reflexion

- Wo hat KI geholfen? Beim Verstehen der Unterfragen und beim Auswerten des Repos
- Was habe ich durch den KI-Einsatz fachlich gelernt? Dass wir im Team nicht immer gleich mergen und dass ein Ruleset nur hilft, wenn sich alle daran halten

_Ergänzung von Ajna (Thema 1 und 9)_

### KI-Nachweis

- Auftrag: T3 Continuous Integration, Thema 1 (Continuous Integration) und Thema 9 (Artifact-Repository)
- KI-Tool: ChatGPT
- Zweck der Nutzung: Sprachliche Korrektur der Dokumentation und Überprüfung, ob alle Anforderungen des Auftrags erfüllt sind.

### KI-Nutzung

- Promptauszug oder Kurzfassung: Die bestehende Dokumentation sprachlich überprüfen und kontrollieren, ob alle Unterfragen und Bewertungskriterien berücksichtigt wurden.
- Wichtigste KI-Antwort: Rückmeldung zu unklaren Formulierungen und zur Vollständigkeit der Dokumentation.
- Übernommene Vorschläge: Korrekturen der Rechtschreibung, Satzstellung und Formulierungen.

### Validierung

- Prüfung durch Review: Die Dokumentation nochmals durchgelesen und mit der Aufgabenstellung und den Bewertungskriterien abgeglichen.
- Korrekturen nach der Prüfung: Einzelne Formulierungen angepasst.

### Eigenleistung

- Was habe ich selbst entschieden? Ich habe die Inhalte zu Continuous Integration und Artifact-Repositories selbstständig erarbeitet und den gesamten Text zuerst in meinen eigenen Worten geschrieben.
- Was habe ich durch den KI-Einsatz fachlich gelernt? Was Continuous Integration ist, wie sie in unserem Projekt eingesetzt wird, welche Aufgaben ein Artifact-Repository erfüllt und warum es für eine CI/CD-Pipeline wichtig ist.

### Reflexion

- Wo hat KI geholfen? Bei der sprachlichen Korrektur und der Überprüfung der Vollständigkeit.
- Was nehme ich für den nächsten Auftrag mit? Die Anforderungen weiterhin vor der Abgabe kontrollieren, damit keine wichtigen Punkte vergessen gehen.

_Ergänzung von Rana (Thema 2 und 7)_

### KI-Nachweis

- Auftrag: T3 – Continuous Integration, Thema 2 (Vor- und Nachteile von CI) und Thema 7 (Semantic Versioning)
- KI-Tool: ChatGPT
- Zweck der Nutzung: Unterstützung beim Verständnis der Theorie, bei der Quellensuche, der sprachlichen Korrektur und der Prüfung auf Vollständigkeit.
- Eigener Startplan ohne KI: Die Aufgabenstellung durchlesen und die beiden Themen selbstständig erarbeiten.

### KI-Nutzung

- Promptauszug oder Kurzfassung: Gib mir Quellen zu den Vor- und Nachteilen von CI und Semantic Versioning. Überarbeite die Grammatik meiner Texte.
- Wichtigste KI-Antwort: Vorschläge für passende Quellen zu meinen Themen.
- Übernommene Vorschläge: Quellenangaben, fachliche Informationen und sprachliche Korrekturen.
- Angepasste oder verworfene Vorschläge: Keine.

### Validierung

- Prüfung durch Tests, Logs, Pipeline, Review, Screenshot oder Quelle: Die von ChatGPT vorgeschlagene Quelle von Atlassian selbst geöffnet, gelesen und mit meinen Inhalten verglichen. Zusätzlich die Dokumentation mit der Aufgabenstellung abgeglichen.
- Resultat der Prüfung: Die Quelle war geeignet und die überprüften Informationen waren korrekt.
- Korrekturen nach der Prüfung: Einzelne fachliche Inhalte korrigiert.

### Eigenleistung

- Was habe ich selbst entschieden? Welche Inhalte und Beispiele ich für Thema 2 und 7 verwende. Die Texte und den Projektbezug habe ich selbst erarbeitet.
- Was kann ich in einem Code-Walkthrough, Pipeline-Walkthrough oder Fachgespräch erklären? Die Vor- und Nachteile von CI sowie die Funktionsweise von Semantic Versioning.

### Reflexion

- Wo hat KI geholfen? Bei der Quellensuche, beim Verständnis der Theorie und bei der sprachlichen Korrektur meiner Texte.
- Wo war KI falsch, unvollständig oder zu allgemein? Mir sind keine solchen Antworten aufgefallen.
- Was habe ich durch den KI-Einsatz fachlich gelernt? Ich habe die Funktionsweise von CI und Semantic Versioning besser verstanden und gelernt, wofür beides eingesetzt wird.

_Ergänzung von Levin (Thema 3)_

### KI-Nachweis

- Auftrag: T3 Continuous Integration, Thema 3 (Continuous Testing)
- KI-Tool: Claude
- Zweck der Nutzung: Unterfragen erklären, Hilfe bei der Gliederung, Entwurf mit dem Projekt abgleichen, Grammatik
- Eigener Startplan ohne KI: Auftrag gelesen und eigene Notizen gemacht

### KI-Nutzung

- Promptauszug oder Kurzfassung: „Analysiere Thema 3 und gib mir einen Guide.“ Danach: „Analysiere, ob mein Text anhand unseres Projekts stimmt.“
- Wichtigste KI-Antwort: Der Entwurf passt zu P2, #30 und dem Pflicht-Check. Der GitHub-Link war falsch, und das End-to-End-Beispiel war dasselbe wie der Integrationstest #30.
- Übernommene Vorschläge: Gliederung nach den drei Fragen, Rechtschreibung, Grammatik und Umformulierungen, korrigierter GitHub-Link, klare Trennung von Integrationstest (#30) und End-to-End-Test, #30 als geplant formuliert
- Angepasste oder verworfene Vorschläge: Übernommen wurden nur die Gliederung, Rechtschreibung, Grammatik und Umformulierungen sowie die Korrekturen aus der Prüfung (Link, Trennung Integrations- und End-to-End-Test, #30 als geplant). Den Text und die Beispiele habe ich selbst geschrieben. Weitere Vorschläge habe ich nicht übernommen.

### Validierung

- Prüfung durch Tests, Logs, Pipeline, Review, Screenshot oder Quelle: Die drei Quellen-Links aufgerufen, Aussagen mit User_Stories.md, Applikation_Technologie.md, Issue #30 und dem Pflicht-Check-Workflow abgeglichen
- Resultat der Prüfung: Der GitHub-Docs-Link war falsch, die Aussagen zu P2, #30, GitHub Actions in P3 und zum Pflicht-Check stimmen
- Korrekturen nach der Prüfung: Link ersetzt, Absatz zum Integrationstest angepasst, neuer Absatz zum End-to-End-Test, altes End-to-End-Beispiel gestrichen

### Eigenleistung

- Was habe ich selbst entschieden? Text, Beispiele und Quellenauswahl. Die Gliederung habe ich mit Hilfe der KI gemacht.
- Was kann ich in einem Code-Walkthrough, Pipeline-Walkthrough oder Fachgespräch erklären? Alle Themen meines Abschnitts: Unterschied zu traditionellem Testen, Rolle im Entwicklungszyklus, Testarten und Wirksamkeit, Bezug zu unserem Projekt

### Reflexion

- Wo hat KI geholfen? Beim Verstehen der Unterfragen und beim Abgleich mit dem Projekt
- Wo war KI falsch, unvollständig oder zu allgemein? Ein Link war falsch und musste ersetzt werden.
- Was habe ich durch den KI-Einsatz fachlich gelernt? Unterschied zu traditionellem Testen, Rolle im Entwicklungszyklus, Testarten und Wirksamkeit sowie der Bezug zu unserem Projekt

---

## D1–D3 – Dokumentation

_Eintrag von Leon (11.12.2026)_

### KI-Nachweis

- Auftrag: D1 prüfen, Applikation/Technologie (Technologieentscheid), D3 Meetings und Arbeitsprozesse ergänzen, D2 erste Fassung (Branching-Strategie und Semantic Versioning)
- KI-Tool: Claude Code
- Zweck der Nutzung: Anforderungen von D1 und D2 aus dem Kursmaterial holen und mit unserem Repo vergleichen, Vorschläge für Framework, Datenbank und Tests.
- Eigener Startplan ohne KI: Die Sprachen haben wir im Team selbst entschieden (Band-Service C#, Album-Service TypeScript). Für D3 habe ich die Rollen, den Austausch am Mittwoch, die Dauer der Meetings und das Feedback aus FG1 selbst geliefert.

### KI-Nutzung

- Promptauszug oder Kurzfassung: „Haben wir D1 erreicht?“
- Wichtigste KI-Antwort: D1 verlangt nur einen Ordner mit einer Datei pro Thema. Bewertet wird aber der Inhalt, und bei Applikation/Technologie fehlte noch einiges.
- Übernommene Vorschläge: ASP.NET Core, Express, PostgreSQL mit einer eigenen Datenbank.
- Angepasste oder verworfene Vorschläge: Die Dauer für den Austausch am Mittwoch steht auf „nach Bedarf“, weil wir keine feste Dauer haben.

### Validierung

- Prüfung durch Tests, Logs, Pipeline, Review, Screenshot oder Quelle: Anforderungen aus dem Kursmaterial (D1, D2) mit den Texten abgeglichen. Die Angaben zu unseren Merges (#66, #67, #69) und den Repo-Einstellungen auf GitHub nachgeschaut. Das Git-Diagramm wurde mit dem Mermaid-Parser geprüft.

### Eigenleistung

- Was habe ich selbst entschieden? Die Sprachen pro Service, wer in welchem Team ist, die Meeting-Rollen, den Austausch am Mittwoch, welche Vorschläge wir übernehmen
- Was kann ich in einem Code-Walkthrough, Pipeline-Walkthrough oder Fachgespräch erklären? Warum wir uns für die Frameworks entschieden haben, wie ein Branch heisst und wie er mit dem Task verknüpft wird, wann man MAJOR, MINOR oder PATCH erhöht und warum jeder Service seine eigene Version hat

### Reflexion

- Wo hat KI geholfen? Beim Vergleichen mit den Anforderungen. Ohne den Abgleich hätte ich nicht gemerkt, dass in D3 das Feedback aus FG1 fehlt.
- Wo war KI falsch, unvollständig oder zu allgemein? Die Beispielnummern in D2 (#80, `p2/16-bands-auslesen`) sind erfunden und nur zur Erklärung da.
- Was habe ich durch den KI-Einsatz fachlich gelernt? Dass bei einem Monorepo der Name des Service in den Versions-Tag gehört, sonst weiss man nicht, zu welchem Service die Version gehört.

---

## P2 – Applikation v1

_Eintrag von Leon (18.12.2026)_

### KI-Nachweis

- Auftrag: P2, #28 Projektgerüst Band-Service und #16 US2 Alle Bands auslesen (`GET /bands`)
- KI-Tool: Claude Code
- Zweck der Nutzung: Gerüst (Controller, Service, Repository mit Interface) zuerst grob, dann erweitert mit AI erweitert.


### KI-Nutzung

- Promptauszug oder Kurzfassung: Die P2-Anleitung (Teil Leon) an Claude Code gegeben: Gerüst und US2 nach dem API-Contract bauen.
- Wichtigste KI-Antwort: Aufbau Controller → Service → Repository. Das Repository hat ein Interface, damit die Tests eine Variante im Speicher einsetzen können.
- Übernommene Vorschläge: Aufbau Controller → Service → Repository, das Interface für das Repository mit einer Variante im Speicher für die Tests, das Passwort der Datenbank in den User Secrets statt in `appsettings.json`
- Angepasste oder verworfene Vorschläge:
  - Claude hat alles auf einmal gebaut. Ich wollte zuerst einen groben Stand anschauen und dann erweitern, darum ist es jetzt in zwei Schritten.

### Validierung

- Prüfung durch Tests, Logs, Pipeline, Review, Screenshot oder Quelle: `dotnet test` lokal, erster Stand: 6 Tests grün, zweiter Stand: 11 Tests grün. Dazu den Service ohne laufende Datenbank gestartet und `GET /bands` aufgerufen.
- Resultat der Prüfung: Alle Tests grün. Der erste Stand deckt nur den Normalfall ab. Die Fehlerfälle aus dem Contract (`503`, `500`) fehlen noch und kommen im zweiten Schritt.
  Im zweiten Stand kam beim echten Start ohne Datenbank zuerst `500` statt `503`. EF Core packt den Fehler von Npgsql in eine `InvalidOperationException` ein, darum hat das Repository ihn nicht erkannt. Die Tests mit dem Mock waren trotzdem grün, weil der Mock den Fehler direkt wirft.
- Korrekturen nach der Prüfung: Das Repository erkennt den Fehler jetzt auch, wenn er eingepackt ist. Dazu kam ein Test (`EfBandsRepositoryTests`), der auf einen Port ohne Datenbank zeigt. Ohne die Korrektur ist er rot, mit ihr grün. Danach gab der echte Start `503` mit `DATABASE_UNAVAILABLE`.


### Eigenleistung

- Was habe ich selbst entschieden?
  - Wie die P2-Arbeit im Team aufgeteilt wird: wer welchen Task macht und dass die Gerüste zuerst kommen
  - C# für den Band-Service (im Team entschieden) und dass der API-Contract die Grundlage für den Code ist
  - Dass Claude nur lokal arbeitet und ich alles anschaue und selbst committe
  - Dass wir in zwei Schritten arbeiten: zuerst grob, dann erweitern und verbessern
  - Dass der Hinweis auf die KI nur im KI-Nachweis steht und nicht in jeder Datei
- Was kann ich in einem Code-Walkthrough, Pipeline-Walkthrough oder Fachgespräch erklären?
  - Wie eine Anfrage an `GET /bands` durch Controller, Service und Repository läuft
  - Warum das Repository ein Interface hat: So können die Tests eine Variante im Speicher einsetzen und brauchen keine Datenbank
  - Wie der Status `aktiv` oder `aufgelöst` aus `dissolvedOn` berechnet wird und warum er nicht gespeichert wird
  - Warum das Passwort in den User Secrets steht und nicht im Repo
  - Wie `WebApplicationFactory` den Service im Test startet und dabei das Repository austauscht

### Reflexion

• Wo hat KI geholfen? Claude Code hat mir schnell das Grundgerüst (Controller, Service, Repository) gebaut. Praktisch waren auch das Interface fürs Repository und die User Secrets fürs Passwort, das hat mir viel Tipparbeit gespart.
• Wo war KI falsch, unvollständig oder zu allgemein? Sie hat am Anfang direkt alles auf einmal gebaut, was mir zu unübersichtlich war. Zudem fehlten die Fehlerfälle (503, 500) aus dem Contract, es war nur der Normalfall drin.
• Was habe ich durch den KI-Einsatz fachlich gelernt? Wie man mit WebApplicationFactory und einem Interface im Test die Datenbank durch eine Variante im Speicher ersetzt. Und warum man den Status besser aus dissolvedOn berechnet, statt ihn fix zu speichern.

### Selbstprüfung ohne KI

• Welchen Zusammenhang habe ich nach dem Schliessen des Chats selbst erklärt oder auf einen veränderten Fall angewendet? Ich habe im Team erklärt, wie ein GET-Request durch Controller, Service und Repository läuft. Die Berechnung vom Status habe ich danach selbst auf foundedOn übertragen, um das Datum beim Auslesen zu prüfen.
• Was gelang bereits, und wobei brauchte ich noch Unterstützung? Den Code nachvollziehen, die Arbeit in zwei Schritte aufteilen und mit dotnet test prüfen klappte gut. Bei der Einrichtung von WebApplicationFactory für den Austausch im Test brauchte ich noch Hilfe.
• Was übe ich als Nächstes? Im zweiten Schritt die fehlenden Fehlerfälle (503 und 500) und die Tests dazu selbst ohne KI umsetzen.

---

## Vorlage (offizielles Template, pro Abgabe kopieren)

```
## Abgabe – Titel

_Eintrag von …_

### KI-Nachweis

- Auftrag:
- KI-Tool:
- Zweck der Nutzung:
- Eigener Startplan ohne KI:

### KI-Nutzung

- Promptauszug oder Kurzfassung:
- Wichtigste KI-Antwort:
- Übernommene Vorschläge:
- Angepasste oder verworfene Vorschläge:

### Validierung

- Prüfung durch Tests, Logs, Pipeline, Review, Screenshot oder Quelle:
- Resultat der Prüfung:
- Korrekturen nach der Prüfung:

### Eigenleistung

- Was habe ich selbst entschieden?
- Was kann ich in einem Code-Walkthrough, Pipeline-Walkthrough oder Fachgespräch erklären?

### Reflexion

- Wo hat KI geholfen?
- Wo war KI falsch, unvollständig oder zu allgemein?
- Was habe ich durch den KI-Einsatz fachlich gelernt?

### Selbstprüfung ohne KI

- Welchen Zusammenhang habe ich nach dem Schliessen des Chats selbst erklärt oder auf einen veränderten Fall angewendet?
- Was gelang bereits, und wobei brauchte ich noch Unterstützung?
- Was übe ich als Nächstes?
```
