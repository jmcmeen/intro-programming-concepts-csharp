# Changelog

All notable changes to this project are documented here. The format is based on
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this project adheres to
[Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [0.1.3] - 2026-11-29

### Added

- `15-1-LookingAhead` is now a `List<T>` lesson: why lists beat arrays when the size is unknown, adding, inserting, removing, searching and sorting, and reading an unknown number of names.

## [0.1.2] - 2026-11-29

### Added

- `13-6-StringMethods`: string methods (`Substring`, `IndexOf`, `Split`, `Replace` and more), `char` checks, and formatting output with format strings and column widths.

## [0.1.1] - 2026-11-29

### Added

- Lessons for `06-1-AdvancedMethods` (optional parameters, named arguments, `ref`, `out`, `params`) and `10-3-Namespaces` (using directives, fully qualified names, aliases).
- `14-1-NuGetPackages` now plays its tones; its `Main` was empty.

### Changed

- `14-1-NuGetPackages` and `14-2-ToxicNAudio` target Windows (`net10.0-windows`), since NAudio playback only works there, and use NAudio 3.3.0 (`WaveOutEvent` is now `WaveOut`).
- README: a Notes section for platform-specific examples and class diagrams; the Windows-only examples say so in their comments.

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

