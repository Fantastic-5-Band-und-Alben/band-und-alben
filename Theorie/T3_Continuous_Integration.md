# T3 – Continuous Integration

_Bearbeitet von: Ajna (1, 9), Rana (2, 7), Levin (3), Leart (4, 6), Leon (5, 8) · Abgabe: Woche 3 (Lerncheck CI und Branching)_

> **So füllen wir das aus:** Jede Person schreibt nur unter ihr eigenes Thema, auf einem eigenen Branch, mit einem PR. Die Fragen in Kursiv stammen aus dem Auftrag. Sie müssen alle beantwortet werden. Pro Thema mindestens 2–3 Quellen, ganze Sätze, ein Beispiel oder Vergleich und der Bezug zu unserem Projekt (P3/P3b).

## 1. Was ist Continuous Integration (CI) und wie wird es umgesetzt?

_Geschrieben von Ajna_

### Welche Bedeutung hat Continuous Integration im Softwareentwicklungsprozess?

Continuous Integration bedeutet auf Deutsch kontinuierliche Integration. Entwickler integrieren ihre Codeänderungen regelmässig in eine gemeinsame Codebasis. Dabei wird der Code automatisch gebaut und getestet. Das Ziel ist es, möglichst früh festzustellen, ob neue Codeänderungen Fehler verursachen oder bestehende Funktionen beeinträchtigen. Ohne CI könnte es passieren, dass mehrere Entwickler über längere Zeit unabhängig voneinander programmieren und erst beim Zusammenführen feststellen, dass ihre Änderungen nicht miteinander funktionieren.

### Welche technischen Prozesse und Werkzeuge ermöglichen eine erfolgreiche Implementierung von CI?

Damit Continuous Integration erfolgreich umgesetzt werden kann, müssen Codeänderungen regelmässig integriert und automatisiert überprüft werden. Dafür werden verschiedene technische Prozesse und Werkzeuge eingesetzt.

#### Technische Prozesse

| Prozess       | Beschreibung                                                                                                                                      |
| ------------- | ------------------------------------------------------------------------------------------------------------------------------------------------- |
| Versionierung | Der Quellcode wird mit einem Versionskontrollsystem wie Git verwaltet. Dadurch können mehrere Entwickler gleichzeitig am selben Projekt arbeiten. |
| Trigger       | Bei einem Push oder Pull Request wird die CI-Pipeline automatisch gestartet.                                                                      |
| Build         | Der Quellcode wird automatisch gebaut und auf Build-Fehler überprüft.                                                                             |
| Testing       | Automatisierte Tests, beispielsweise Unit Tests und Integrationstests, überprüfen die Funktionalität der Software.                                |
| Codeanalyse   | Der Quellcode wird auf Qualitätsprobleme und mögliche Sicherheitslücken überprüft.                                                                |
| Feedback      | Die Entwickler erhalten eine Rückmeldung darüber, ob der Build und die Tests erfolgreich waren.                                                   |

#### Werkzeuge

- **Git:** Wird zur Versionsverwaltung des Quellcodes eingesetzt.
- **GitHub Actions:** Ermöglicht die Erstellung und automatische Ausführung von CI-Pipelines innerhalb von GitHub.
- **GitLab CI/CD:** Ermöglicht die Automatisierung von Builds, Tests und Deployments innerhalb von GitLab.
- **Azure DevOps Pipelines:** Ermöglicht die automatische Ausführung von Builds, Tests und Deployments.
- **Maven und Gradle:** Werden unter anderem zum Bauen von Java-Applikationen und zur Verwaltung von Abhängigkeiten eingesetzt.
- **JUnit:** Wird für automatisierte Tests von Java-Code verwendet.
- **SonarQube:** Unterstützt die Überprüfung der Codequalität und das Erkennen möglicher Sicherheitsprobleme.

#### Beispiel eines CI-Prozesses

