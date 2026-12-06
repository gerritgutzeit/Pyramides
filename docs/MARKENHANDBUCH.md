# PYRAMIDES brand manual

![The finished PYRAMIDES opening title over a glass prism](../site/assets/intro-poster.jpg)

The identity follows the scale of the task. At launch, a prism fills the window. During play, the same silhouette fits beside a single status word and two keyboard shortcuts.

[Visual brand guide](../site/marke.html) · [Full logo](../site/assets/pyramides.svg) · [Symbol](../site/assets/mark.svg) · [Wordmark](../site/assets/wordmark.svg)

## Symbol and wordmark

Three horizontal tiers form a pyramid. The gaps recall the training bar. A diagonal cut crosses the lower tiers and reappears in the I between M and D. This detail survives in a single-color silhouette.

- **Symbol.** The master occupies a 108 × 88 unit grid. Leave at least one middle tier of clear space (21 units) around it. Use Signal or Chalk on dark backgrounds and Obsidian on light stock.
- **Wordmark.** The nine capitals are custom outlines on a 501 × 66 unit grid. Scale the complete artwork proportionally to preserve the spacing.
- **Lockup.** Place the symbol to the left of the wordmark and align their centers. Below approximately 120 px total width, use the symbol alone. The Windows icon has built-in padding and sizes from 16 to 256 px.
- **Naming.** Write **PYRAMIDES** in running text. The workouts are **Gains** and **Treadmill**. The Windows binary is `PYRAMIDES.exe`.

## Color in dark mode

| Color | Hex | Role | Contrast on Obsidian |
| --- | --- | --- | --- |
| Obsidian | `#161319` | Default canvas, window and opening sequence | — |
| Chalk | `#F5F1E8` | Main text and light wordmark | 16.32∶1 |
| Signal | `#D1F553` | Gains, primary action and timing cue | 14.80∶1 |
| Iris | `#B6A1FF` | Treadmill and editorial accents | 8.35∶1 |
| Ember | `#FF895D` | Warm reflected light in the artwork | 7.88∶1 |

Ratios use the relative luminance of opaque sRGB colors. Keep text on solid surfaces. The workout cards carry restrained tints, and the overlay has its own dark backing so the game scenery can change behind it. Pair accent colors with the words **Active**, **Waiting** or **Paused**.

## Type and voice

| Role | Typeface or asset | Use |
| --- | --- | --- |
| Signature | Outlined SVG wordmark | Navigation, footer, opening title |
| Interface | Segoe UI with system sans-serif fallbacks | Controls, headings and overlay |
| Editorial | Georgia Italic with a serif fallback | Second line of the landing headline |
| Technical | Consolas with a monospace fallback | Keys, hex values and captions |

Keep display headlines tight and give instructional copy approximately 1.55 line height. Put the action first and the key beside it. Use concrete verbs such as “Pause” and “Resume”. On the landing page, name the game and explain which inputs the assistant handles.

## Photography

A three-tier sculpture in optical glass and black chrome hovers over volcanic sand. The bright ridge outlines each turn of the planes. Signal, Iris and Ember appear as reflections. On wide screens, place the sculpture on the right so the headline has room. On narrow screens, preserve the apex and the dark gap below the floating base. [Master photograph](../site/assets/prisma.jpg)

## Motion

| Time | Picture |
| --- | --- |
| 0.00–0.46 s | The symbol sits inside a measuring dial. A fine horizontal line travels upward. |
| 0.29–1.52 s | Twelve offset strips reveal the prism. The symbol settles in the upper left. |
| 1.10–2.48 s | The wordmark opens from left to right. The camera settles and the caption appears. |
| 2.48–3.60 s | Hold the composition as the Signal line finishes. The assistant takes over. |

The cues overlap. A monotonic clock keeps the sequence on time even when a frame is missed. The film is silent. In the app, Esc, Space, Enter or a click skips it. The web film starts on request. Windows motion and high-contrast preferences take precedence over the intro.

## Maintain the assets

The SVG masters in `site/assets/` supply the native renderer with absolute M, L, C and Z paths and horizontal translations. After editing outlines, run `scripts/sync-brand.ps1` to rebuild the lockup and web icon. Then run the verified build. Color definitions live in `src/Identity.cs` and the CSS variables in `site/assets/site.css`. After changing `IntroArt`, [regenerate the film and poster](BUILD.md#render-the-opening-film).

The reference boards informed the color contrast, shifts in type scale and glossy material. The symbol, letterforms and motion were drawn for PYRAMIDES. ImageGen produced the prism photograph.

<details><summary>Original image production prompt</summary>

A luxury industrial campaign photograph for PYRAMIDES, a precision timing app. One small sculptural pyramid hovering over black volcanic sand, its square pyramid silhouette cleanly sliced into exactly three thick horizontal strata with narrow air gaps. Solid diamond-cut optical glass and black chrome with vivid thin-film reflections of acid chartreuse, lilac, and occasional tangerine. Low three-quarter viewpoint, sharply machined faces and minute surface details, very dramatic angled studio light, elongated spectral caustic across the sand. Nearly black aubergine seamless background, object centrally composed, fills 65% of frame, generous dark margins. Landscape 3:2, premium physical product still life, bold, tactile, restrained. No words, symbols, branding, text, watermarks or UI.

</details>
