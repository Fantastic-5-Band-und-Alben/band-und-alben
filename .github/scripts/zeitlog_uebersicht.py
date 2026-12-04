"""Rechnet die Übersicht im Zeitlog aus den Tagesabschnitten aus.

Pro Tag (## TT.MM.JJJJ) werden die Minuten pro Person zusammengezählt.
Gelesen werden Zeilen wie | Wer | Task | Minuten | Was |.
Steht bei Minuten keine Zahl (z. B. "?"), wird "+ ?" angehängt.
Ersetzt wird die erste Tabelle unter "## Übersicht".
"""
import re
import sys

PERSONEN = ["Leon", "Leart", "Ajna", "Levin", "Rana"]


def zellen(zeile):
    return [z.strip() for z in zeile.strip().strip("|").split("|")]


def berechnen(text):
    tage = []
    tag = person = None
    for zeile in text.splitlines():
        m = re.match(r"^## (\d{2}\.\d{2}\.\d{4})\s*$", zeile)
        if m:
            tag = {"datum": m.group(1), "min": {}, "offen": set()}
            tage.append(tag)
            person = None
            continue
        if zeile.startswith("## "):
            tag = person = None
            continue
        if tag is None:
            continue
        m = re.match(r"^### (\w+)", zeile)
        if m:
            person = m.group(1)
            continue
        if not zeile.startswith("|") or re.match(r"^\|[\s\-|:]+\|?\s*$", zeile):
            continue
        z = zellen(zeile)
        if z and z[0] in ("Wer", "Task"):
            continue  # Kopfzeile
        if len(z) >= 4 and z[0] in PERSONEN:
            wer, minuten = z[0], z[2]
        elif len(z) == 3 and person in PERSONEN:
            wer, minuten = person, z[1]
        else:
            continue  # unbekannte Zeile
        if re.fullmatch(r"\d+", minuten):
            tag["min"][wer] = tag["min"].get(wer, 0) + int(minuten)
        else:
            tag["offen"].add(wer)
            tag["min"].setdefault(wer, 0)
    return tage


def tabelle(tage):
    zeilen = ["| Datum | " + " | ".join(PERSONEN) + " |",
              "|-------|" + "|".join("------" for _ in PERSONEN) + "|"]
    for t in tage:
        werte = []
        for p in PERSONEN:
            if p not in t["min"]:
                werte.append("")
            elif p in t["offen"]:
                werte.append(f"{t['min'][p]} + ?" if t["min"][p] else "?")
            else:
                werte.append(str(t["min"][p]))
        zeilen.append(f"| {t['datum']} | " + " | ".join(werte) + " |")
    return "\n".join(zeilen)


def main(pfad):
    with open(pfad, encoding="utf-8", newline="") as f:
        text = f.read()
    nl = "\r\n" if "\r\n" in text else "\n"
    zeilen = text.replace("\r\n", "\n").split("\n")
    try:
        kopf = next(i for i, z in enumerate(zeilen) if z.startswith("## Übersicht"))
        start = next(i for i in range(kopf, len(zeilen)) if zeilen[i].startswith("|"))
    except StopIteration:
        sys.exit("Abschnitt '## Übersicht' mit Tabelle nicht gefunden.")
    ende = start
    while ende < len(zeilen) and zeilen[ende].startswith("|"):
        ende += 1
    zeilen[start:ende] = tabelle(berechnen("\n".join(zeilen))).split("\n")
    neu = "\n".join(zeilen)
    with open(pfad, "w", encoding="utf-8", newline="") as f:
        f.write(neu.replace("\n", nl))


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else "Dokumentation/Zeitlog.md")