![alt text](Bilder/image.png)
_Wurde selber erstellt mit Draw.io_

### Welche Rolle spielt CI in der Automatisierung und Zusammenarbeit in Teams?

Durch CI müssen Entwickler nicht nach jeder Änderung sämtliche Tests manuell durchführen. Die Pipeline übernimmt wiederkehrende Aufgaben automatisch.

Für die Zusammenarbeit bedeutet das:

- Fehler werden frühzeitig erkannt.
- Alle Entwickler erhalten Rückmeldungen zur Qualität ihrer Änderungen.
- Änderungen können regelmässig zusammengeführt werden.
- Qualitätsanforderungen können durch verpflichtende Pipeline-Checks durchgesetzt werden.
- Probleme bei der Integration verschiedener Codeänderungen werden reduziert.

**Bei uns im Projekt:**
In unserem Projekt verwenden wir dafür GitHub Actions. Wenn jemand einen Pull Request erstellt, startet automatisch der Workflow pflicht-check.yml. Dieser prüft beispielsweise, ob die vorgeschriebenen Dokumentationen und Nachweise ergänzt wurden. Nur wenn die Prüfungen erfolgreich sind, darf der Branch nach main gemergt werden. So stellen wir sicher, dass neue Änderungen die vereinbarten Anforderungen erfüllen und main in einem kontrollierten Zustand bleibt.

**Quellen:**

