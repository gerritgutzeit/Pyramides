# Build, release and deploy

## Build the Windows app

From the repository root on 64-bit Windows with .NET Framework 4.8, run:

```powershell
.\scripts\build.ps1 -Verify
.\scripts\check-site.ps1
```

The build uses the Framework C# compiler, generates the multi-size icon and embeds the photograph and vector artwork. It writes the portable EXE to `dist/PYRAMIDES.exe` and an identical copy to `site/downloads/PYRAMIDES.exe`. Close a running copy before replacing it. The default local build version is `1.0.0`. Use `-Version 1.2.3` to build a specific version.

With `-Verify`, synthetic training images exercise idle detection, both workouts, manual selection, click timing and the intro. The checks run independently of the game. The site check resolves local links, anchors and media, and compares the build and website downloads by SHA-256.

## Publish a versioned release

After the project is on GitHub and Actions is enabled, tag the commit you want to ship. For example, to publish version 1.2.3:

```sh
git tag v1.2.3
git push origin v1.2.3
```

1. **Build.** A Windows runner checks out the tagged source and runs the build and tests. The tag must match `vMAJOR.MINOR.PATCH`. Each component is an integer from 0 to 65534, with no leading zeroes. For `v1.2.3`, Windows shows file version `1.2.3.0` and product version `1.2.3`.
2. **Verify.** The runner checks the website and uploads `PYRAMIDES.exe` and `SHA256SUMS.txt` as the **PYRAMIDES-Windows** workflow artifact. The release job downloads this artifact and checks the executable against the checksum.
3. **Publish.** The release job uses the repository’s workflow token to create a draft with generated notes, upload both files and publish it. A failed upload leaves the draft available for a rerun. A previously published version is protected from replacement. For a corrected release, tag a new version.

Branch pushes and pull requests run the build and tests. Only a tag push starts release publication. The release job requires the repository to allow its workflow token to write repository contents. [GitHub CLI release commands](https://cli.github.com/manual/gh_release)

To verify a download on Windows, keep both release assets in the same folder and run:

```powershell
$expected = (Get-Content .\SHA256SUMS.txt).Split(' ')[0]
(Get-FileHash .\PYRAMIDES.exe -Algorithm SHA256).Hash -eq $expected
```

A matching file returns `True`.

## Deploy GitHub Pages

In **Settings → Pages → Build and deployment**, select **GitHub Actions**. Open **Actions → Build, release and Pages → Run workflow**, select the default branch and enable **Publish the verified site to GitHub Pages**. The build stages the static site in `obj/pages/` and points its Windows download button to the repository’s Releases page. Publish the first release to make its EXE available there. Local previews continue to use the locally built file. The deployment job reports the public site URL. [GitHub Pages workflow guide](https://docs.github.com/en/pages/getting-started-with-github-pages/using-custom-workflows-with-github-pages)

## Launch options

| Command | Behavior |
| --- | --- |
| `PYRAMIDES.exe` | Show the opening sequence and open the assistant in Automatic mode |
| `PYRAMIDES.exe --skip-intro` | Open the assistant immediately |
| `PYRAMIDES.exe --in-game` | Start minimized and skip the opening sequence |
| `PYRAMIDES.exe --treadmill` | Select treadmill-only mode on the first launch |

Options can be combined. A second ordinary launch brings the existing window forward. The earlier German switches remain available to existing shortcuts.

## Render the opening film

The Windows app draws its intro directly from `src/Intro.cs`. To regenerate the web version, export 108 frames with the same renderer, then encode the silent film at 30 fps:

```powershell
.\scripts\build.ps1 -Verify -IntroFrames (Join-Path $PWD 'obj/frames')
ffmpeg -y -framerate 30 -i obj/frames/%03d.png -c:v libopenh264 -b:v 2300k -pix_fmt yuv420p -movflags +faststart -an site/assets/intro.mp4
ffmpeg -y -i obj/frames/088.png -frames:v 1 -q:v 3 site/assets/intro-poster.jpg
```

These export commands require FFmpeg with OpenH264 support. The poster uses the frame at 2.93 seconds. Ordinary app builds use the checked-in assets.
