# Bauen, prüfen und später veröffentlichen

## Lokaler Windows-Build

Der Build nutzt den mit .NET Framework installierten C#-Compiler unter `Microsoft.NET/Framework64/v4.0.30319` und die Framework-Bibliotheken für WinForms, GDI+ und XML. Starte PowerShell im Wurzelverzeichnis des Projekts.

```powershell
.\scripts\build.ps1 -Verify
.\scripts\check-site.ps1
```

`dist/PYRAMIDES.exe` ist die portable Ausgabe. `site/downloads/PYRAMIDES.exe` ist die identische Datei für die Website. Die Prüfung vergleicht die SHA-256-Werte und löst die Verweise auf HTML-Dateien, Sprungziele, Logos, Poster und Video auf. Zum Ersetzen einer laufenden Ausgabedatei die zugehörige App vorher über **Beenden** schließen.

Der Build kompiliert zuerst den Grafikausgeber, generiert das Mehrgrößen-Icon, bettet die Markenressourcen ein und kompiliert die App. Mit `-Verify` prüft er zusätzlich den Leerlauf, beide Trainingsanzeigen, die manuelle Modusauswahl, einen schnellen Nadeldurchlauf und zwei Zeitpunkte des Startfilms. Die Tests erzeugen Trainingsbilder lokal und senden keine Eingaben ins Spiel.

## Startvarianten

| Aufruf | Verhalten |
| --- | --- |
| `PYRAMIDES.exe` | Startfilm und Hilfefenster in Automatik |
| `PYRAMIDES.exe --ohne-intro` | Direkt ins Hilfefenster |
| `PYRAMIDES.exe --im-spiel` | Minimierter Start ohne Film |
| `PYRAMIDES.exe --laufband` | Manuelle Vorauswahl Laufband beim ersten Start |

Die Startvarianten lassen sich kombinieren. Die App verwendet denselben Instanzschutz wie die frühere Klickhilfe. Bei einem normalen Zweitstart der neuen Version wird das vorhandene Hilfefenster angezeigt. Für die Aktualisierung von einer älteren Klickhilfe diese zuerst beenden.

## Startfilm erneut exportieren

`src/Intro.cs` ist die Quelle der Animation. Ein normaler Build benötigt keinen Videoencoder. Für eine neue Webfassung exportiert derselbe Renderer 108 PNG-Bilder bei 30 Bildern pro Sekunde.

```powershell
.\scripts\build.ps1 -Verify -IntroFrames (Join-Path $PWD 'obj/frames')
ffmpeg -y -framerate 30 -i obj/frames/%03d.png -c:v libx264 -pix_fmt yuv420p -crf 18 -movflags +faststart -an site/assets/intro.mp4
ffmpeg -y -i obj/frames/088.png -frames:v 1 -q:v 3 site/assets/intro-poster.jpg
```

Die Befehle setzen FFmpeg mit H.264-Encoder voraus. Die eingecheckte Fassung wurde mit `libopenh264` und 2,3 Mbit/s erzeugt. Das Poster entspricht dem Bild bei 2,93 Sekunden.

## GitHub und Pages

Für die spätere Veröffentlichung den Quellstand in das gewünschte GitHub-Repository übertragen. Der Workflow baut und prüft auf Windows bei Pushes und Pull Requests. Der erfolgreiche Lauf stellt die EXE als Artifact **PYRAMIDES-Windows** bereit.

1. Im Repository unter **Settings → Pages → Build and deployment → Source** die Quelle **GitHub Actions** wählen.
2. Unter **Actions → Windows build and Pages → Run workflow** den Standardbranch wählen und **Geprüfte Website auf GitHub Pages veröffentlichen** aktivieren.
3. Nach dem erfolgreichen Windows-Build lädt der Workflow ausschließlich den Ordner `site/` mit seiner frisch gebauten EXE hoch. Der Deploy-Job zeigt die veröffentlichte URL an. Die relativen Webpfade funktionieren auch unter `/<repository>/`.

Der lokale Stand enthält keine Zugangsdaten. Die Deploy-Berechtigungen für Pages und OIDC gelten nur im Deploy-Job. Der aktuelle Stand und die verfügbaren GitHub-Optionen sind in der [Dokumentation zu Pages-Workflows](https://docs.github.com/en/pages/getting-started-with-github-pages/using-custom-workflows-with-github-pages) beschrieben.
