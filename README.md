# TunnelGate

<p align="center"><img src="Assets/TunnelGateIcon.png" width="120" alt="TunnelGate logo" /></p>

<h3 align="center">Native Windows SSH Tunnel Manager</h3>

<p align="center">Secure reverse SSH tunnels and local SOCKS proxies with encrypted local storage, independent workers, health checks, reconnect logic and a self-contained installer.</p>

<p align="center"><img src="https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white" /> <img src="https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4?logo=windows11&logoColor=white" /> <img src="https://img.shields.io/badge/UI-WPF-2D7D9A" /></p>
<p align="center">
  <a href="https://github.com/Danial-Zolfaghari/TunnelGate/actions/workflows/build.yml"><img alt="CI" src="https://github.com/Danial-Zolfaghari/TunnelGate/actions/workflows/build.yml/badge.svg"></a>
  <a href="https://github.com/Danial-Zolfaghari/TunnelGate/releases"><img alt="Release" src="https://img.shields.io/github/v/release/Danial-Zolfaghari/TunnelGate?display_name=tag&sort=semver"></a>
  <a href="LICENSE"><img alt="License" src="https://img.shields.io/github/license/Danial-Zolfaghari/TunnelGate"></a>
</p>


> **Portfolio case study:** [TunnelGate — engineering overview](https://danial-zolfaghari.github.io/work/tunnelgate/) · Danial Zolfaghari / دانیال ذوالفقاری

## Supported platforms
| Platform | Support | Notes |
|---|---:|---|
| Windows 10/11 x64 | ✅ | Full WPF application and installer |
| Linux | ❌ | Current UI/runtime integration is Windows-specific |
| macOS | ❌ | Current UI/runtime integration is Windows-specific |

## Download

The current Windows release is available from [GitHub Releases](https://github.com/Danial-Zolfaghari/TunnelGate/releases/latest).

The latest published release is **v3.1.14**. The single-instance improvements documented below are available on `main` and are not yet included in that release. See [CHANGELOG.md](CHANGELOG.md) for unreleased changes.

Release assets include:

- `TunnelGate.exe` — self-contained portable application
- `TunnelGate-Setup.exe` — Windows installer
- `SHA256SUMS.txt` — SHA-256 checksums for release verification

Verify a download in PowerShell:

```powershell
Get-FileHash .\TunnelGate.exe -Algorithm SHA256
Get-FileHash .\TunnelGate-Setup.exe -Algorithm SHA256
```

## Architecture
```mermaid
flowchart LR
 Launch[Application launch] --> Guard{Session-local instance guard}
 Guard -->|First launch| UI[WPF UI]
 Guard -->|Already running| Activate[Signal existing window and exit]
 Activate --> UI
 UI --> Vault[Encrypted Vault]
 Vault --> Engine[Tunnel Engine]
 Engine --> Workers[Independent Workers]
 Workers --> Plink[PuTTY / Plink]
 Plink --> SSH[Remote SSH Server]
 DPAPI[Windows DPAPI] --> Vault
 Health[Health Checks + Reconnect] --> Workers
```

## Highlights
- reverse SSH forwarding (`plink -R`)
- local SOCKS proxying (`plink -D`)
- categories and multiple profiles
- per-tunnel workers, reconnect and scheduled restart
- SSH keepalive, compression and optional host-key pinning
- password or private-key authentication
- AES-256-GCM encrypted local vault
- PBKDF2-SHA256 key derivation
- Windows DPAPI session restoration
- encrypted backup/import
- DNS/network adapter tools
- Windows startup integration
- single-instance enforcement per Windows session, with tray restoration on subsequent launches (unreleased)
- self-contained application and installer

## Single-instance behavior (unreleased)

TunnelGate now checks a named, session-local Windows mutex before initializing its runtime. Launching the application again signals the existing instance and exits the duplicate process, rather than starting another tunnel runtime.

The existing WPF window is restored from the tray through a named activation event and the UI dispatcher. Native Win32 window activation is also attempted; Windows foreground-focus restrictions can prevent focus transfer. The guard is released during application shutdown.

```mermaid
flowchart TD
    START[Launch TunnelGate] --> MUTEX{Acquire session-local mutex?}
    MUTEX -->|Yes| INIT[Initialize runtime and activation listener]
    MUTEX -->|No| SIGNAL[Signal existing instance]
    SIGNAL --> RESTORE[Restore existing window]
    SIGNAL --> EXIT[Exit duplicate launch]
```

This change is intended to avoid duplicated application runtimes and tunnel workers within the same Windows session. It is not a machine-wide or cross-session lock.

## Security model
```mermaid
flowchart TD
 P[Master Password] --> KDF[PBKDF2-SHA256]
 KDF --> K[256-bit Key]
 V[Vault JSON] --> AES[AES-256-GCM]
 K --> AES
 AES --> F[vault.tgv]
```
Runtime data is stored under `%LOCALAPPDATA%\TunnelGate`. Do not commit vault files, backups, SSH keys, passwords, logs or `.env` files.

## Plink integration
If `tools/plink.exe` exists at build time it can be embedded. If it is absent, TunnelGate remains buildable and can download the official PuTTY Plink executable on first use.

## Build requirements
- Windows 10/11 x64
- .NET 8 SDK
- PowerShell 5.1+ or PowerShell 7+

## Build
```powershell
./build-native.ps1
```
Application + installer:
```powershell
./build-installer.ps1
```
Expected outputs:
```text
output/TunnelGate.exe
installer-output/TunnelGate-Setup.exe
```

## Repository layout
```text
TunnelGate/
├─ Assets/
├─ Core/
│  └─ SingleInstanceManager.cs
├─ Installer/
├─ Models/
├─ UI/
├─ tools/
├─ App.xaml
├─ TunnelGate.Native.csproj
├─ build-native.ps1
├─ build-installer.ps1
└─ migrate_legacy.py
```

## Reverse bind note
A non-loopback remote bind can require a suitable `GatewayPorts` setting on the SSH server. Final bind policy is controlled by the remote SSH daemon.

## Threat model
TunnelGate protects local configuration against casual disclosure/offline vault inspection. It does not protect against a fully compromised Windows account, malware with equivalent privileges, a hostile unlocked session, or a malicious SSH server.

## Third-party software
TunnelGate can use Plink from the PuTTY project. PuTTY/Plink is a separate open-source project.

## Author
**Danial Zolfaghari** — [@Danial-Zolfaghari](https://github.com/Danial-Zolfaghari)