- [Microsoft Learn – Continuous Integration](https://learn.microsoft.com/en-us/devops/develop/what-is-continuous-integration)
- [Martin Fowler – Continuous Integration](https://martinfowler.com/articles/continuousIntegration.html)
- [GitHub Docs – Understanding GitHub Actions](https://docs.github.com/en/actions/get-started/understand-github-actions)

## 2. Was sind die Vor- und Nachteile von CI?

_Geschrieben von Rana_

Continuous Integration (CI) ermöglicht es, Codeänderungen regelmässig zusammenzuführen und automatisiert zu überprüfen. Dadurch können Fehler frühzeitig erkannt werden.

| Vorteil                 | Beschreibung                                                          |
| ----------------------- | --------------------------------------------------------------------- |
| Frühe Fehlererkennung   | Automatisierte Tests erkennen Fehler bereits nach einer Codeänderung. |
| Codequalität            | Bestehende Funktionen werden regelmässig überprüft.                   |
| Zeitersparnis           | Builds und Tests müssen nicht manuell durchgeführt werden.            |
| Weniger Merge-Konflikte | Änderungen werden häufiger zusammengeführt.                           |
| Zusammenarbeit          | Alle Entwickler erhalten Feedback zum aktuellen Zustand des Codes.    |

### Welche Herausforderungen können bei der Implementierung und im Betrieb von CI auftreten?

| Nachteil               | Beschreibung                                                             |
| ---------------------- | ------------------------------------------------------------------------ |
| Einrichtungsaufwand    | Die Pipeline und die Tests müssen zuerst erstellt werden.                |
| Wartungsaufwand        | Die Pipeline muss bei Änderungen am Projekt angepasst werden.            |
| Lernaufwand            | Entwickler müssen sich mit den CI-Werkzeugen vertraut machen.            |
| Ressourcenverbrauch    | Automatisierte Builds und Tests benötigen Rechenleistung.                |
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

### Was ist der Unterschied zwischen traditionellem Testen und Continuous Testing?

Beim traditionellen Testen wird die Software meistens erst am Ende der Entwicklung richtig getestet. Das bedeutet, dass Fehler manchmal erst spät entdeckt werden. Wenn zu diesem Zeitpunkt schon viele andere Funktionen darauf aufbauen, kann es aufwendiger werden, den Fehler zu finden und zu beheben.

Bei Continuous Testing werden die Tests direkt in den Entwicklungsprozess eingebaut. Wenn ein Entwickler eine Änderung committet oder einen Pull Request erstellt, können die Tests automatisch gestartet werden. So sieht man schneller, ob etwas nicht funktioniert.

Der grosse Vorteil ist, dass Fehler früher gefunden werden. Dadurch kann man sie meistens einfacher beheben und muss nicht erst am Ende des Projekts viele Probleme auf einmal lösen.

| Punkt | Traditionelles Testen | Continuous Testing |
| ----- | --------------------- | ------------------ |
| Zeitpunkt | Eher am Ende | Während der Entwicklung |
| Wer testet? | Oft ein Testteam | Entwickler und automatische Tests |
| Feedback | Kann länger dauern | Meistens schnell |
| Fehler beheben | Oft aufwendiger | Meistens einfacher |
| Risiko beim Release | Eher höher | Durch frühe Tests geringer |

### Welche Rolle hat Continuous Testing im Entwicklungszyklus?

Continuous Testing gehört zu Continuous Integration und Continuous Delivery. Dabei wird jede Änderung am Code möglichst früh überprüft.

Eine Pipeline kann zum Beispiel so ablaufen:

1. Ein Entwickler macht eine Änderung und pusht sie auf GitHub.
2. Das Projekt wird gebaut.
3. Die Unit-Tests werden ausgeführt.
4. Danach werden die Integrationstests gestartet.
5. Weitere Tests können ausgeführt werden.
6. Wenn alle erforderlichen Checks erfolgreich sind, kann die Änderung weitergegeben und später veröffentlicht werden.

Die Tests funktionieren dabei wie eine Kontrolle. Man nennt das auch Quality Gate. Wenn ein Test fehlschlägt, sieht man das direkt in der Pipeline.

Ein Pull Request kann zusätzlich so eingestellt werden, dass er erst gemergt werden darf, wenn alle verpflichtenden Checks erfolgreich sind. Dadurch wird verhindert, dass fehlerhafter Code einfach in den Hauptbranch kommt.

### Welche Testarten gibt es und was macht sie wirksam?

Es gibt verschiedene Arten von Tests. Eine bekannte Darstellung dafür ist die Testpyramide.

**Unit-Tests:**

Bei Unit-Tests wird eine einzelne Funktion oder Komponente getestet. Dabei werden andere Services oder Datenbanken normalerweise nicht direkt verwendet. Diese Tests sind schnell und helfen, Fehler in einzelnen Funktionen zu finden.

**Integrationstests:**

Bei Integrationstests wird überprüft, ob verschiedene Komponenten richtig miteinander funktionieren. Man testet also nicht nur eine einzelne Funktion, sondern auch die Kommunikation zwischen mehreren Teilen des Systems.

**End-to-End-Tests:**

Diese Tests prüfen einen ganzen Ablauf über mehrere Systemteile hinweg.

Die Testpyramide zeigt, dass man viele Unit-Tests, weniger Integrationstests und nur wenige End-to-End-Tests haben sollte. Das liegt daran, dass Unit-Tests schneller und einfacher auszuführen sind. Die anderen Tests brauchen meistens mehr Zeit und sind aufwendiger.

Damit Tests sinnvoll sind, müssen sie auch zuverlässig sein. Sie sollten möglichst schnell laufen und nicht zufällig einmal funktionieren und einmal fehlschlagen. Ausserdem sollte man nicht nur testen, ob etwas funktioniert, sondern auch, was passiert, wenn etwas schiefgeht. Eine hohe Testabdeckung allein reicht nicht aus, weil damit noch nicht garantiert ist, dass die Tests auch die richtigen Ergebnisse überprüfen.

### Bei uns im Projekt

In unserem Projekt wird das Thema Testing vor allem in P2 und P3 behandelt. In P2 sollen pro Endpoint zwei bis drei Unit-Tests geschrieben werden. Diese Tests sollen unabhängig laufen, also ohne eine echte Datenbank oder andere Services zu verwenden.

Als Integrationstest ist US3 → US2 (#30) geplant. Dabei soll geprüft werden, ob der Album-Service richtig mit dem Band-Service kommunizieren kann. Es sollen verschiedene Situationen getestet werden: Die Band existiert, die Band existiert nicht oder der Band-Service ist nicht erreichbar. So soll geprüft werden, ob der Album-Service auch mit Fehlern des anderen Services richtig umgehen kann.

Ein End-to-End-Test geht noch einen Schritt weiter. Dabei wird ein kompletter Ablauf vom Client bis zu den Datenbanken getestet. In unserem Projekt könnte man mit Docker Compose zuerst eine Band über US1 erfassen, diese anschliessend über US2 wieder auslesen und danach über US3 ein Album für diese Band erstellen. Dabei werden beide Services und beide Datenbanken verwendet. So wird überprüft, ob der ganze Ablauf funktioniert und die Daten richtig gespeichert werden.

In P3 ist geplant, die Tests mit GitHub Actions automatisch auszuführen. Dadurch müssen die Tests nicht jedes Mal von Hand gestartet werden. Später könnte ein verpflichtender Status Check dafür sorgen, dass ein Pull Request erst gemergt werden kann, wenn alle wichtigen Tests erfolgreich waren.

Unser aktueller Pflicht-Check ist kein Test-Check. Er überprüft unter anderem das Projektlog und den KI-Nachweis. Er zeigt zwar ebenfalls das Prinzip eines Quality Gates, prüft aber nicht direkt den Code.

### Quellen

**1. Martin Fowler – The Practical Test Pyramid**

https://martinfowler.com/articles/practical-test-pyramid.html

Daraus habe ich den Aufbau der Testpyramide und die Unterschiede zwischen den verschiedenen Testarten verwendet.

**2. Atlassian – Software Testing in Continuous Delivery**

https://www.atlassian.com/continuous-delivery/software-testing

Diese Quelle erklärt, weshalb automatisierte Tests während der Entwicklung sinnvoll sind und wie sie in eine Pipeline eingebaut werden können.

**3. GitHub – About Status Checks**

https://docs.github.com/en/pull-requests/collaborating-with-pull-requests/collaborating-on-repositories-with-code-quality-features/about-status-checks

Diese Dokumentation erklärt, wie Status Checks funktionieren und wie man verhindern kann, dass ein Pull Request trotz fehlgeschlagener Prüfungen gemergt wird.

## 4. Was ist eine Branching-Strategie und welches sind die bekanntesten Ansätze?

_Geschrieben von Leart_

### Warum sind Branching-Strategien für die Versionskontrolle wichtig?

Eine Branching-Strategie legt fest, welche Branches es gibt, wofür sie da sind und wie Änderungen zurück in `main` kommen. Ohne klare Regeln arbeitet jeder anders, Branches bleiben lange offen und es entstehen grosse Merge-Konflikte. Mit einer Strategie bleibt `main` geschützt, Code Reviews sind möglich und die CI-Pipeline weiss, auf welchen Branches sie laufen soll.

### Welche Branching-Strategien werden häufig verwendet, und worin unterscheiden sie sich?

Die bekanntesten Ansätze sind GitHub Flow, GitFlow und Trunk-Based Development. Bei GitHub Flow gibt es nur `main` und kurze Feature-Branches, die über einen Pull Request zurückgemergt werden. GitFlow hat zusätzlich einen dauerhaften `develop`-Branch sowie `release`- und `hotfix`-Branches.

|                     | Trunk-Based                     | GitHub Flow             | GitFlow              |
| ------------------- | ------------------------------- | ----------------------- | -------------------- |
| Dauerhafte Branches | nur `main`                      | nur `main`              | `main` und `develop` |
| Feature-Branches    | höchstens 1–2 Tage              | kurz                    | oft mehrere Wochen   |
| Releases            | mehrmals täglich                | täglich bis wöchentlich | geplant, seltener    |
| Aufwand             | gering, braucht aber gute Tests | gering                  | hoch                 |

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

| Art                                 | Beispiel                                        | Vorteil                         |
| ----------------------------------- | ----------------------------------------------- | ------------------------------- |
| Typ und Beschreibung im Branchnamen | `feature/15-band-erfassen`                      | Man sieht sofort, worum es geht |
| Nummer im Vordergrund               | `#0012/issue` (davon gibt es mehrere Varianten) | Lässt sich gut verfolgen        |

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

| Strategie        | Historie                       | Nachvollziehbarkeit                                   |
| ---------------- | ------------------------------ | ----------------------------------------------------- |
| Merge-Commit     | mit Verzweigungen              | sehr gut, alle Schritte sichtbar                      |
| Squash and Merge | linear, ein Commit pro Feature | übersichtlich, Zwischenschritte fehlen in `main`      |
| Rebase and Merge | linear, alle Commits           | Schritte sichtbar, Herkunft aus dem Branch nicht mehr |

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

| Versionstyp | Beispiel      | Beschreibung                                 |
| ----------- | ------------- | -------------------------------------------- |
| MAJOR       | 1.0.0 → 2.0.0 | Inkompatible Änderungen an der API.          |
| MINOR       | 1.0.0 → 1.1.0 | Neue Funktionen, die abwärtskompatibel sind. |
| PATCH       | 1.0.0 → 1.0.1 | Abwärtskompatible Fehlerbehebungen.          |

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

|               | Monorepo                                                                                                                                                                            | Multirepo                                                                                                                                                                                                                                     |
| ------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| **Vorteile**  | Der Start geht schneller. Testen ist viel angenehmer. KI-Tools sehen alles auf einen Blick statt nur Bruchstücke. Das Deployment wird einfacher.                                    | Services können einzeln veröffentlicht werden. Jeder Service kann eigene Versionsnummern haben. Zugriffsrechte lassen sich pro Repo genau festlegen. Die Pipelines bleiben klein und schnell, weil immer nur dieser eine Service gebaut wird. |
| **Nachteile** | Alles muss durch dieselbe Pipeline und dieselben Regeln, und oft baut das System alles neu, obwohl sich nur ein Service geändert hat. Manchmal muss man auf Arbeitskollegen warten. | Am Anfang muss man viel mehr Zeit investieren.                                                                                                                                                                                                |

Merge-Konflikte liegen übrigens nicht am Monorepo. Sie passieren einfach, wenn zwei Leute gleichzeitig an der gleichen Datei arbeiten.

### Skalierbarkeit und Zusammenarbeit

Wenn ein Monorepo riesig wird und immer mehr Leute gleichzeitig daran arbeiten, wird alles träge: Das Herunterladen dauert ewig, die Builds werden langsam, und alle stehen sich bei Änderungen gegenseitig auf den Füssen. Multirepos kommen mit vielen Teams oft besser klar, weil jedes Team sein eigenes, kleines Repo hat und unabhängig arbeiten kann, ohne auf andere warten zu müssen.

### Erfahrung aus meiner Firma

Bei uns war es früher ein Multirepo. Wegen KI wurde es zu einem Monorepo umgebaut. Seitdem erledigen wir unsere Arbeit viel schneller, weil wir der KI mehr Kontext geben können.

**Bei uns im Projekt:** Wir haben uns für ein Monorepo entschieden (`Code/band-service` und `Code/album-service` im selben Repository). So können wir das Testen vereinfachen und alles in einem Repo managen. Das macht die Arbeit am Anfang einfacher, auch für die Lehrperson. Bei einem Multirepo hätten wir am Anfang viel mehr Zeit investieren müssen, die wir nicht haben. Für die Zusammenarbeit ändert sich bei uns nicht viel. Am Anfang kann es schwierig werden, weil vieles neu ist und jeder seine Änderungen reinmergen will. Das kann zu Merge-Konflikten führen, wenn wir an denselben Dateien arbeiten, aber das kriegen wir hin.

**Quellen:**

- https://www.thoughtworks.com/insights/blog/agile-engineering-practices/monorepo-vs-multirepo
- Eigene Erfahrung aus dem Betrieb
- https://www.atlassian.com/git/tutorials/monorepos

## 9. Was ist ein Artifact-Repository und welche Aufgaben erfüllt es?

_Geschrieben von Ajna_

Ein Artifact-Repository ist ein zentraler Speicherort, in dem Softwarepakete und Build-Ergebnisse gespeichert, versioniert und verwaltet werden. Ein Artefakt kann beispielsweise eine JAR-Datei sein, die beim Build einer Java-Applikation entsteht.

### Welche Rolle spielt ein Artifact-Repository in der Softwareentwicklung und im Bereitstellungsprozess?

- Build-Ergebnisse und Softwarepakete werden zentral gespeichert
- Unterschiedliche Versionen einer Software werden verwaltet
- Entwickler und Pipelines können auf bereits erstellte Artefakte zugreifen
- Zugriffsrechte können zentral verwaltet werden
- Bei Problemen kann eine frühere Version erneut bereitgestellt werden (Rollback). Die Software muss dadurch nicht für jedes Deployment erneut gebaut werden.

### Welche Arten von Artefakten werden typischerweise in einem Repository verwaltet?

| Artefakt        | Beispiel       | Verwendung                          |
| --------------- | -------------- | ----------------------------------- |
| Java-Paket      | `.jar`, `.war` | Java-Applikationen und Bibliotheken |
| Container Image | Docker Image   | Containerisierte Applikationen      |
| npm-Paket       | `.tgz`         | JavaScript-Pakete                   |
| Python-Paket    | `.whl`         | Python-Pakete                       |
| Archiv          | `.zip`         | Zusammengefasste Build-Ergebnisse   |

### Warum ist ein Artifact-Repository wichtig für CI/CD-Pipelines?

Ein Artifact-Repository kann die CI-Pipeline mit der CD-Pipeline verbinden. Die CI-Pipeline baut und testet die Software. Nach erfolgreichen Prüfungen wird das Artefakt veröffentlicht. Die CD-Pipeline kann dieses Artefakt später abrufen und bereitstellen.

Das Prinzip **Build once, deploy many** bedeutet, dass die Software einmal gebaut und dasselbe Artefakt in verschiedenen Umgebungen bereitgestellt wird.

Vorteile:

- Die Software muss nicht für jedes Deployment erneut gebaut werden.
- Dasselbe geprüfte Artefakt kann in verschiedenen Umgebungen verwendet werden.
- Die bereitgestellte Version ist nachvollziehbar.
- Frühere Versionen können bei Bedarf erneut bereitgestellt werden.

##### Mögliche Umsetzung im Projekt:

- Für die Microservices werden beispielsweise Docker Images erstellt.
- Die Artefakte werden erst nach erfolgreichen Builds und Tests veröffentlicht.
- Als möglicher Speicherort wird die GitHub Container Registry verwendet.
- Die Artefakte werden eindeutig versioniert, beispielsweise anhand der Version.
- Die gespeicherten Artefakte können später für Deployments verwendet werden.

**Quellen:**

- [IBM – Artifact Repository](https://www.ibm.com/docs/en/z-devops-guide?topic=learn-artifact-repository)
- [JFrog – Artifact Management](https://jfrog.com/artifact-management/)
- [Microsoft – Azure Artifacts](https://learn.microsoft.com/en-us/azure/devops/artifacts/overview?view=azure-devops)

## KI-Nachweis

Steht im [KI-Nachweis](../Dokumentation/KI-Nachweis.md). Wer bei seinem Thema KI nutzt, ergänzt dort den Eintrag zu T3.
