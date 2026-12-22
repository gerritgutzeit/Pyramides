# PYRAMIDES

![The three-tier PYRAMIDES prism in the opening sequence](site/assets/intro-poster.jpg)

PYRAMIDES is a Windows training assistant for *How They Built the Pyramids*. It clicks when the Gains needle reaches the gold zone and taps **W** on the treadmill. Open either workout and the app switches modes automatically. A small overlay shows which workout it sees and whether assistance is active.

## Play

1. Download `PYRAMIDES.exe` from the Assets section of a GitHub Release, or open `dist/PYRAMIDES.exe` after a local build.
2. Switch to the game and open a workout. Automatic mode is on at startup.
3. Press **F8** to pause or resume. Press **F9** to cycle through Automatic → Gains → Treadmill → Automatic. Both controls are also available in the app window.

Focus the game once to bind its window. Start a workout and Alt+Tab while the game stays open in windowed or borderless mode. PYRAMIDES then reads the game window and sends inputs directly to it. Minimizing pauses assistance. Background play requires the game to keep rendering and accept window messages while unfocused. F8 still pauses assistance.

Press **Esc** to skip the opening film. PYRAMIDES skips it automatically when Windows animations are off or a high-contrast theme is active. The app reads a small area of the visible game window in memory. Screen captures stay on your PC and are discarded after analysis.

## Build locally

Run these commands from the project directory on 64-bit Windows with PowerShell and .NET Framework 4.8.

```powershell
.\scripts\build.ps1 -Verify
.\scripts\check-site.ps1
.\dist\PYRAMIDES.exe
```

Open [the local website](site/index.html) after building. Its download button serves the same EXE. Its artwork, fonts and film work offline.

## Release on GitHub

Push a version tag such as `v1.2.3` to trigger a Windows build from that revision. GitHub Actions tests the app, verifies the download and publishes **PYRAMIDES.exe** and **SHA256SUMS.txt** as release assets. The release tag also supplies the version shown in the EXE’s properties. The [build and release guide](docs/BUILD.md) covers tagging, checksum verification and the optional GitHub Pages deployment.

## Explore the project

| Directory | Contents |
| --- | --- |
| `src/` | WinForms interface, workout recognition, inputs, overlay and opening sequence |
| `site/` | Dark-mode website and visual brand guide |
| `site/assets/` | Vector masters, campaign image and opening film |
| `scripts/` | Windows build, artwork export, site verification and Pages staging |
| `tests/` | Workout, timing and animation checks |
| `.github/workflows/` | Windows builds, tagged releases and optional Pages deployment |

[Brand manual](docs/MARKENHANDBUCH.md) · [Visual brand guide](site/marke.html) · [Opening film](site/assets/intro.mp4)
