# Changelog

All notable changes to this project are documented here. The format is based on
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this project adheres to
[Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Changed

- `14-1-NuGetPackages` and `14-2-ToxicNAudio` target Windows (`net10.0-windows`), since NAudio playback only works there, and use NAudio 3.3.0 (`WaveOutEvent` is now `WaveOut`).

## [0.1.0] - 2026-11-29

### Added

- MIT license.
- CI builds the solution on every push to `main` and every pull request, and fails on compiler warnings.
- Merges to `main` are released as patch versions, with GitHub release notes taken from this changelog.
- Dependabot keeps the GitHub Actions and NuGet packages up to date (one grouped PR per ecosystem each week).

### Changed

- All projects target .NET 10 (they were on .NET 9, which reached end of support on 2026-11-10).
- README: how to build and run the examples, and up-to-date requirements.

### Fixed

- The solution builds without compiler warnings.
- The README's contact link opens an email instead of a missing page.

