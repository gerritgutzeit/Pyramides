# PYRAMIDES

![PYRAMIDES mit dreiteiligem Glasprisma](site/assets/intro-poster.jpg)

PYRAMIDES ist eine lokale Windows-Trainingsassistenz für *How They Built the Pyramids*. Sie erkennt den sichtbaren Trainingsbalken, klickt bei Gains im Zielfeld und tippt auf dem Laufband wiederholt W. Außerhalb der beiden Übungen wartet sie. Ein kleines Overlay zeigt Modus und Pause an.

[Markenhandbuch](docs/MARKENHANDBUCH.md) · [Website](site/index.html) · [Build und GitHub Pages](docs/BUILD.md) · [Startfilm](site/assets/intro.mp4)

## Spielen

1. Starte die gebaute Datei `dist/PYRAMIDES.exe`. Die Startsequenz dauert 3,6 Sekunden. Ein Klick, die Leertaste oder Esc überspringt sie.
2. Wechsle ins Spiel und öffne das Training. Die Automatik ist beim normalen Start bereits aktiv.
3. Mit **F8** pausierst du oder setzt das Training fort. **F9** wechselt durch *Automatik → nur Gains → nur Laufband → Automatik*. Beide Funktionen stehen auch im Hilfefenster bereit.

Die Auswertung erfolgt im Arbeitsspeicher auf deinem PC. Das Programm liest einen Ausschnitt des sichtbaren Spielfensters und sendet Maus- oder Tastatureingaben, wenn das passende Training erkannt wurde. Die App speichert die Bildausschnitte nicht.

## Aus dem Quellcode starten

Unter 64-Bit-Windows mit .NET Framework 4.8 und PowerShell im Projektordner ausführen.

```powershell
.\scripts\build.ps1 -Verify
.\scripts\check-site.ps1
.\dist\PYRAMIDES.exe
```

Der Build erzeugt die EXE mit eingebettetem App-Symbol, Foto und Vektorzeichen. Ein weiterer normaler Start öffnet das vorhandene Hilfefenster. Für einen direkten Einstieg eignet sich `--ohne-intro`, für laufendes Training `--im-spiel`. Bei deaktivierten Windows-Animationen oder aktivem Kontrastdesign entfällt das Intro automatisch.

## Projektstruktur

| Ordner | Inhalt |
| --- | --- |
| `src/` | WinForms-App, optische Erkennung, Eingabe, Overlay und Startanimation |
| `site/` | Statische Landingpage und visuelles Markenhandbuch |
| `site/assets/` | SVG-Master, Keyvisual, Startfilm und Webgestaltung |
| `scripts/` | Build, Icon- und Bildexport, Prüfung der Website |
| `tests/` | Prüfungen für Trainingsarten, Klickzeitpunkt und Intro |
| `.github/workflows/` | Windows-Build, Tests, optionaler Pages-Deploy |

Die Webvorschau lässt sich nach dem Build direkt über `site/index.html` öffnen. Alle Medien, Schriften-Fallbacks und Downloads funktionieren ohne externe Webdienste.
