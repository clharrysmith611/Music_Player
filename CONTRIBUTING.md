# Contributing to Music Player

Thanks for your interest in improving Music Player! Bug reports, feature ideas, documentation fixes,
and pull requests are all welcome.

## Ways to contribute

- 🐛 **Report bugs** using the [bug report template](https://github.com/clharrysmith611/Music_Player/issues/new/choose).
- ✨ **Suggest features** using the feature request template, or start a thread in
  [Discussions](https://github.com/clharrysmith611/Music_Player/discussions).
- 🔧 **Submit pull requests** — small, focused PRs are easiest to review.

## Development setup

1. Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (Windows).
2. Optional: Visual Studio 2026 with the **.NET desktop development** workload,
   or VS Code / JetBrains Rider.
3. Clone and build:

   ```powershell
   git clone https://github.com/clharrysmith611/Music_Player.git
   cd Music_Player
   dotnet build MusicPlayer.sln -c Release
   dotnet run --project MusicPlayer
   ```

## Pull request guidelines

1. Fork the repository and create a branch from `main` (e.g. `feature/id3-tags` or `fix/seek-crash`).
2. Keep changes focused; avoid unrelated reformatting.
3. Follow the existing code style (enforced loosely by `.editorconfig`):
   - 4-space indentation, Allman braces, `PascalCase` for public members, `camelCase` for private fields.
   - Dispose audio resources (`IWavePlayer`, readers) deterministically.
   - Marshal UI updates from audio threads with `Invoke`/`BeginInvoke`.
4. Make sure `dotnet build MusicPlayer.sln -c Release` succeeds with **no new warnings**.
5. Manually test playback, playlist operations, and the visualizer. Include screenshots for UI changes.
6. Add an entry under **[Unreleased]** in [`CHANGELOG.md`](CHANGELOG.md).
7. The CI build must pass before a PR can be merged.

## Releasing (maintainers)

1. Update the `<Version>` in `MusicPlayer/MusicPlayer.csproj` and move the **[Unreleased]** notes in
   `CHANGELOG.md` under a new version heading.
2. Commit, then tag and push:

   ```powershell
   git tag -a v2.1.0 -m "Music Player v2.1.0"
   git push origin main --follow-tags
   ```

3. The **Release** workflow builds the win-x64, win-arm64, and framework-dependent packages and publishes
   them to a GitHub Release automatically.

## Code of Conduct

By participating you agree to abide by the [Code of Conduct](CODE_OF_CONDUCT.md).
