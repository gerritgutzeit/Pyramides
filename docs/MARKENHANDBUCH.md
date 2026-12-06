# PYRAMIDES · Markenhandbuch

![Schlussbild der Startsequenz](../site/assets/intro-poster.jpg)

PYRAMIDES nimmt Menschen die schnellen Eingaben zweier Trainings-Minispiele ab. Die Gestaltung unterscheidet zwei Situationen. Beim Öffnen darf die App für einen Moment die ganze Bühne beanspruchen. Während des Spiels reichen eine kleine Bildmarke, ein Zustandswort und die beiden Tasten.

[Visuelles Handbuch](../site/marke.html) · [Kombiniertes Logo](../site/assets/pyramides.svg) · [Bildmarke](../site/assets/mark.svg) · [Wortmarke](../site/assets/wordmark.svg)

## Zeichen und Satz

Die Pyramide besteht aus einer Spitze und zwei geschnittenen Lagen. Die horizontalen Fugen übernehmen den Rhythmus des Balkens. Eine schräge Fuge wandert von der rechten Kante der mittleren Lage zur Mitte der Basis. Im Wortzeichen erscheint sie ein zweites Mal, im I zwischen M und D. Das gibt auch der einfarbigen Fassung ein wiedererkennbares Detail.

- **Bildmarke.** Der Master hat ein Raster von 108 × 88 Einheiten. Die mittlere Lage ist 21 Einheiten hoch. Diese Höhe bildet den Freiraum zu benachbarten Elementen. Auf dunklem Grund steht das Zeichen in Signal oder Kalk, auf hellem Grund in Obsidian.
- **Wortmarke.** Die neun Versalien sind gezeichnete Konturen im Raster 501 × 66. Die Form enthält ihre eigenen Buchstabenabstände. Das Wortzeichen wird als Ganzes proportional skaliert.
- **Kombination.** Bildmarke links, Wortmarke rechts, Mittellinien auf einer Achse. Für kleine Anwendungen unter rund 120 Pixeln Gesamtbreite genügt das einzelne Zeichen. Das quadratische Windows-Symbol enthält einen eigenen Innenabstand und Rastergrößen von 16 bis 256 Pixeln.
- **Schreibweise.** Im Fließtext heißt die App **PYRAMIDES**. Die beiden Übungen heißen **Gains** und **Laufband**. Die Ausgabedatei heißt `PYRAMIDES.exe`.

## Farbe

| Name | Hex | Einsatz | Kontrast zu Obsidian |
| --- | --- | --- | --- |
| Obsidian | `#161319` | Fenster, Schrift, Hintergrund des Intros | Basis |
| Kalk | `#F5F1E8` | Lesegrund im Web, helle Wortmarke | 16,32 : 1 |
| Signal | `#D1F553` | Gains, Hauptaktion, Startimpuls | 14,80 : 1 |
| Iris | `#B6A1FF` | Laufband, redaktionelle Hervorhebung | 8,35 : 1 |
| Glut | `#FF895D` | Warmer Gegenreflex in der Bildwelt | 7,88 : 1 |

Die Werte beziehen sich auf deckende sRGB-Flächen und relative Leuchtdichte. Das Overlay hat eine eigene dunkle Rückwand. „Aktiv“, „Wartet“ und „Pause“ halten seinen Zustand in Worten fest. Im Wartezustand und in der Pause tritt die Akzentfarbe zurück.

## Typografie und Ton

| Rolle | Schrift oder Asset | Anwendung |
| --- | --- | --- |
| Signatur | Gezeichnete SVG-Wortmarke | Header, Absender, Filmtitel |
| Bedienung und Überschriften | Segoe UI, systemeigene Sans-Fallbacks | Fenster, Buttons, Website, Overlay |
| Redaktioneller Akzent | Georgia Italic, Serif-Fallback | Zweite Hälfte der großen Webüberschrift |
| Technische Details | Consolas, Monospace-Fallback | Tasten, Farbwerte, Bildunterschriften |

