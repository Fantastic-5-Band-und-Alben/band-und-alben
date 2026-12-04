# T3 – Continuous Integration

_Bearbeitet von: … · Abgabe: Woche 3 (Lerncheck CI und Branching)_

## 1. Was ist Continuous Integration und wie wird es umgesetzt?

…

## 2. Vor- und Nachteile von CI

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

---

## 3. Was ist Continuous Testing und wie wird es umgesetzt?

…

## 4. Branching-Strategien (inkl. Trunk Based)

…

## 5. Commits und Branches mit User Stories verknüpfen

…

## 6. Merge-Strategien

…

## 7. Semantic Versioning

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


## Weitere Themen aus dem Auftrag

_Mono- vs. Multirepo bei Microservices, Artefakt-Repositories – siehe Auftrag T3._

…

## Transfer in unser Projekt (P3, P3b)

…

## Quellen

Mehrere Quellen pro Thema.

- …

## KI-Nachweis

Steht im [KI-Nachweis](../Dokumentation/KI-Nachweis.md) (ein Dokument für alle Abgaben).
