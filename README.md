<p align="center">
  <img src="docs/assets/pulsedeck-banner.png" alt="PulseDeck PRO 2026" width="800"/>
</p>

<h1 align="center">🎵 PulseDeck PRO 2026</h1>

<p align="center">
  <strong>The Future of Desktop Nostalgia</strong><br>
  A high-performance Windows audio player with WinAmp-inspired aesthetics and modern DJ features
</p>

<p align="center">
  <a href="#-features">Features</a> •
  <a href="#-screenshots">Screenshots</a> •
  <a href="#-quick-start">Quick Start</a> •
  <a href="#-themes">Themes</a> •
  <a href="#-development">Development</a> •
  <a href="#-contributing">Contributing</a>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET-9.0-512BD4?style=flat-square&logo=dotnet" alt=".NET 9.0"/>
  <img src="https://img.shields.io/badge/Platform-Windows-0078D6?style=flat-square&logo=windows" alt="Windows"/>
  <img src="https://img.shields.io/badge/License-MIT-green?style=flat-square" alt="MIT License"/>
  <img src="https://img.shields.io/badge/Release-v1.1.0-blue?style=flat-square" alt="Version 1.1.0"/>
  <img src="https://img.shields.io/badge/Author-LAZYFROG--KZ-orange?style=flat-square" alt="Author"/>
</p>

---

## ✅ What’s New in v1.1.0 (Quick Summary)

- **Pitch/DJ fixes** — More stable pitch control and DJ tools reliability
- **Radio streaming** — Internet radio with metadata + favorites
- **Plugin loading** — Plugin discovery and safe loading pipeline
- **UI polish** — Updated screenshots and refined visuals

## ✨ Why PulseDeck?

**PulseDeck PRO | LAZYFROG-KZ** brings back the golden age of desktop music players while embracing modern technology:

- 🎛️ **Built for Music** — Pure audio focus, no video bloat
- 🎧 **DJ-Ready** — Professional pitch control, A/B loops, cue points are first-class features
- 🎨 **Classic Aesthetics** — Authentic LED displays, beveled buttons, metallic frames (no flat "vibecode" UI)
- 🔌 **Extensible** — JSON-based themes, plugin architecture for the community
- ⚡ **High Performance** — .NET 9.0, hardware-accelerated WPF rendering

---

## 🎯 Features

### 🎵 Audio Engine
- **10-Band Parametric Equalizer** with 13 professional presets
- **Real-time FFT Spectrum Visualizer** (32-bar display)
- **Dual VU Meters** with authentic needle movement
- **Gapless Playback** support

### 🎧 DJ Tools
- **Pitch Control** — ±50% speed adjustment with tempo lock
- **A/B Loop** — Set loop points for seamless section repeat
- **Cue Points** — Mark and jump to important moments
- **BPM Display** — Automatic tempo detection

### 🎨 Visual Experience
- **Hot Theme Switching** — Change skins instantly at runtime
- **3 Built-in Themes** — WinAmp Classic, Neon Glow, Dark Modern
- **LED Display** — Retro-style time and track info
- **Scrolling Marquee** — Classic WinAmp title scrolling

### 📻 Radio Streaming (New in v1.1.0)
- **Internet Radio** — Connect to Icecast, Shoutcast, and SAM Broadcaster streams
- **ICY Metadata** — Real-time "Now Playing" display from stream metadata
- **Station Favorites** — Save and manage your favorite radio stations
- **Connection Status** — Visual indicator and status messages for stream state
- **M3U/M3U8 Radio Playlists** — Paste a playlist URL or browse a local M3U/M3U8 file
- **Auto-Play on Connect** — Streams start playing automatically once connected

### 🔌 Plugin System (New in v1.1.0)
- **AssemblyLoadContext Isolation** — Plugins load in isolated, collectible contexts
- **Manifest-based Discovery** — JSON manifest files define plugin metadata
- **Runtime Enable/Disable** — Toggle plugins without restart
- **DJ Plugin API** — Build custom DJ tools and extensions

### 📁 Playlist Management
- **Drag & Drop** — Add files and folders instantly
- **M3U/PLS Support** — Import/export playlists
- **Shuffle & Repeat** — Multiple playback modes
- **Track Metadata** — Artist, title, album, duration display

### 🎵 Supported Formats

| Lossless | Lossy |
|----------|-------|
| WAV | MP3 |
| FLAC | AAC |
| AIFF | M4A / OGG / WMA |

---

## 📸 Screenshots

<p align="center">
  <img src="docs/assets/screenshot-1.png" alt="PulseDeck PRO - About Dialog" width="600"/>
  <br><em>PulseDeck PRO v1.1.0 - About Dialog (WinAmp Classic Theme)</em>
</p>

<p align="center">
  <img src="docs/assets/screenshot-2.png" alt="PulseDeck PRO - Compact View" width="600"/>
  <br><em>Compact View with Dev Hub (WinAmp Classic Theme)</em>
</p>

<p align="center">
  <img src="docs/assets/screenshot-3.png" alt="PulseDeck PRO - Neon Glow Theme" width="600"/>
  <br><em>Neon Glow Theme - EQ & DJ Tools Panel</em>
</p>

