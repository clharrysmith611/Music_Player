<div align="center">

<img src="docs/images/icon.png" alt="Music Player logo" width="128" height="128" />

# 🎵 Music Player

**A lightweight, open-source Windows music player with a real-time FFT spectrum analyzer, a detachable full-screen visualizer, and a simple JSON playlist manager — built with C#, .NET 10 and NAudio.**

[![Build](https://github.com/clharrysmith611/Music_Player/actions/workflows/build.yml/badge.svg)](https://github.com/clharrysmith611/Music_Player/actions/workflows/build.yml)
[![Release](https://img.shields.io/github/v/release/clharrysmith611/Music_Player?sort=semver&logo=github)](https://github.com/clharrysmith611/Music_Player/releases/latest)
[![Downloads](https://img.shields.io/github/downloads/clharrysmith611/Music_Player/total?logo=github)](https://github.com/clharrysmith611/Music_Player/releases)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)
[![.NET 10](https://img.shields.io/badge/.NET-10.0%20LTS-512BD4?logo=dotnet)](https://dotnet.microsoft.com/download/dotnet/10.0)
[![Platform](https://img.shields.io/badge/platform-Windows%2010%20%7C%2011-0078D6?logo=windows)](#-requirements)
[![C#](https://img.shields.io/badge/C%23-latest-239120?logo=csharp)](https://learn.microsoft.com/dotnet/csharp/)

[**⬇️ Download**](https://github.com/clharrysmith611/Music_Player/releases/latest) ·
[Features](#-features) ·
[Usage](#-usage) ·
[Build from source](#-building-from-source) ·
[Architecture](#-architecture) ·
[Contributing](#-contributing)

<img src="docs/images/screenshot-main.png" alt="Music Player main window playing a track with the spectrum analyzer active" width="900" />

</div>

---

## 📖 Table of contents

- [About](#-about)
- [Features](#-features)
- [Download & install](#-download--install)
- [Requirements](#-requirements)
- [Supported audio formats](#-supported-audio-formats)
- [Usage](#-usage)
  - [Playlist controls](#playlist-controls)
  - [Playback controls](#playback-controls)
  - [Audio visualizer](#audio-visualizer)
  - [Playlist behavior](#playlist-behavior)
- [Playlist file format](#-playlist-file-format)
- [Where is my data stored?](#-where-is-my-data-stored)
- [Building from source](#-building-from-source)
- [Project structure](#-project-structure)
- [Architecture](#-architecture)
- [Tech stack](#-tech-stack)
- [Troubleshooting](#-troubleshooting)
- [FAQ](#-faq)
- [Roadmap](#-roadmap)
- [Contributing](#-contributing)
- [Changelog](#-changelog)
- [License](#-license)
- [Acknowledgments](#-acknowledgments)

---

## 💡 About

**Music Player** is a fast, no-nonsense desktop audio player for Windows. It started life in 2019 as a
small MP3 player with a text-file playlist built on the Windows Media Player COM control, and has since
been rewritten around the [NAudio](https://github.com/naudio/NAudio) audio library and migrated to
**.NET 10 (LTS)**.

It is designed for people who want to:

- 🎧 Point the player at a music folder and just **hit play** — no library scanning, no accounts, no ads.
- 📊 Enjoy a smooth, responsive **real-time spectrum analyzer**, optionally full-screen on a second monitor.
- 🗂️ Keep playlists as **plain, portable JSON** files that are easy to back up, share, or edit by hand.
- 💼 Run a **portable single EXE** with no installer and no .NET runtime required.

The app makes **no network connections** and collects **no telemetry**.

---

## ✨ Features

### 🎶 Playback
- Play / Pause / Previous / Next with **automatic advance** to the next track and wrap-around at the end of the playlist
- **Seek bar** — click or drag to jump anywhere in the track
- **Progress bar** and **elapsed / total time** display (`m:ss` or `h:mm:ss`)
- **Volume slider** (0–100 %) with live percentage readout
- Built on NAudio's `AudioFileReader` + `WaveOut` for reliable, low-overhead playback

### 📋 Playlist management
- **Add Files** — multi-select individual audio files
- **Add Folder** — recursively imports every supported audio file in a folder **and all subfolders**
- **Delete Selected** — multi-select removal (keeps playing the next track if you delete the current one)
- **Shuffle** — unbiased [Fisher–Yates](https://en.wikipedia.org/wiki/Fisher%E2%80%93Yates_shuffle) shuffle
- **Sort** — alphabetical sort by path
- **Clear All** — with confirmation prompt
- **Import / Export** playlists as JSON
- **Auto-save** — the playlist and last played position are saved automatically and restored on next launch

### 📊 Audio visualizer
- **64-band real-time spectrum analyzer** powered by a custom, allocation-free radix-2 **Cooley–Tukey FFT** (2048-point, Hann window, pre-computed twiddle factors and bit-reversal table)
- **Green → yellow → red gradient bars** with **peak-hold indicators** and smooth decay animation (~30 FPS, double-buffered GDI+ rendering)
- **Logarithmic or linear frequency scale** — log mode spreads bass, mids, and treble naturally across the display
- **Logarithmic (dB-like) or linear amplitude scale**
- **Frequency range toggle** — full **20 kHz** range or a focused **5 kHz** range for bass/mid-heavy music
- **📊 Pop Out Visualizer** — one click pops the analyzer out into its own maximized, always-on-top window (great for a second monitor or a party display); settings stay **two-way synchronized** with the main window

### 🖥️ User interface
- Clean, resizable `TableLayoutPanel` layout with grouped controls and emoji-labeled buttons
- Segoe UI typography, minimum window size for a consistent experience
- System-aware **high-DPI** support on .NET 10
- Friendly error dialogs and status messages (e.g. *"Added 128 file(s) from folder and subfolders"*, *"File not found"*)

---

## ⬇️ Download & install

Grab the latest build from the [**Releases page**](https://github.com/clharrysmith611/Music_Player/releases/latest):

| Download | Best for | .NET required? | Size |
|----------|----------|----------------|------|
| `MusicPlayer-vX.Y.Z-win-x64.zip` | **Most users** — 64-bit Windows 10/11 PCs | ❌ No (self-contained single EXE) | Larger |
| `MusicPlayer-vX.Y.Z-win-arm64.zip` | Windows on ARM (Snapdragon laptops, Surface Pro X/11) | ❌ No (self-contained single EXE) | Larger |
| `MusicPlayer-vX.Y.Z-win-x64-framework-dependent.zip` | Users who already have .NET 10 installed | ✅ [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0) | Small |

**Install steps**

1. Download the ZIP for your system.
2. *(Optional)* Verify the download against `SHA256SUMS.txt`:
   ```powershell
   Get-FileHash .\MusicPlayer-v2.1.0-win-x64.zip -Algorithm SHA256
   ```
3. Right-click the ZIP → **Properties** → tick **Unblock** (if shown) → **OK**.
4. Extract it anywhere (e.g. `C:\Apps\MusicPlayer`) and run **`MusicPlayer.exe`**.

> [!NOTE]
> The executable is not code-signed, so Windows SmartScreen may show *"Windows protected your PC"* on
> first launch. Click **More info → Run anyway**. You can always [build it yourself](#-building-from-source).

**Uninstall:** delete the folder. To also remove your saved playlist, delete `%APPDATA%\MusicPlayer`.

---

## 🧰 Requirements

| | Minimum |
|---|---|
| **OS** | Windows 10 or Windows 11 — x64 or ARM64 |
| **Runtime** | None for self-contained builds; [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0) for the framework-dependent build |
| **Audio** | Any Windows audio output device |
| **Display** | 800 × 600 or larger |

---

## 🎼 Supported audio formats

| Format | Extension(s) | Notes |
|--------|--------------|-------|
| MP3 | `.mp3` | ✅ Built in |
| WAV | `.wav` | ✅ Built in (PCM / IEEE float) |
| AIFF | `.aiff`, `.aif` | ✅ Built in (add via *All Files* filter) |
| FLAC | `.flac` | ✅ Windows 10+ via Media Foundation |
| AAC / M4A | `.aac`, `.m4a` | ✅ Windows Media Foundation |
| WMA | `.wma` | ✅ Windows Media Foundation |
| Ogg Vorbis / Opus | `.ogg`, `.opus` | ⚠️ Imported by **Add Folder**; playback requires the free [Web Media Extensions](https://apps.microsoft.com/detail/9n5tdp8vcmhs) codec from the Microsoft Store |

Formats other than MP3/WAV/AIFF are decoded by **Windows Media Foundation**, so playback support depends on
the codecs installed on your PC (Windows "N" editions need the
[Media Feature Pack](https://support.microsoft.com/topic/media-feature-pack-list-for-windows-n-editions-c1c6fffa-d052-8338-7a79-a4bb980a700a)).

---

## 🕹️ Usage

### Playlist controls

| Button | Action |
|--------|--------|
| ➕ **Add Files** | Choose one or more audio files to append to the playlist |
| 📁 **Add Folder** | Recursively add every supported file in a folder and its subfolders |
| 🗑️ **Delete Selected** | Remove the selected item(s) (use **Ctrl**/**Shift**-click for multi-select) |
| 🔀 **Shuffle** | Randomize the playlist order |
| 🔤 **Sort** | Sort the playlist alphabetically |
| 🧹 **Clear All** | Remove everything (asks for confirmation) |
| 📥 **Import Playlist** | Load a playlist from a `.json` file (replaces the current playlist) |
| 📤 **Export Playlist** | Save the current playlist to a `.json` file |

### Playback controls

| Control | Action |
|---------|--------|
| ▶️ **Play** / ⏸️ **Pause** | Start, pause, or resume playback. If nothing is selected, playback starts at the first track. |
| ⏮️ **Previous** | Go to the previous track (wraps to the last track) |
| **Next** ⏭️ | Go to the next track (wraps to the first track) |
| 🔊 **Volume** slider | Set the output volume from 0 % to 100 % |
| **Seek** slider | Drag or click to jump to a position in the current track |
| **Status / time** | Shows the currently playing file and `elapsed / total` time |

### Audio visualizer

| Option | Effect |
|--------|--------|
| **Log Frequency Scale** | ✅ On: bands are spaced logarithmically (musical, bass gets more room). Off: linear spacing. |
| **Log Amplitude Scale** | ✅ On: dB-like response that shows quiet detail. Off: linear amplitude. |
| **High Frequency (20kHz)** | ✅ On: show 0–20 kHz. Off: zoom into 0–5 kHz. |
| 📊 **Pop Out Visualizer ↗** | Open the visualizer in a separate maximized, always-on-top window. Close it any time; the embedded analyzer keeps running. |

### Playlist behavior

- While music is playing (or paused), **clicking a track** in the playlist immediately switches to it.
- When a track ends, the **next track starts automatically**; after the last track it wraps around to the first.
- If a file has been moved or deleted, it isn't played and the status bar shows *"File not found"*.
- The playlist and the index of the last played track are **saved automatically** whenever the playlist
  changes, playback stops, or the app closes.

---

## 🗃️ Playlist file format

Playlists are human-readable JSON (serialized with Newtonsoft.Json), so you can create or edit them in any text editor:

```json
{
  "Items": [
    {
      "FilePath": "C:\\Music\\Aurora - Midnight Drive.mp3",
      "Title": "Aurora - Midnight Drive",
      "Artist": "Unknown",
      "Duration": 0.0
    },
    {
      "FilePath": "D:\\FLAC\\Neon Pulse - City Lights.flac",
      "Title": "Neon Pulse - City Lights",
      "Artist": "Unknown",
      "Duration": 0.0
    }
  ],
  "LastPlayedIndex": 0,
  "LastModified": "2026-12-28T12:00:00"
}
```

| Field | Type | Description |
|-------|------|-------------|
| `Items[].FilePath` | string | **Required.** Absolute path to the audio file (escape backslashes as `\\`). |
| `Items[].Title` | string | Display title (defaults to the file name without extension). |
| `Items[].Artist` | string | Artist name (currently `"Unknown"`; reserved for future ID3 support). |
| `Items[].Duration` | number | Duration in seconds (reserved). |
| `LastPlayedIndex` | int | Zero-based index of the last played track, restored on startup. |
| `LastModified` | date-time | Timestamp of the last save. |

> [!TIP]
> **Migrating from v1 (`PlayList.txt`)?** The old text format is not imported automatically.
> The quickest route is **📁 Add Folder** on your music folder. Alternatively, convert the file with PowerShell:
> ```powershell
> $items = Get-Content .\PlayList.txt | Where-Object { $_ } | ForEach-Object {
>     @{ FilePath = $_; Title = [IO.Path]::GetFileNameWithoutExtension($_); Artist = 'Unknown'; Duration = 0.0 } }
> @{ Items = @($items); LastPlayedIndex = 0; LastModified = (Get-Date) } |
>     ConvertTo-Json -Depth 4 | Set-Content .\playlist.json -Encoding UTF8
> ```
> Then use **📥 Import Playlist** to load `playlist.json`.

---

## 💾 Where is my data stored?

| Data | Location |
|------|----------|
| Current playlist (auto-saved) | `%APPDATA%\MusicPlayer\playlist.json` (e.g. `C:\Users\<you>\AppData\Roaming\MusicPlayer\playlist.json`) |
| Exported playlists | Wherever you choose in the **Export Playlist** dialog |

Nothing is written to the application folder, so the app runs fine from read-only or portable locations.
To reset the player, close it and delete `%APPDATA%\MusicPlayer\playlist.json`.

---

## 🛠️ Building from source

### Prerequisites

- Windows 10/11
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (10.0.100 or later)
- *Optional IDE:* [Visual Studio 2026](https://visualstudio.microsoft.com/) with the **.NET desktop development** workload, [JetBrains Rider](https://www.jetbrains.com/rider/), or [VS Code](https://code.visualstudio.com/) with the C# Dev Kit

### Command line

```powershell
git clone https://github.com/clharrysmith611/Music_Player.git
cd Music_Player

# Build
dotnet build MusicPlayer.sln -c Release

# Run
dotnet run --project MusicPlayer -c Release
```

### Visual Studio

1. Open **`MusicPlayer.sln`**.
2. NuGet packages restore automatically.
3. Press **F5** to build and run.

### Create a portable single-file EXE

```powershell
# Self-contained, no .NET runtime needed on the target PC (x64)
dotnet publish MusicPlayer/MusicPlayer.csproj -c Release -r win-x64 --self-contained true `
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true `
  -p:EnableCompressionInSingleFile=true -o dist/win-x64

# Windows on ARM
dotnet publish MusicPlayer/MusicPlayer.csproj -c Release -r win-arm64 --self-contained true `
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true `
  -p:EnableCompressionInSingleFile=true -o dist/win-arm64

# Small framework-dependent build (requires the .NET 10 Desktop Runtime)
dotnet publish MusicPlayer/MusicPlayer.csproj -c Release -r win-x64 --self-contained false -o dist/framework-dependent
```

### Continuous integration & releases

| Workflow | Trigger | What it does |
|----------|---------|--------------|
| [**Build**](.github/workflows/build.yml) | Push / PR to `main` | Restores, builds in Release, publishes a test build, uploads it as a workflow artifact |
| [**Release**](.github/workflows/release.yml) | Push of a `v*.*.*` tag | Builds win-x64, win-arm64, and framework-dependent packages, generates `SHA256SUMS.txt`, and publishes a GitHub Release |

Dependencies (NuGet and GitHub Actions) are kept current by [Dependabot](.github/dependabot.yml).

---

## 📁 Project structure

```text
Music_Player/
├── .github/
│   ├── workflows/
│   │   ├── build.yml              # CI build for pushes and pull requests
│   │   └── release.yml            # Tag-triggered release packaging
│   ├── ISSUE_TEMPLATE/            # Bug report & feature request forms
│   ├── dependabot.yml
│   └── PULL_REQUEST_TEMPLATE.md
├── docs/images/                   # README screenshots and logo
├── MusicPlayer/
│   ├── Controls/
│   │   └── SpectrumAnalyzer.cs    # Custom double-buffered spectrum bar-graph control
│   ├── Models/
│   │   └── PlaylistData.cs        # JSON playlist models (PlaylistData, PlaylistItem)
│   ├── Services/
│   │   └── AudioService.cs        # NAudio playback, sample capture, FFT (SampleAggregator)
│   ├── Properties/                # Resources & settings
│   ├── DetachedSpectrumForm.cs    # Pop-out, always-on-top visualizer window
│   ├── Form1.cs                   # Main window logic (Music_Player_Main_Form)
│   ├── Form1.Designer.cs          # Main window layout
│   ├── Program.cs                 # Entry point + global exception handling
│   ├── MusicPlayer.csproj         # SDK-style project (net10.0-windows)
│   └── MusicPlayer.ico
├── CHANGELOG.md
├── CODE_OF_CONDUCT.md
├── CONTRIBUTING.md
├── LICENSE
├── MusicPlayer.sln
├── README.md
└── SECURITY.md
```

---

## 🏗️ Architecture

```mermaid
flowchart LR
    subgraph UI["UI thread (WinForms)"]
        F[Music_Player_Main_Form]
        SA[SpectrumAnalyzer control]
        DSF[DetachedSpectrumForm]
    end

    subgraph Audio["Audio thread (NAudio)"]
        AFR[AudioFileReader<br/>decode + volume] --> SCP[SampleCapturingProvider<br/>ISampleProvider tap]
        SCP --> WO[WaveOut<br/>sound card]
        SCP -- every sample --> AGG[SampleAggregator<br/>2048-pt Hann + FFT]
    end

    F -- Play / Pause / Seek / Volume --> AS[AudioService]
    AS --> AFR
    AGG -- FftCalculated --> AS
    AS -- BeginInvoke --> F
    F -- 64 bands --> SA
    F -- 64 bands --> DSF
    F <-- JSON --> PL[(playlist.json<br/>%APPDATA%)]
```

### Key components

| Component | Responsibility |
|-----------|----------------|
| **`AudioService`** | Thin `IDisposable` wrapper around NAudio. Opens files with `AudioFileReader`, routes samples through `SampleCapturingProvider` into a `WaveOut` device, exposes `Play`/`Pause`/`Resume`/`Stop`, `CurrentPosition`, `TotalDuration`, `Volume`, and raises `PlaybackStopped` and `FftCalculated` events. |
| **`SampleCapturingProvider`** | A pass-through `ISampleProvider` that copies every decoded sample into the FFT aggregator without altering the audio. |
| **`SampleAggregator`** | Buffers 2048 samples, applies a pre-computed **Hann window**, performs an in-place **radix-2 Cooley–Tukey FFT** using pre-computed twiddle factors and a bit-reversal table, then computes a magnitude spectrum with **exponential smoothing** (α = 0.3) and **peak hold** with decay. Zero allocations per frame. |
| **`FftEventArgs`** | Maps the 1024 FFT bins onto 64 display bands using linear or **logarithmic frequency** distribution and linear or **log-amplitude** scaling, limited to 5 kHz or 20 kHz. |
| **`SpectrumAnalyzer`** | Custom `Control` that renders gradient bars and peak markers with GDI+, double-buffered, animated by a ~30 FPS decay timer. |
| **`DetachedSpectrumForm`** | Maximized, always-on-top pop-out hosting a second `SpectrumAnalyzer`; raises `SettingsChanged` for two-way option sync. |
| **`PlaylistData` / `PlaylistItem`** | Plain models serialized to JSON with Newtonsoft.Json. |

### Threading model

- NAudio's `WaveOut` performs decoding and playback on a background thread; FFT frames are produced there.
- FFT results are marshalled to the UI with `BeginInvoke` (non-blocking); playback-stopped notifications use `Invoke`.
- A 100 ms UI timer updates the progress bar, seek bar, and time label.
- Global handlers in `Program.cs` (`Application.ThreadException`, `AppDomain.UnhandledException`) surface unexpected errors in a dialog instead of crashing silently.

---

## 🧪 Tech stack

| Technology | Version | Purpose |
|------------|---------|---------|
| [.NET](https://dotnet.microsoft.com/) | **10.0 LTS** (`net10.0-windows`) | Runtime & SDK |
| C# | latest | Language |
| Windows Forms | .NET 10 | Desktop UI |
| [NAudio](https://github.com/naudio/NAudio) | **3.4.0** | Audio decoding & playback |
| [Newtonsoft.Json](https://www.newtonsoft.com/json) | **13.0.4** | Playlist serialization |
| GitHub Actions | — | CI builds & automated releases |

---

## 🩺 Troubleshooting

<details>
<summary><b>"Windows protected your PC" / SmartScreen warning</b></summary>

The release binaries are not code-signed. Click **More info → Run anyway**, or unblock the ZIP
(**Properties → Unblock**) before extracting.
</details>

<details>
<summary><b>The framework-dependent build won't start</b></summary>

Install the **.NET 10 Desktop Runtime** (x64) from <https://dotnet.microsoft.com/download/dotnet/10.0>,
or download the self-contained `win-x64` build instead.
</details>

<details>
<summary><b>A file won't play / "Error playing file"</b></summary>

- Make sure the file still exists at the path shown in the playlist.
- FLAC, AAC, M4A, WMA, OGG, and Opus rely on Windows Media Foundation codecs. On Windows "N" editions install the
  Media Feature Pack; for OGG/Opus install **Web Media Extensions** from the Microsoft Store.
- Try playing the file in the Windows Media Player / Films & TV app — if Windows can't decode it, neither can Music Player.
- DRM-protected files (e.g. old iTunes `.m4p`) are not supported.
</details>

<details>
<summary><b>No sound, but the time counter moves</b></summary>

Check the volume slider, the Windows volume mixer (`sndvol`), and that the correct default output device is selected in
**Settings → System → Sound**.
</details>

<details>
<summary><b>The spectrum analyzer doesn't move</b></summary>

The visualizer only animates while audio is actually playing. Check that the track isn't paused and that the
file is producing sound. Very quiet tracks show more detail with **Log Amplitude Scale** enabled.
</details>

<details>
<summary><b>My playlist is gone or fails to load</b></summary>

The playlist lives in `%APPDATA%\MusicPlayer\playlist.json`. If the JSON was edited by hand and is invalid, an
error is shown and an empty playlist is used. Fix the JSON (backslashes must be escaped as `\\`) or delete the
file to start fresh.
</details>

<details>
<summary><b>Build error: "The current .NET SDK does not support targeting .NET 10.0"</b></summary>

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) and, if using Visual Studio,
update to Visual Studio 2026.
</details>

---

## ❓ FAQ

**Is it free?** Yes — free and open source under the [MIT License](LICENSE).

**Does it work on macOS or Linux?** No. The UI uses Windows Forms and the playback path uses Windows audio APIs.

**Does it collect data or need internet access?** No. It never connects to the network.

**Can I use it as a portable app from a USB drive?** Yes. Use the self-contained build. Your playlist is stored in
`%APPDATA%` on whichever PC you run it on.

**Does it read ID3 tags / album art?** Not yet — titles come from file names. It's on the [roadmap](#-roadmap).

**Why are there two spectrum analyzers?** The second one is the optional pop-out window (**📊 Pop Out Visualizer**), perfect for a
second monitor, TV, or projector.

---

## 🗺️ Roadmap

- [ ] Read ID3 / Vorbis / MP4 tags for title, artist, album, and duration
- [ ] Album art display
- [ ] Multiple named playlists and drag-and-drop reordering
- [ ] Drag-and-drop files and folders onto the window
- [ ] Keyboard shortcuts and system media keys (Play/Pause/Next/Previous)
- [ ] Repeat-one / repeat-all / shuffle-play modes
- [ ] Graphic equalizer and crossfade between tracks
- [ ] Dark theme
- [ ] Remember volume and window size between sessions
- [ ] M3U / M3U8 / PLS playlist import and export
- [ ] Optional WASAPI output with device selection

Have an idea? [Open a feature request](https://github.com/clharrysmith611/Music_Player/issues/new/choose)!

---

## 🤝 Contributing

Contributions are very welcome! Please read the [**Contributing guide**](CONTRIBUTING.md) and the
[**Code of Conduct**](CODE_OF_CONDUCT.md) before opening a pull request.

1. Fork the repo and create a feature branch.
2. Make your change and verify `dotnet build MusicPlayer.sln -c Release` succeeds.
3. Open a pull request describing what and why.

Found a security problem? Please follow the [**Security Policy**](SECURITY.md) and report it privately.

---

## 📝 Changelog

See [**CHANGELOG.md**](CHANGELOG.md) for a detailed history. Highlights of **v2.1.0**:

- In-app **Documentation** link that opens this README on GitHub
- Prominent **📊 Pop Out Visualizer** button
- Larger, centered startup window so every control is visible

Highlights of **v2.0.0**:

- Migrated from .NET Framework 4.8 to **.NET 10 LTS**
- Upgraded to **NAudio 3.4.0**
- Self-contained single-file builds for **x64** and **ARM64**
- Automated CI and GitHub Releases

---

## 📄 License

Distributed under the **MIT License**. See [`LICENSE`](LICENSE) for details.

Copyright © 2019-2026 Harry Smith.

---

## 🙏 Acknowledgments

- [**NAudio**](https://github.com/naudio/NAudio) by Mark Heath and contributors — the audio engine behind the player (MIT License)
- [**Newtonsoft.Json**](https://github.com/JamesNK/Newtonsoft.Json) by James Newton-King (MIT License)
- The [.NET](https://github.com/dotnet) and [Windows Forms](https://github.com/dotnet/winforms) teams
- [Shields.io](https://shields.io/) for the README badges

<div align="center">

**If you enjoy Music Player, please consider giving it a ⭐ on GitHub!**

</div>
