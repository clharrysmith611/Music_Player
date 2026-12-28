# Security Policy

## Supported versions

| Version | Supported |
|---------|-----------|
| 2.x (.NET 10) | ✅ |
| 1.x (.NET Framework 4.8) | ❌ |

## Reporting a vulnerability

**Please do not report security vulnerabilities through public GitHub issues.**

Instead, use GitHub's private vulnerability reporting:
[**Report a vulnerability**](https://github.com/clharrysmith611/Music_Player/security/advisories/new).

Please include:

- A description of the issue and its potential impact
- Steps to reproduce (for example, a crafted playlist JSON or audio file)
- The affected version and Windows build

You can expect an initial response within a few days. Once the issue is confirmed, a fix will be
prepared and released, and you will be credited in the release notes unless you prefer otherwise.

## Scope notes

Music Player is an offline desktop application. It reads local audio files and playlist JSON files
chosen by the user and stores its playlist in `%APPDATA%\MusicPlayer\playlist.json`. It makes no
network connections. Dependencies are monitored with Dependabot and NuGet vulnerability auditing.
