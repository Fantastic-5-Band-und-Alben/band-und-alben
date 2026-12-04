# T2 – DevOps-Prozesse

_Bearbeitet von: Ajna (Teil 1–3), Leart (Ergänzungen in Teil 1 und 3, Teil 4, Transfer) · Abgabe: Woche 2 (FG1)_

> Von Hand geschrieben. Grammatik und Satzstellung hat danach Claude (KI) überarbeitet. Bei jedem Abschnitt steht, wer ihn geschrieben hat.

## 1. Was ist der SDLC und wie gliedert er sich?

_Geschrieben von Ajna_

Der Software Development Life Cycle (SDLC) beschreibt den gesamten Lebenszyklus einer Software – von der ersten Idee über die Entwicklung bis zum Betrieb und zur Wartung. Sein Ziel ist es, Software strukturiert, effizient und in guter Qualität zu entwickeln.

### Phasen des SDLC

| Phase                             | Beschreibung                                                               |
| --------------------------------- | -------------------------------------------------------------------------- |
| 1. Planung (Planning)             | Ziele, Zeitplan, Kosten und benötigte Ressourcen festlegen.                |
| 2. Anforderungsanalyse (Analysis) | Ermitteln, welche Funktionen und Anforderungen die Software erfüllen muss. |
| 3. Entwurf (Design)               | Architektur, Datenbank, Schnittstellen und Benutzeroberfläche planen.      |
| 4. Entwicklung (Implementation)   | Die geplanten Funktionen programmieren.                                    |
| 5. Testen (Testing)               | Die Software auf Fehler, Sicherheit und Funktionalität überprüfen.         |
| 6. Bereitstellung (Deployment)    | Die Software in der Zielumgebung veröffentlichen.                          |
| 7. Wartung (Maintenance)          | Fehler beheben, Updates durchführen und die Software weiterentwickeln.     |

Je nach Modell können die Phasen unterschiedlich benannt, wiederholt oder parallel durchgeführt werden. Am Ende des Lebenszyklus kann die Software auch ausser Betrieb genommen werden.

_Ergänzung von Leart_

Je nach Quelle sind die Phasen etwas anders. Splunk beginnt mit dem Sammeln und Analysieren der Anforderungen und endet mit Überwachung und Wartung. JFrog nennt zusätzlich die Idee am Anfang und die Ausserbetriebnahme am Ende. Die Phasen wiederholen sich oft, sobald an einer neuen Version gearbeitet wird.

### Wie wird der SDLC in einem Projekt angewendet und gesteuert?

Der SDLC dient als Grundlage für die Organisation eines Softwareprojekts. Aufgaben, Verantwortlichkeiten, Anforderungen und Fortschritte werden beispielsweise über ein Kanban-Board, Tickets, Meilensteine und regelmässige Besprechungen gesteuert. Tests und Code-Reviews helfen dabei, die Qualität sicherzustellen.

Es gibt unterschiedliche Vorgehensmodelle:

- **Wasserfallmodell:** Die Phasen werden hauptsächlich nacheinander durchgeführt.
- **Agile Entwicklung (z. B. Scrum):** Die Phasen werden in kurzen Iterationen wiederholt. Anforderungen können laufend angepasst werden.

## 2. Was ist der DevOps Lifecycle und wie ist er strukturiert?

_Geschrieben von Ajna_

Der DevOps Lifecycle beschreibt einen kontinuierlichen Prozess, der die Softwareentwicklung (Development, Dev) und den IT-Betrieb (Operations, Ops) miteinander verbindet. Im Mittelpunkt stehen die Zusammenarbeit, Automatisierung und kontinuierliche Verbesserung.

Damit ist gemeint, dass die Softwareentwicklung (Dev) und der IT-Betrieb (Ops) eng zusammenarbeiten, anstatt unabhängig voneinander zu arbeiten.

- **Development (Dev):** Ist für die Programmierung, Weiterentwicklung und das Testen der Software verantwortlich.
- **Operations (Ops):** Ist für die Bereitstellung, den Betrieb, die Überwachung und die Verfügbarkeit der Software verantwortlich.

Der DevOps Lifecycle folgt einem **iterativen und kontinuierlichen Ablauf**. Das bedeutet, dass die einzelnen Phasen nicht nur einmal durchlaufen, sondern regelmässig wiederholt werden. Die Software wird in kleinen Schritten entwickelt, getestet, bereitgestellt und verbessert.

### Phasen des DevOps Lifecycle

