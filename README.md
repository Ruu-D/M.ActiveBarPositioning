# M.ActiveBarPositioning

A full-screen display for an **SCM CNC router running Maestro Active**. It shows the operator where each of the machine's 10 worktable bars (B01–B10) needs to be for the program that is about to run.

![Main screen with a program loaded](docs/screenshots/running.png)

Bars in use are highlighted green, and each bar shows its X position in mm. Unused bars show `----`. The header shows the program name, the source file, the number of bars in use, and a clock.

## How it works

1. Every **5 seconds** the app scans
   `C:\Program Files\SCM Group\Maestro Active\CoreConfiguration\apc\` (including the `a\` and `d\` subfolders) for files matching `*.v??p` (`.v00p`, `.v01p`, … — Mixx programs use more than one).
2. It takes the **most recently written** file and shows its name (without the extension) as the program name.
3. It reads the lines `X1=` … `X10=` from that file and shows the whole-mm part of each value in the box under that bar.
   - If a bar has no entry, or Maestro Active wrote `9999.xxx` (it does this when no vacuum cup sits on the bar), the box shows `----`.
4. Each bar with a valid position turns green, and the **Balken** counter shows how many bars are in use.

The refresh button (top left) restarts the 5-second cycle.

Until the first scan finishes, the screen shows *GEEN PROGRAMMA...WACHTEN...* ("no program… waiting…"):

![Start-up state before the first read](docs/screenshots/waiting.png)

## Requirements

- Windows 10/11
- [.NET 6 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/6.0) (or the SDK, to build)
- Maestro Active installed in the default location shown above
- A wide screen is recommended. The layout was designed to run maximized on a large monitor next to the machine.

## Building

```powershell
git clone https://github.com/Ruu-D/M.ActiveBarPositioning.git
cd M.ActiveBarPositioning
dotnet build -c Release
```

Or open `M.ActiveBarPositioning.sln` in Visual Studio 2022 and run it.

> **Note:** `Properties/Resources.resx` refers to `Resources/SETTINGS.png`, which is not in the repository, so the build fails until you either add that image or remove the `SETTINGS` entry from `Resources.resx`. The image is not used anywhere in the code.

## Configuration

Both settings are hard-coded in `Form1.cs`:

| Setting | Where | Default |
|---|---|---|
| Maestro Active APC folder | `RunBarReading()` → `APCFolder`, `APCFolderA`, `APCFolderD` | `C:\Program Files\SCM Group\Maestro Active\CoreConfiguration\apc\` |
| Refresh interval | `Form1()` → `myTimer.Interval` | 5 seconds |

## Known issues

- The app throws an exception if the APC folder (or its `a\`/`d\` subfolder) is missing, or if it contains no `*.v??p` file yet.
- Each click on the refresh button adds another timer handler, so after a few clicks the file is read several times per tick. This is harmless but wasteful.

## Project layout

```
Program.cs              Entry point
Form1.cs                All logic: timer, file scan, parsing, bar highlighting
Form1.Designer.cs       Window layout
Form1.resx              Embedded images (bar layout and green bar overlays)
Resources/              Background, icons, logo
```

---

*About the screenshots:* they were rendered from the app's own layout (`Form1.Designer.cs`) and image resources, not captured from a running machine. The program name and bar positions are example data, and the font is a close stand-in for Bahnschrift.

Developed by Daan Verhoost for ROGIERS NV (2023).
