# T3 – Continuous Integration

_Bearbeitet von: Ajna (1, 9), Rana (2, 7), Levin (3), Leart (4, 6), Leon (5, 8) · Abgabe: Woche 3 (Lerncheck CI und Branching)_

> **So füllen wir das aus:** Jede Person schreibt nur unter ihr eigenes Thema, auf einem eigenen Branch, mit einem PR. Die Fragen in Kursiv stammen aus dem Auftrag. Sie müssen alle beantwortet werden. Pro Thema mindestens 2–3 Quellen, ganze Sätze, ein Beispiel oder Vergleich und der Bezug zu unserem Projekt (P3/P3b). 

## 1. Was ist Continuous Integration (CI) und wie wird es umgesetzt?

_Geschrieben von Ajna_

_- Welche Bedeutung hat Continuous Integration im Softwareentwicklungsprozess?_
_- Welche technischen Prozesse und Werkzeuge ermöglichen eine erfolgreiche Implementierung von CI?_
_- Welche Rolle spielt CI in der Automatisierung und Zusammenarbeit in Teams?_

…

**Bei uns im Projekt:** …

**Quellen:**
- …

## 2. Was sind die Vor- und Nachteile von CI?

_Geschrieben von Rana_

Continuous Integration (CI) ermöglicht es, Codeänderungen regelmässig zusammenzuführen und automatisiert zu überprüfen. Dadurch können Fehler frühzeitig erkannt werden.

| Vorteil | Beschreibung |
| --- | --- |
| Frühe Fehlererkennung | Automatisierte Tests erkennen Fehler bereits nach einer Codeänderung. |
| Codequalität | Bestehende Funktionen werden regelmässig überprüft. |
| Zeitersparnis | Builds und Tests müssen nicht manuell durchgeführt werden. |
| Weniger Merge-Konflikte | Änderungen werden häufiger zusammengeführt. |
| Zusammenarbeit | Alle Entwickler erhalten Feedback zum aktuellen Zustand des Codes. |

### Welche Herausforderungen können bei der Implementierung und im Betrieb von CI auftreten?

| Nachteil | Beschreibung |
| --- | --- |
| Einrichtungsaufwand | Die Pipeline und die Tests müssen zuerst erstellt werden. |
| Wartungsaufwand | Die Pipeline muss bei Änderungen am Projekt angepasst werden. |
| Lernaufwand | Entwickler müssen sich mit den CI-Werkzeugen vertraut machen. |
| Ressourcenverbrauch | Automatisierte Builds und Tests benötigen Rechenleistung. |
| Abhängigkeit von Tests | Unvollständige Tests können dazu führen, dass Fehler unentdeckt bleiben. |

### Wie beeinflusst CI langfristig die Produktqualität und den Workflow in einem Team?

Durch regelmässige automatisierte Tests können Fehler frühzeitig erkannt werden. Das Team erhält schneller Feedback und muss weniger Zeit für manuelle Überprüfungen aufwenden.

Langfristig kann dadurch die Qualität der Software verbessert werden. Voraussetzung dafür ist, dass die Tests zuverlässig sind und fehlgeschlagene Builds zeitnah behoben werden.

### Beispiel

Ein Entwickler verändert eine bestehende Funktion und pusht seinen Code auf GitHub. Anschliessend startet die CI-Pipeline automatisch den Build und führt die Tests aus. Falls ein Test fehlschlägt, kann der Entwickler den Fehler beheben, bevor die Änderung in den Main-Branch übernommen wird.

### Transfer zu unserem Projekt (P3)

Für unser Projekt «Band und Alben» können wir GitHub Actions verwenden. Bei einem Push oder Pull Request soll die Pipeline automatisch gestartet werden und unser Backend bauen und testen.

Wir können zwei Pipeline-Varianten vergleichen:

- Build und Tests innerhalb eines gemeinsamen Jobs.
- Build und Tests innerhalb separater Jobs.

Dabei vergleichen wir die Laufzeit, Stabilität, Korrektheit und Nachvollziehbarkeit.

### Quellen