| Phase      | Beschreibung                                                             |
| ---------- | ------------------------------------------------------------------------ |
| 1. Plan    | Anforderungen und Aufgaben planen und priorisieren.                      |
| 2. Code    | Funktionen entwickeln und den Code versionieren, beispielsweise mit Git. |
| 3. Build   | Den Code automatisiert bauen und ausführbare Artefakte erstellen.        |
| 4. Test    | Automatisierte und gegebenenfalls manuelle Tests durchführen.            |
| 5. Release | Eine geprüfte Softwareversion für die Veröffentlichung vorbereiten.      |
| 6. Deploy  | Die Software in einer Zielumgebung bereitstellen.                        |
| 7. Operate | Die Software betreiben und ihre Verfügbarkeit sicherstellen.             |
| 8. Monitor | Fehler, Performance und Systemzustand überwachen und Feedback sammeln.   |

![DevOps Lifecycle als liegende Acht mit den Phasen Plan, Code, Build, Test, Release, Deploy, Operate und Monitor](Bilder/devops-lifecycle.svg)

_Abbildung: DevOps Lifecycle als liegende Acht. Links die Entwicklung (Dev), rechts der Betrieb (Ops). Eigene Darstellung, mit Claude (KI) erstellt, nach dem Phasenmodell von IBM: [What is the DevOps lifecycle?](https://www.ibm.com/think/topics/devops-lifecycle)_

Die Erkenntnisse aus dem Monitoring fliessen wieder in die Planung ein. Dadurch entsteht ein kontinuierlicher Kreislauf. Die genaue Einteilung der Phasen kann je nach DevOps-Modell variieren.

### Ziele des DevOps Lifecycle

- Schnellere und häufigere Bereitstellung neuer Funktionen.
- Automatisierung wiederkehrender Aufgaben durch CI/CD.
- Frühzeitiges Erkennen und Beheben von Fehlern.
- Höhere Zuverlässigkeit und kontinuierliche Verbesserung der Software.

**CI (Continuous Integration):** Codeänderungen werden regelmässig integriert und automatisiert geprüft.

**CD (Continuous Delivery / Continuous Deployment):** Softwareänderungen werden automatisiert für die Bereitstellung vorbereitet oder direkt produktiv bereitgestellt.

## 3. Unterschiede zwischen SDLC und DevOps Lifecycle

_Geschrieben von Ajna_

### Traditioneller Ansatz und DevOps im Vergleich

**Traditioneller Entwicklungsansatz (z. B. Wasserfallmodell):**

- Die einzelnen Phasen werden nacheinander durchlaufen.
- Entwicklung und IT-Betrieb arbeiten häufig getrennt voneinander.
- Die Software wird hauptsächlich nach der Entwicklung getestet.
- Neue Versionen werden in grösseren Zeitabständen veröffentlicht.
- Viele Aufgaben werden manuell durchgeführt.
- Nachträgliche Änderungen können aufwendig sein.

**DevOps:**

- Die einzelnen Phasen werden kontinuierlich wiederholt.
- Entwicklung und IT-Betrieb arbeiten eng zusammen.
- Die Software wird laufend getestet und überwacht.
- Neue Funktionen werden regelmässig in kleinen Schritten bereitgestellt.
- Wiederkehrende Aufgaben werden durch CI/CD automatisiert.
- Auf Fehler, Feedback und neue Anforderungen kann schneller reagiert werden.

Das Ziel von DevOps ist es, Software schneller und zuverlässiger bereitzustellen, den manuellen Aufwand zu reduzieren und die Software kontinuierlich zu verbessern.

**Merksatz:** Der SDLC beschreibt, welche Phasen eine Software während ihres Lebenszyklus durchläuft. DevOps beschreibt, wie Entwicklung und Betrieb diese Phasen gemeinsam, kontinuierlich und möglichst automatisiert umsetzen. DevOps ersetzt den SDLC nicht, sondern ergänzt ihn.

### Weitere Unterschiede

_Ergänzung von Leart_

Der SDLC ist der ganze Weg einer Software, von der Idee über die Entwicklung bis zur Ausserbetriebnahme. Klassisch läuft er in Phasen ab, eine nach der anderen. DevOps ist eher eine Arbeitsweise, die Entwicklung und Betrieb zusammenbringt, damit man schneller und trotzdem in guter Qualität ausliefert.

- **Ansatz:** Der SDLC hat feste Phasen. DevOps ist eine Sammlung von Praktiken und Tools, die direkt in den Arbeitsablauf eingebaut werden.
- **Teams:** Beim klassischen SDLC arbeiten Spezialisten-Teams, und die Arbeit wird von Team zu Team weitergegeben. Bei DevOps liefern funktionsübergreifende Teams die Software selbst aus.
- **Ziel:** Der SDLC will eine geordnete Entwicklung und Wartung. DevOps will Tempo, Zusammenarbeit und ständige Verbesserung.
- **Auswirkung:** Es gibt weniger Übergaben und weniger Wartezeit. Octopus nennt häufigere Releases, bessere Qualität und weniger manuelle Fehler.

## 4. Was ist ein MVP und welche Bedeutung hat es im DevOps Lifecycle?

_Geschrieben von Leart_

Ein MVP ist die erste, bewusst kleine Version eines Produkts. Es geht dabei weniger um das Produkt selbst als ums Lernen. Man baut nicht alles auf Verdacht, sondern testet früh, ob die Idee überhaupt ankommt.

- **Definition:** Ein MVP hat gerade genug Funktionen, damit frühe Kunden es nutzen und Feedback geben können.
- **Kernmerkmal:** Es enthält nur die Kernfunktionen, die frühe Anwender zufriedenstellen und die Idee im Markt prüfen.
- **Zweck:** Man testet eine Annahme mit wenig Aufwand, lernt schneller und verschwendet weniger Entwicklungszeit.
- **Iterativ:** Ein MVP ist kein halbes Produkt, sondern ein Prozess, der sich wiederholt. Man veröffentlicht eine Basisversion, wertet das Feedback aus und verbessert in kleinen Schritten.

Das passt gut zu DevOps. Über die Pipeline kommt der MVP schnell zu den Nutzern, Monitoring und Rückmeldungen zeigen, was funktioniert, und das Ergebnis fliesst in die nächste Runde. Wie genau das zu den einzelnen Phasen des DevOps Lifecycle passt, ist meine eigene Überlegung. Dafür brauche ich noch eine Quelle.

### MVP im Projekt Band und Alben

- **Unser MVP:** Nur das Nötigste, zum Beispiel eine Band mit Namen anlegen und in einer Liste anzeigen. Alben, Suche und Design kommen später.
- **Was wir damit lernen:** Ob die Grundidee funktioniert, ob die Technik passt und ob das Team gut zusammenarbeitet, bevor wir viel Zeit in Details stecken.
- **Feedbackschleife:** Wir deployen den MVP früh, holen Rückmeldungen vom Team und von der Lehrperson ein, bauen die nächste kleine Funktion und wiederholen das.

## Transfer in unser Projekt

_Geschrieben von Leart_

Bei T2 gibt es keine Fallstudie, deshalb übertrage ich es auf unser Projekt.

- **Als klassischer SDLC:** Wir würden zuerst alle Anforderungen für Bands und Alben festlegen, dann alles entwerfen, alles programmieren, am Ende alles testen und einmal deployen. Fehler und Missverständnisse würden wir erst ganz am Schluss merken.
- **Mit DevOps:** Wir bauen kleine Teile, zum Beispiel erst Bands anlegen und anzeigen, danach die Alben. Jede Änderung geht über eine Pipeline mit automatischen Tests und wird früh deployt. Wir sehen sofort, ob etwas kaputt ist, und passen im nächsten Schritt an.
- **Auswirkung:** Wir haben weniger Risiko am Ende, weil Fehler früh auffallen, und im Team gibt es weniger Übergaben, weil alle am gleichen Stand arbeiten.

## Quellen

**SDLC**
- https://www.atlassian.com/de/agile/software-development/sdlc
- https://splunk.com/de_de/data-insider/software-development-lifecycle.html
- https://jfrog.com/de/devops-tools/article/was-ist-der-software-lebenszyklus/

**DevOps Lifecycle und Vergleich mit dem SDLC**
- https://www.ibm.com/think/topics/devops-lifecycle (Grundlage für das Bild)
- https://octopus.com/blog/devops-versus-sdlc
- https://www.positioniseverything.net/use-sdlc-for-control-devops-for-speed-a-team-guide/
- https://dev.to/pratik_nalawade/sdlc-agile-vs-devops-47a2

**MVP**
- https://www.atlassian.com/agile/product-management/minimum-viable-product
- https://www.techopedia.com/definition/27809/minimum-viable-product-mvp

## KI-Nachweis

Steht im [KI-Nachweis](../Dokumentation/KI-Nachweis.md) (ein Dokument für alle Abgaben).
