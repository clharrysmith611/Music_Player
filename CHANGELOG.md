# Changelog

All notable changes to this project are documented in this file.
The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [2.1.0] - 2026-12-28

### Added
- A **Documentation** link at the bottom of the Playlist Controls panel that opens the project
  README on GitHub in the default browser.

### Changed
- The tiny **↗** visualizer detach button is now a prominent, labeled **📊 Pop Out Visualizer ↗** button.
  The visualizer options wrap onto extra lines on narrow windows instead of overlapping the button.
- The main window now opens larger and centered, so every control is visible at startup. The Playback
  Controls panel has a fixed height and is never clipped. On small screens, the startup size is limited
  to the screen's working area.

## [2.0.0] - 2026-12-28

First public open-source release.

### Changed
- **Migrated from .NET Framework 4.8 to .NET 10 (LTS)** using a modern SDK-style project
  (`net10.0-windows`); `packages.config` replaced with `PackageReference`.
- Upgraded **NAudio 2.2.1 → 3.4.0** (span-based `ISampleProvider.Read`, `WaveOutEvent` → `WaveOut`).
- Newtonsoft.Json kept at the latest stable **13.0.4**.
- Application startup now uses `ApplicationConfiguration.Initialize()` with system-aware high-DPI support;
  the original .NET Framework default font is preserved so the layout looks identical.
- Assembly metadata moved from `AssemblyInfo.cs` into the project file.
- Designer-facing control properties now declare their serialization intent (WinForms analyzer WFO1000).

### Fixed
- The volume setting now persists when moving to the next/previous track (previously each new track
  started at 100 % regardless of the slider position).

### Removed
- Unused Windows Media Player (`WMPLib`) COM reference.
- Legacy ClickOnce publishing configuration, `App.config`, and the obsolete `fix_references.ps1` helper.

### Added
- Self-contained single-file release builds for **win-x64** and **win-arm64**, plus a small
  framework-dependent build, published automatically from Git tags via GitHub Actions.
- Continuous-integration build on every push and pull request.
- Open-source project files: README, LICENSE (MIT), CONTRIBUTING, CODE_OF_CONDUCT, SECURITY,
  issue/PR templates, Dependabot configuration, `.editorconfig`, `.gitattributes`, `.gitignore`.

## [1.0.0] - 2019

### Added
- Original release: MP3 player with a basic text-file playlist manager (Windows Media Player engine).
- Later modernization: NAudio audio engine, JSON playlists, real-time 64-band FFT spectrum analyzer
  with peak-hold indicators, detachable full-screen visualizer, volume/seek controls, and a
  `TableLayoutPanel`-based resizable UI.

[Unreleased]: https://github.com/clharrysmith611/Music_Player/compare/v2.1.0...HEAD
[2.1.0]: https://github.com/clharrysmith611/Music_Player/compare/v2.0.0...v2.1.0
[2.0.0]: https://github.com/clharrysmith611/Music_Player/releases/tag/v2.0.0
[1.0.0]: https://github.com/clharrysmith611/Music_Player