- [Martin Fowler – Continuous Integration](https://www.martinfowler.com/articles/continuousIntegration.html)
- [Atlassian – Continuous Integration](https://www.atlassian.com/continuous-delivery/continuous-integration)

## 3. Was ist Continuous Testing und wie wird es umgesetzt?

_Geschrieben von Levin_

_- Wie unterscheidet sich Continuous Testing von traditionellen Testmethoden?_
_- Welche Rolle spielt Continuous Testing im Entwicklungszyklus?_
_- Welche Arten von Tests werden dabei typischerweise automatisiert, und wie wird ihre Effektivität sichergestellt?_

…

**Bei uns im Projekt:** …

**Quellen:**
- …

## 4. Was ist eine Branching-Strategie und welches sind die bekanntesten Ansätze?

_Geschrieben von Leart_

### Warum sind Branching-Strategien für die Versionskontrolle wichtig?

Eine Branching-Strategie legt fest, welche Branches es gibt, wofür sie da sind und wie Änderungen zurück in `main` kommen. Ohne klare Regeln arbeitet jeder anders, Branches bleiben lange offen und es entstehen grosse Merge-Konflikte. Mit einer Strategie bleibt `main` geschützt, Code Reviews sind möglich und die CI-Pipeline weiss, auf welchen Branches sie laufen soll.

### Welche Branching-Strategien werden häufig verwendet, und worin unterscheiden sie sich?

Die bekanntesten Ansätze sind GitHub Flow, GitFlow und Trunk-Based Development. Bei GitHub Flow gibt es nur `main` und kurze Feature-Branches, die über einen Pull Request zurückgemergt werden. GitFlow hat zusätzlich einen dauerhaften `develop`-Branch sowie `release`- und `hotfix`-Branches.

| | Trunk-Based | GitHub Flow | GitFlow |
| --- | --- | --- | --- |
| Dauerhafte Branches | nur `main` | nur `main` | `main` und `develop` |
| Feature-Branches | höchstens 1–2 Tage | kurz | oft mehrere Wochen |
| Releases | mehrmals täglich | täglich bis wöchentlich | geplant, seltener |
| Aufwand | gering, braucht aber gute Tests | gering | hoch |

### Wie beeinflussen unterschiedliche Strategien die Code-Organisation und den Arbeitsfluss in Teams?

GitFlow gibt viel Struktur vor und eignet sich, wenn mehrere Versionen gepflegt werden müssen. Weil Features aber lange auf eigenen Branches liegen, merkt das Team erst spät, ob der Code zusammenpasst. Bei kurzen Branches wie in GitHub Flow integriert das Team öfter, die Konflikte bleiben klein und Reviews gehen schneller. Dafür muss `main` immer lauffähig sein.

### Trunk Based Development im Vergleich

Bei Trunk-Based Development arbeiten alle auf einem Branch, dem Trunk (`main`), entweder direkt oder mit Branches, die höchstens ein bis zwei Tage leben. Bei jedem Commit läuft CI, damit `main` jederzeit releasebereit ist. Unfertige Features werden mit Feature Flags versteckt. Das ergibt wenige Konflikte und schnelle Deployments, funktioniert aber nur mit guten automatischen Tests. Darum wird oft empfohlen, mit GitHub Flow zu starten und erst später zu Trunk-Based zu wechseln.

**Bei uns im Projekt:** Wir arbeiten nach GitHub Flow. `main` ist durch ein Ruleset geschützt, und jede Aufgabe bekommt einen kurzen Branch mit der Task-Nummer, zum Beispiel `t3/59-branching-merge`. Für Trunk-Based fehlt uns noch die Testabdeckung, und GitFlow wäre für unser kleines Team zu viel Aufwand.

**Quellen:**
- [TBZ M324 – T3 Theorie Continuous Integration](https://ch-tbz-it.gitlab.io/Stud/m324/Projekt/T3_Theorie_Continuous_Integration/)
- [AWS Prescriptive Guidance – Git branching strategies](https://docs.aws.amazon.com/prescriptive-guidance/latest/choosing-git-branch-approach/git-branching-strategies.html)
- [dev.to – Git Branching Strategies: Trunk-Based vs GitFlow vs GitHub Flow](https://dev.to/instadevops/git-branching-strategies-trunk-based-vs-gitflow-vs-github-flow-4ejb)

## 5. Wie kann man Commits und Branches mit User Stories verknüpfen?

_Geschrieben von Leon, nach einem Review durch Claude (KI) ergänzt_

### Warum verknüpfen?

Das Verknüpfen ist für alle im Team wichtig. Der PO sieht direkt in der User Story, welche Branches, Commits und Pull Requests dazugehören, und auch, welche Tasks mit der Story verbunden sind. Dadurch bekommt er ein besseres Gefühl dafür, wie weit der Auftrag ist.

Auch für die Entwickler hilft es. Ein Beispiel: Ich habe in einer Woche fünf Aufgaben gleichzeitig und muss bei einer auf das Code Review eines Arbeitskollegen warten. Also fange ich mit der nächsten an. Wenn ich zurückkomme, sehe ich dank der Verknüpfung sofort, welche Pull Requests alle zu dieser Story gehören. So vergesse ich beim Deployen nichts. Ausserdem hilft es später bei der Fehlersuche, weil man nachvollziehen kann, warum etwas geändert wurde.

### Was passiert, wenn man es nicht macht?

Dann geht schnell etwas unter. Mir ist das selbst einmal passiert: Ich habe ein komplett neues Feature eingebaut und dabei Frontend und Backend veröffentlicht, aber die Infrastruktur (Bicep) vergessen. Auf Prod sah alles gut aus, aber die neuen Endpoints haben nicht funktioniert. Wenn so etwas zu lange live ist, kann das grossen Schaden anrichten. Wären alle Teile an derselben Story verknüpft gewesen, hätte ich gesehen, dass ein Teil fehlt.

### Namenskonventionen

Ich kenne vor allem zwei Arten:

| Art | Beispiel | Vorteil |
|-----|----------|---------|
| Typ und Beschreibung im Branchnamen | `feature/15-band-erfassen` | Man sieht sofort, worum es geht |
| Nummer im Vordergrund | `#0012/issue` (davon gibt es mehrere Varianten) | Lässt sich gut verfolgen |

Ich persönlich mag die Variante mit der Nummer lieber, weil man sie gut tracken kann. Einem Arbeitskollegen kann ich zum Beispiel einfach die Nummer schicken.

### Wie Tools das unterstützen

- **GitHub (`Closes #15` im Pull Request):** GitHub verknüpft den Pull Request direkt mit der Aufgabe #15. Sobald der Code gemergt wird, schliesst GitHub das Issue automatisch. Man muss es also nicht mehr von Hand schliessen.
- **Azure DevOps (`AB#1234` im Commit oder direkt im PR verknüpfen):** Das verknüpft die Code-Änderungen mit dem passenden Ticket auf dem Board. So sieht das ganze Team im Ticket, was genau programmiert wurde, und beim Abschliessen des PRs wandert die Aufgabe meist automatisch auf „Done“.

In meiner Firma geht alles von der User Story aus. Dort werden die Tasks erstellt, und die Commits und Pull Requests werden mit ihr verknüpft. So ist passend zur Auftragserklärung alles miteinander verbunden.

**Bei uns im Projekt:** Wir bauen das ähnlich auf wie in meiner Firma. Wir arbeiten mit dem Kanban-Board in GitHub, und Pull Requests und Tasks werden mit den Issues verbunden, sodass alles auf dem Board sichtbar ist.

**Quellen:**
- GitHub Docs, Linking a pull request to an issue: https://docs.github.com/en/issues/tracking-your-work-with-issues/using-issues/linking-a-pull-request-to-an-issue
- GitHub Docs, Using keywords in issues and pull requests (Closing Keywords): https://docs.github.com/en/get-started/writing-on-github/working-with-advanced-formatting/using-keywords-in-issues-and-pull-requests
- Eigene Erfahrung aus dem Betrieb

## 6. Welche Merge-Strategien gibt es und wann werden sie verwendet?

_Geschrieben von Leart_

### Welche Ansätze gibt es, um Änderungen aus einem Branch in einen anderen zu integrieren?

Beim **Merge-Commit** bleiben alle Commits erhalten, und Git erstellt zusätzlich einen Merge-Commit. Bei **Squash and Merge** werden alle Commits zu einem einzigen zusammengefasst. Bei **Rebase and Merge** werden die Commits einzeln auf den Zielbranch gesetzt, ohne Merge-Commit und mit neuen Commit-IDs.

### Wie beeinflussen unterschiedliche Merge-Strategien die Historie und die Nachvollziehbarkeit von Änderungen?

| Strategie | Historie | Nachvollziehbarkeit |
| --- | --- | --- |
| Merge-Commit | mit Verzweigungen | sehr gut, alle Schritte sichtbar |
| Squash and Merge | linear, ein Commit pro Feature | übersichtlich, Zwischenschritte fehlen in `main` |
| Rebase and Merge | linear, alle Commits | Schritte sichtbar, Herkunft aus dem Branch nicht mehr |

### Unter welchen Umständen wird welche Strategie bevorzugt?

Ein Merge-Commit lohnt sich bei grossen Features, bei denen jeder einzelne Commit wichtig ist. Squash passt, wenn ein Pull Request eine einzige Änderung mit vielen kleinen Fix-Commits ist. Rebase nimmt man, wenn man eine lineare Historie will und die Commits schon sauber sind.

**Bei uns im Projekt:** Wir nutzen Squash and Merge. So wird jeder Pull Request zu einem Commit in `main`, und man sieht sofort, welche Task welche Änderung gebracht hat. Die Zwischencommits bleiben im Pull Request auf GitHub sichtbar.

**Quellen:**
- [GitHub Docs – About pull request merges](https://docs.github.com/en/pull-requests/reference/pull-request-merges)
- [Atlassian – Pull request merge strategies: the great debate](https://www.atlassian.com/blog/jira-service-management/pull-request-merge-strategies-the-great-debate)
- [GitLab Docs – Merge methods](https://docs.gitlab.com/user/project/merge_requests/methods)

## 7. Was ist Semantic Versioning und wie wird es eingesetzt?

_Geschrieben von Rana_

### Wie hilft Semantic Versioning bei der Verwaltung von Software-Versionen?

Semantic Versioning (SemVer) ist ein standardisiertes System zur Vergabe von Versionsnummern. Anhand der Versionsnummer können Entwickler erkennen, welche Art von Änderungen vorgenommen wurde und ob diese mit der bisherigen API kompatibel sind.

Dadurch können unterschiedliche Entwicklungsstände besser unterschieden und Software-Abhängigkeiten einfacher verwaltet werden.

### Welche Konventionen werden bei Semantic Versioning angewendet?

Eine Versionsnummer besteht aus drei Teilen:

`MAJOR.MINOR.PATCH`

| Versionstyp | Beispiel | Beschreibung |
| --- | --- | --- |
| MAJOR | 1.0.0 → 2.0.0 | Inkompatible Änderungen an der API. |
| MINOR | 1.0.0 → 1.1.0 | Neue Funktionen, die abwärtskompatibel sind. |
| PATCH | 1.0.0 → 1.0.1 | Abwärtskompatible Fehlerbehebungen. |

Bei einer Erhöhung der Major-Version werden Minor und Patch auf null zurückgesetzt. Bei einer Erhöhung der Minor-Version wird Patch auf null zurückgesetzt.

Während der anfänglichen Entwicklung können Versionen wie `0.1.0` verwendet werden. Vorabversionen können beispielsweise als `1.0.0-beta.1` gekennzeichnet werden.

### Warum ist Semantic Versioning wichtig für die Kompatibilität und Kommunikation von Änderungen?

Semantic Versioning ermöglicht es Entwicklern, anhand der Versionsnummer einzuschätzen, welche Auswirkungen ein Update haben kann.

Bei einer stabilen API sollten Minor- und Patch-Updates keine bestehenden Funktionen inkompatibel verändern. Bei einem Major-Update müssen Entwickler möglicherweise ihren eigenen Code anpassen.

Dadurch werden Änderungen transparenter und Updates besser planbar. Semantic Versioning ersetzt jedoch keine Tests oder Dokumentation.

### Transfer zu unserem Projekt (P3b)

Für unser Projekt können wir Semantic Versioning verwenden, um unsere veröffentlichten Artefakte eindeutig zu kennzeichnen.

Nach einem erfolgreichen Build und erfolgreichen Tests könnte unsere Pipeline ein versioniertes Docker-Image in der GitHub Container Registry veröffentlichen.

Beispiel:

- `band-und-alben:1.0.0`
- `band-und-alben:1.0.1`
- `band-und-alben:1.1.0`
- `band-und-alben:2.0.0`

Dadurch können wir beim Deployment gezielt eine bestimmte Version verwenden. Sollte eine neue Version Probleme verursachen, können wir auf eine frühere Version zurückwechseln, sofern die Datenbank und weitere Abhängigkeiten kompatibel sind.

### Quellen

- [Semantic Versioning 2.0.0 – Offizielle Spezifikation](https://semver.org/lang/de/)
- [npm Docs – About Semantic Versioning](https://docs.npmjs.com/about-semantic-versioning/)

## 8. Mono- und Multirepo im Kontext von Microservices

_Geschrieben von Leon, nach einem Review durch Claude (KI) ergänzt_

### Was ist der Unterschied?

Bei einem **Monorepo** liegt alles in einem einzigen Repository: Frontend, Backend und Infrastruktur (zum Beispiel Bicep). Es ist sozusagen der ganze Körper an einem Ort. Bei einem **Multirepo** ist alles getrennt: ein Repo fürs Frontend, eins fürs Backend und so weiter.

Bei Microservices heisst das in unserem Beispiel: Im Monorepo liegen beide Services (Band-Service und Album-Service) in einem Repo, im Multirepo hat jeder Service sein eigenes Repo.

### Vor- und Nachteile

| | Monorepo | Multirepo |
|---|---|---|
| **Vorteile** | Der Start geht schneller. Testen ist viel angenehmer. KI-Tools sehen alles auf einen Blick statt nur Bruchstücke. Das Deployment wird einfacher. | Services können einzeln veröffentlicht werden. Jeder Service kann eigene Versionsnummern haben. Zugriffsrechte lassen sich pro Repo genau festlegen. Die Pipelines bleiben klein und schnell, weil immer nur dieser eine Service gebaut wird. |
| **Nachteile** | Alles muss durch dieselbe Pipeline und dieselben Regeln, und oft baut das System alles neu, obwohl sich nur ein Service geändert hat. Manchmal muss man auf Arbeitskollegen warten. | Am Anfang muss man viel mehr Zeit investieren. |

Merge-Konflikte liegen übrigens nicht am Monorepo. Sie passieren einfach, wenn zwei Leute gleichzeitig an der gleichen Datei arbeiten.

### Skalierbarkeit und Zusammenarbeit

Wenn ein Monorepo riesig wird und immer mehr Leute gleichzeitig daran arbeiten, wird alles träge: Das Herunterladen dauert ewig, die Builds werden langsam, und alle stehen sich bei Änderungen gegenseitig auf den Füssen. Multirepos kommen mit vielen Teams oft besser klar, weil jedes Team sein eigenes, kleines Repo hat und unabhängig arbeiten kann, ohne auf andere warten zu müssen.

### Erfahrung aus meiner Firma

Bei uns war es früher ein Multirepo. Wegen KI wurde es zu einem Monorepo umgebaut. Seitdem erledigen wir unsere Arbeit viel schneller, weil wir der KI mehr Kontext geben können.

**Bei uns im Projekt:** Wir haben uns für ein Monorepo entschieden (`Code/band-service` und `Code/album-service` im selben Repository). So können wir das Testen vereinfachen und alles in einem Repo managen. Das macht die Arbeit am Anfang einfacher, auch für die Lehrperson. Bei einem Multirepo hätten wir am Anfang viel mehr Zeit investieren müssen, die wir nicht haben. Für die Zusammenarbeit ändert sich bei uns nicht viel. Am Anfang kann es schwierig werden, weil vieles neu ist und jeder seine Änderungen reinmergen will. Das kann zu Merge-Konflikten führen, wenn wir an denselben Dateien arbeiten, aber das kriegen wir hin.

**Quellen:**
- https://www.thoughtworks.com/insights/blog/agile-engineering-practices/monorepo-vs-multirepo
- Eigene Erfahrung aus dem Betrieb
- …

## 9. Was ist ein Artifact-Repository und welche Aufgaben erfüllt es?

_Geschrieben von Ajna_

_- Welche Rolle spielt ein Artifact-Repository in der Softwareentwicklung und im Bereitstellungsprozess?_
_- Welche Arten von Artefakten werden typischerweise in einem Repository verwaltet?_
_- Warum ist ein Artifact-Repository wichtig für CI/CD-Pipelines?_

…

**Bei uns im Projekt:** …

**Quellen:**
- …

## KI-Nachweis

Steht im [KI-Nachweis](../Dokumentation/KI-Nachweis.md). Wer bei seinem Thema KI nutzt, ergänzt dort den Eintrag zu T3.