Die großen Überschriften dürfen eng stehen. Hinweistexte im Web erhalten eine Zeilenhöhe von etwa 1,55. In der App kommen zuerst Handlung oder Zustand, dann die Taste. „Pause (F8)“ und „Nur Laufband (F9)“ bleiben auch außerhalb des Markenlayouts verständlich. Bei der Startseite erklärt der erste Absatz, welches Spiel die App unterstützt und welche Eingabe sie übernimmt.

## Bildwelt

Das Leitmotiv zeigt eine schwebende, dreigeteilte Pyramide aus optischem Glas und schwarzem Chrom über dunklem Sand. Der helle Grat macht den Richtungswechsel jeder Fläche sichtbar. Signal, Iris und Glut erscheinen als Reflexe auf dem Objekt. Für die breite Startseite liegt das Motiv rechts, für schmale Displays sitzt es über dem Text. Die Spitze und die schwebende Unterkante machen die Silhouette lesbar.

[Produktionsbild](../site/assets/prisma.jpg)

## Bewegung

| Zeitpunkt | Bild und Verhalten |
| --- | --- |
| 0,00–0,46 s | Die Bildmarke steht im Messkreis. Ein dünner horizontaler Strich bewegt sich nach oben. |
| 0,29–1,52 s | Zwölf versetzte Bildstreifen öffnen den Blick auf das Prisma. Die Bildmarke gleitet an ihre Position oben links. |
| 1,10–2,48 s | Die Wortmarke wird von links nach rechts freigelegt. Die Kamera beruhigt sich, die Beschriftung erscheint. |
| 2,48–3,60 s | Die Komposition steht. Eine schmale Signallinie läuft aus, dann übernimmt das Hilfefenster. |

Die Abschnitte überlappen sich. Die Bewegung läuft auf einer monotonen Uhr, sodass die Gesamtdauer auch bei ausgelassenen Einzelbildern stabil bleibt. Der Film ist stumm und enthält keine Blitzfolge. Die native Fassung lässt sich per Esc, Leertaste, Enter oder Mausklick überspringen. Das Webvideo beginnt auf ausdrückliche Wiedergabe. Die EXE zeichnet jede Szene selbst und braucht zum Start keinen Videoplayer.

## Pflege der Assets

Die SVG-Master liegen unter `site/assets/`. Der native Renderer liest die gleichen Pfade. Er unterstützt absolute M-, L-, C- und Z-Befehle sowie horizontale Translationen. Nach Änderungen an den Konturen die kombinierte SVG-Datei und das quadratische Websymbol mit `scripts/sync-brand.ps1` neu ableiten und den Build samt Prüfungen ausführen. Die Farben stehen in `src/Identity.cs` und in den CSS-Variablen von `site/assets/site.css`. Änderungen an `IntroArt` werden nach dem [Exportverfahren](BUILD.md) auch für die Webfassung gerendert.

Die beiden bereitgestellten Referenztafeln gaben die Richtung für Farbkontraste, Typografiesprünge und Oberflächenglanz vor. Zeichen, Buchstabenkonturen und Bewegungsablauf wurden für PYRAMIDES entworfen. Das fotografische Leitmotiv entstand mit dem integrierten ImageGen-Werkzeug.

<details><summary>Produktionsprompt des Leitmotivs</summary>

A luxury industrial campaign photograph for PYRAMIDES, a precision timing app. One small sculptural pyramid hovering over black volcanic sand, its square pyramid silhouette cleanly sliced into exactly three thick horizontal strata with narrow air gaps. Solid diamond-cut optical glass and black chrome with vivid thin-film reflections of acid chartreuse, lilac, and occasional tangerine. Low three-quarter viewpoint, sharply machined faces and minute surface details, very dramatic angled studio light, elongated spectral caustic across the sand. Nearly black aubergine seamless background, object centrally composed, fills 65% of frame, generous dark margins. Landscape 3:2, premium physical product still life, bold, tactile, restrained. No words, symbols, branding, text, watermarks or UI.

</details>
