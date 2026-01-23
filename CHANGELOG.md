# Changelog

All notable changes to PulseDeck PRO are documented here.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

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
- docs/CONTRIBUTING.md - Contribution guide
- CONTRIBUTING.md - Quick contribution reference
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
