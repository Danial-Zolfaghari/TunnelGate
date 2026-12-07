# Changelog

All notable changes to **TunnelGate** are documented here.

The project follows [Semantic Versioning](https://semver.org/).

## [Unreleased]

### Added
- Unit tests for tunnel validation and model helpers.
- CI build artifacts.
- Community contribution and issue templates.
- Session-local single-instance guard using a named Windows mutex and activation event (2026-12-07).

### Changed
- Subsequent launches signal the running instance, restore its existing window from the system tray where possible, and exit before initializing another runtime.
- Application shutdown disposes the instance guard; foreground activation is best-effort under Windows focus restrictions.

## [3.1.14] - 2026-10-06

### Added
- Initial public GitHub release of the current TunnelGate build.
- Native Windows application and self-contained installer.
- Reverse SSH and SOCKS tunnel management.
- Encrypted local vault, reconnect/health logic and Windows integration.
- Public-safe Plink handling and repository cleanup.

[Unreleased]: https://github.com/Danial-Zolfaghari/TunnelGate/compare/v3.1.14...HEAD
[3.1.14]: https://github.com/Danial-Zolfaghari/TunnelGate/releases/tag/v3.1.14