<p align="center">
  <img src="docs/assets/screenshot-4.png" alt="PulseDeck PRO - Dark Modern Theme" width="600"/>
  <br><em>Dark Modern Theme - Playing ABBA with Full EQ & DJ Controls</em>
</p>

<p align="center">
  <img src="docs/assets/screenshot-5.png" alt="PulseDeck PRO - Help Menu" width="600"/>
  <br><em>Help Menu Shown</em>
</p>

<p align="center">
  <img src="docs/assets/screenshot-6.png" alt="PulseDeck PRO - Radio" width="600"/>
  <br><em>Radio Streaming Panel (WinAmp Classic Theme)</em>
</p>

---

## 🚀 Quick Start

### Prerequisites
- Windows 10/11 (64-bit)
- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)

### One-Command Build & Run

```bash
git clone https://github.com/Brutus1066/PulseDeck.git
cd PulseDeck/src
dotnet run --project PulseDeck.UI
```

**Try it out:** Load a track, hit play, and switch themes from the dropdown! 🎶

**Radio tip:** Paste a stream URL or click **M3U** in the Radio panel to load a local .m3u/.m3u8 file.

### ✅ Portable Release (One‑Click)

If you downloaded the release zip, extract it and run **PulseDeck.exe** from the root folder — no install required.

---

## 🎨 Themes

PulseDeck uses a **JSON-based theme system** — no coding required to create custom themes!

### Built-in Themes
| Theme | Description |
|-------|-------------|
| **WinAmp Classic** | Authentic green LED, dark metallic frame |
| **Neon Glow** | Cyberpunk cyan/pink with glow effects |
| **Dark Modern** | Clean blue LED, minimalist design |

### Create Your Own Theme

1. Create a folder in `/themes/` (e.g., `themes/My-Theme/`)
2. Add a `manifest.json` with your color palette
3. Restart PulseDeck or switch themes in the UI

📖 **[Theme Creation Guide → docs/THEME-FORMAT.md](docs/THEME-FORMAT.md)**

---

## 🛠️ Development

### Project Structure

```
PulseDeck/
├── src/
│   ├── PulseDeck.Core/          # Audio engine, services, plugin contracts
│   │   ├── Radio/               # Radio streaming service (v1.1.0)
│   │   ├── Plugins/             # Plugin loader system (v1.1.0)
│   │   └── Services/            # Audio, EQ, Playlist services
│   └── PulseDeck.UI/            # WPF UI, views, controls, XAML themes
│       └── Themes/              # ThemeLoader, ThemeManifest, XAML themes
├── docs/
│   ├── DEVKIT.md                # Plugin development guide
│   └── THEME-FORMAT.md          # Theme JSON specification + guidelines
├── examples/
│   └── BpmCounterPlugin/        # Example plugin for developers
├── plugins/                     # User plugins folder (scanned at startup)
├── themes/                      # Built-in JSON theme folders
│   ├── WinAmp-Classic/
│   ├── Neon-Glow/
│   └── Dark-Modern/
├── user-themes/                 # Custom user themes (gitignored)
├── PulseDeck.sln
├── README.md
├── LICENSE
└── CONTRIBUTING.md
```

### Tech Stack
- **.NET 9.0** — Latest runtime with performance improvements
- **WPF** — Windows Presentation Foundation for rich UI
- **NAudio 2.2.1** — Professional audio playback and DSP
- **CommunityToolkit.Mvvm** — Clean MVVM architecture
- **Serilog** — Structured logging

### Build Commands

```bash
cd src
dotnet restore
dotnet build PulseDeck.sln --configuration Release
dotnet run --project PulseDeck.UI
```

### Developer Resources

| Resource | Description |
|----------|-------------|
| 📦 [Dev Kit Guide](docs/DEVKIT.md) | Plugin contracts, workflow, loading architecture |
| 🎨 [Theme Format v1.0](docs/THEME-FORMAT.md) | JSON manifest specification + design guidelines |
| 🔌 [Example Plugin](examples/BpmCounterPlugin/) | Sample BPM Counter plugin for developers |
| 🤝 [Contributing](CONTRIBUTING.md) | How to submit PRs, code style |

---

## 🤝 Contributing

We welcome contributions! See [CONTRIBUTING.md](CONTRIBUTING.md) for details.

**Quick summary:**
- 🎨 **Themes** — Create and share custom JSON themes
- 🔌 **Plugins** — Build DJ tools with the plugin API ([DEVKIT.md](docs/DEVKIT.md))
- 📻 **Radio Stations** — Submit curated station lists
- 🐛 **Bug fixes** — PRs welcome for any issues

---

## 📜 License

MIT License — see [LICENSE](LICENSE) for details.

---

## 🙏 Acknowledgments

- **WinAmp** — The original inspiration for this project
- **NAudio** — Excellent .NET audio library by Mark Heath
- **The retro computing community** — Keeping the classics alive

---

<p align="center">
  <strong>PulseDeck PRO 2026 | LAZYFROG-KZ</strong><br>
  <a href="https://kindware.dev">kindware.dev</a> • <a href="https://github.com/Brutus1066/PulseDeck">GitHub</a>
</p>

<p align="center">
  Made with ❤️ for music lovers who appreciate the classics
</p>
