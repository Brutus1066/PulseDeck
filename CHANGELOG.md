# Changelog

All notable changes to PulseDeck PRO are documented here.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

---

## [Unreleased]

### Added
- **Radio M3U/M3U8 Support** — Paste a playlist URL or browse a local M3U/M3U8 file for radio streams
- **Radio M3U Browse Button** — Quick file picker in the Radio panel

### Changed
- **Radio Stream Playback** — Improved stream initialization and fallback to increase compatibility
- **Radio Auto-Play** — Automatically starts playback after connect

## [1.1.0] - 2026-01-23

### Radio Streaming & Plugin System Upgrade

PulseDeck v1.1.0 brings internet radio streaming with ICY metadata support and a real plugin loader with AssemblyLoadContext isolation.

### Added

#### Radio Streaming
- **Internet Radio Support** - Connect to Icecast, Shoutcast, and SAM Broadcaster compatible HTTP streams
- **ICY Metadata Parsing** - Real-time "Now Playing" display from stream metadata
- **Radio Favorites** - Save and manage your favorite radio stations
- **Station Information** - Display station name, genre, and bitrate from ICY headers
- **Connection Status** - Visual indicator and status messages for stream state
- **Radio Panel UI** - New collapsible panel with URL input, favorites list, and now playing display

#### Plugin System
- **Real Plugin Loader** - Scans `/plugins/` folder for plugin manifests
- **AssemblyLoadContext Isolation** - Plugins load in isolated, collectible contexts for clean unloading
- **Manifest-based Discovery** - JSON manifest files (`manifest.json`) define plugin metadata
- **Enable/Disable Support** - Runtime plugin enable/disable without restart
- **Plugin Events** - Track change notifications to all loaded plugins

### Changed
- Updated version to 1.1.0 across all projects
- Added RADIO toggle button to transport controls
- Added Radio Streaming entry to Dev Hub plugin registry

### Technical
- New `PulseDeck.Core.Radio` namespace with `IRadioService`, `RadioService`, `IcyMetadataReader`
- New `RadioStation` model with ICY metadata properties
- New `PluginLoader`, `PluginLoadContext`, `PluginManifest` classes
- Extended `MainViewModel` with radio properties and commands

### Documentation
- Updated docs/DEVKIT.md - Plugin system now fully documented
- Updated docs/THEME-FORMAT.md - Added design guidelines
- Updated README.md - v1.1.0 features

---

## [1.0.0] - 2026-01-23

### 🎉 Initial Public Release

PulseDeck PRO 2026 - The Future of Desktop Nostalgia

### ✨ Features

#### Audio Engine
- **10-Band Parametric Equalizer** with 13 professional presets (Flat, Rock, Pop, Jazz, Classical, Electronic, Hip Hop, Acoustic, Bass Boost, Treble Boost, Vocal, Loudness, Custom)
- **Real-time FFT Spectrum Visualizer** - 32-bar display with customizable colors
- **Dual VU Meters** with authentic needle movement physics
- **Gapless Playback** support for seamless listening
- **Multi-format support**: MP3, WAV, FLAC, AAC, M4A, OGG, WMA, AIFF

#### DJ Tools
- **Pitch Control** - ±50% speed adjustment with tempo lock
- **A/B Loop** - Set loop points for seamless section repeat
- **4 Cue Points** - Mark and jump to important moments
- **BPM Display** - Automatic tempo detection

#### Theme System
- **Hot Theme Switching** - Change skins instantly at runtime
- **3 Built-in Themes**: WinAmp Classic, Neon Glow, Dark Modern
- **JSON-based Theme Format v1.0** - Create themes without coding
- **CRT Scanlines & Display Sweep** - Authentic retro effects

#### User Interface
- **LED Display** - Retro-style time and track info with glow effects
- **Scrolling Marquee** - Classic WinAmp title scrolling
- **Beveled Buttons** - Authentic 90s aesthetic
- **Metallic Frame** - Gradient-based chrome look

#### Playlist Management
- **Drag & Drop** - Add files and folders instantly
- **M3U/PLS Support** - Import/export playlists
- **Shuffle & Repeat** - Multiple playback modes (Off, One, All)
- **Track Metadata** - Artist, title, album, duration display

#### Developer Features
- **Dev Hub Panel** - Theme + plugin registry for community growth
- **Desktop Launcher Creation** - Create shortcuts from Help menu
- **Plugin Architecture** - IDjPlugin contracts for extensions
- **Comprehensive Dev Kit** - Documentation for theme and plugin creators

### 🛠️ Technical Details
- .NET 9.0 runtime
- WPF with hardware-accelerated rendering
- NAudio 2.2.1 audio engine
- CommunityToolkit.Mvvm for clean MVVM architecture
- Microsoft.Extensions.DependencyInjection

### 📖 Documentation
- README.md - Project overview and quick start
- docs/DEVKIT.md - Plugin development guide
- docs/THEME-FORMAT.md - Theme JSON specification v1.0
- docs/THEMES.md - Theme design guidelines
- CONTRIBUTING.md - Contribution guide
- CODE_OF_CONDUCT.md - Community standards
- SECURITY.md - Security policy
- LICENSE - MIT License

---

## [Pre-release History]

### 2.6.0 - 2026-01-22
- Added Dev Kit documentation and theme guide
- Added desktop launcher creation
- Added Dev Hub actions and status metrics
- Added DJ plugin contracts for community extensions
- Added CRT scanlines and display sweep overlay

### 2.5.5 - 2026-01-22
- UI layout improvements and theme hot-swapping
- Window sizing upgrades for pro mode
- Help menu refinements

### 2.5.0 - 2026-01-21
- Initial internal build with core audio features
- EQ system implementation
- DJ tools panel
- Theme system foundation
