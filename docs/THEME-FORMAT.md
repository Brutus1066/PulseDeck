# PulseDeck Theme Format v1.0

> **Author:** LAZYFROG-KZ | **Website:** kindware.dev  
> **Version:** 1.0.0 | **Compatibility:** PulseDeck PRO 2026+

---

## 🎨 Overview

PulseDeck uses a **JSON-based theme system** that allows anyone to create custom themes without coding or recompiling. Themes are pure data—colors, fonts, and assets—that get loaded at runtime.

### Benefits
- ✅ **No code required** — Just JSON + optional image assets
- ✅ **Hot reload** — Switch themes instantly via the UI
- ✅ **Community sharing** — Zip your theme folder and share it
- ✅ **Version controlled** — Theme format is versioned separately from the app

### How Themes Work (Technical)

When you select a theme, PulseDeck's `ThemeService.cs` loads the `manifest.json` and calls `ThemeLoader.cs` to:

1. **Parse the JSON** — Deserialize manifest into `ThemeManifest` object
2. **Map palette keys to WPF resources** — Each color key (e.g., `led.text`) maps to a WPF resource key (e.g., `LedTextColor`, `LedTextBrush`)
3. **Apply to Application.Resources** — Colors are applied to `Application.Current.Resources` at runtime
4. **Trigger UI update** — All controls using `{DynamicResource}` bindings update automatically

**Key files:**
- `src/PulseDeck.UI/Themes/ThemeLoader.cs` — JSON parsing and resource application
- `src/PulseDeck.UI/Themes/ThemeManifest.cs` — Data models for manifest structure
- `src/PulseDeck.UI/Services/ThemeService.cs` — Theme switching logic

---

## 📥 Quick Start Template

Download the starter template to begin creating your theme:

📦 **[Download Theme Template (GitHub Release)](https://github.com/LAZYFROG-KZ/PulseDeck/releases/latest)**

Or copy an existing theme:
```bash
cp -r themes/WinAmp-Classic themes/My-Theme
```

---

## 📁 Theme Structure

```
themes/
└── My-Custom-Theme/
    ├── manifest.json        # Required: Theme metadata & colors
    ├── preview.png          # Optional: 320x200 preview image
    ├── brushes/             # Optional: Custom button/background images
    │   ├── play.png
    │   ├── pause.png
    │   └── eq-bg.png
    └── fonts/               # Optional: Custom fonts
        └── MyFont.ttf
```

---

## 📋 manifest.json Schema

### Required Fields

```json
{
  "name": "My Theme Name",
  "id": "my-theme-id",
  "author": "Your Name",
  "version": "1.0.0",
  "description": "A brief description of your theme",
  "format_version": "1.0"
}
```

### Full Example

```json
{
  "name": "Neon Glow",
  "id": "neon-glow",
  "author": "LAZYFROG-KZ",
  "version": "2.6.0",
  "description": "Cyberpunk-inspired neon glow theme with pink/cyan accents",
  "format_version": "1.0",
  "preview": "preview.png",
  
  "palette": {
    "frame": {
      "dark": "#0A0A12",
      "mid": "#141428",
      "light": "#1E1E3C",
      "highlight": "#282850"
    },
    "bevel": {
      "light": "#3A3A6A",
      "dark": "#050508"
    },
    "led": {
      "background": "#050510",
      "text": "#00FFFF",
      "textDim": "#004D4D",
      "accent": "#00FFFF",
      "glow": "#00FFFF"
    },
    "spectrum": {
      "low": "#00FFFF",
      "mid": "#FF00FF",
      "high": "#FF00AA",
      "peak": "#FFFFFF"
    },
    "button": {
      "face": "#1A1A3A",
      "hover": "#2A2A5A",
      "pressed": "#101020"
    },
    "titleBar": {
      "start": "#1A0020",
      "mid": "#400050",
      "end": "#800080",
      "text": "#FFFFFF"
    },
    "playlist": {
      "background": "#080810",
      "text": "#00FFFF",
      "selected": "#1A1A4A",
      "hover": "#0D0D2A"
    },
    "slider": {
      "track": "#101020",
      "thumb": "#3A3A6A"
    }
  },
  
  "fonts": {
    "main": { "family": "Consolas", "weight": "Bold" },
    "display": { "family": "Consolas", "weight": "Bold" },
    "labels": { "family": "Arial", "weight": "Bold" }
  },
  
  "effects": {
    "ledGlow": {
      "color": "#00FFFF",
      "blurRadius": 12,
      "opacity": 0.9
    }
  },
  
  "assets": {
    "playButton": "brushes/play.png",
    "bevelStyle": "neon"
  },
  
  "compatibility": ["PulseDeckPro >= 2026.01"]
}
```

---

## 🎨 Palette Reference

### Frame Colors
Controls the main window frame/background gradients.

| Key | Description | Example |
|-----|-------------|---------|
| `dark` | Darkest frame color | `#1A1A1A` |
| `mid` | Middle frame color | `#2A2A2A` |
| `light` | Lighter frame color | `#3D3D3D` |
| `highlight` | Highlight/accent frame | `#4A4A4A` |

### Bevel Colors
Classic WinAmp-style 3D beveled button edges.

| Key | Description | Example |
|-----|-------------|---------|
| `light` | Top-left bevel (raised look) | `#5A5A5A` |
| `dark` | Bottom-right bevel (shadow) | `#0A0A0A` |

### LED Colors
The classic digital LED display and text.

| Key | Description | Example |
|-----|-------------|---------|
| `background` | Display background | `#0A1408` |
| `text` | Main LED text | `#00FF41` |
| `textDim` | Inactive/dim LED | `#004D13` |
| `accent` | Highlights | `#00FF41` |
| `glow` | Glow effect color | `#00FF00` |

### Button Colors
Transport and control buttons.

| Key | Description | Example |
|-----|-------------|---------|
| `face` | Normal button | `#3A3A3A` |
| `hover` | Mouse over | `#4A4A4A` |
| `pressed` | Clicked/active | `#2A2A2A` |

### Spectrum Colors
Audio visualizer gradient (bottom to top).

| Key | Description | Example |
|-----|-------------|---------|
| `low` | Bass (bottom) | `#00FF00` |
| `mid` | Mids | `#FFFF00` |
| `high` | Highs | `#FF6600` |
| `peak` | Peak (top) | `#FF0000` |

---

## ✨ Effects Reference

The `effects` section allows you to customize visual effects like glows and blur. These are applied as WPF `DropShadowEffect` or `BlurEffect` on elements.

### LED Glow Effect

The `ledGlow` effect creates the classic LED glow around the display.

```json
"effects": {
  "ledGlow": {
    "color": "#00FF00",
    "blurRadius": 8,
    "opacity": 0.7
  }
}
```

| Key | Type | Description | Default |
|-----|------|-------------|---------|
| `color` | string | Glow color (hex) | Same as `led.glow` |
| `blurRadius` | number | Blur spread (2-20) | `8` |
| `opacity` | number | Glow intensity (0.0-1.0) | `0.7` |

### Planned Effects (Future)

| Effect | Description | Status |
|--------|-------------|--------|
| `buttonGlow` | Hover glow on buttons | 🔜 Planned |
| `spectrumBlur` | Motion blur on visualizer | 🔜 Planned |
| `scanlines` | CRT scanline overlay | 🔜 Planned |
| `vignette` | Edge darkening | 🔜 Planned |

---

## 🚀 Creating Your First Theme

### Step 1: Copy the Template
```bash
cp -r themes/WinAmp-Classic themes/My-Theme
```

### Step 2: Edit manifest.json
Change the colors in `palette` to match your vision.

### Step 3: Test It
1. Restart PulseDeck (or click THEMES button)
2. Select your theme from the dropdown
3. Colors should change instantly!

### Step 4: Share It
```bash
cd themes
zip -r My-Theme.zip My-Theme/
```

Share the zip file with the community!

---

## 🔧 Theme Validation

PulseDeck validates themes on load. Common issues:

| Error | Solution |
|-------|----------|
| `manifest.json not found` | Ensure file exists in theme root |
| `Missing required field: name` | Add `"name"` to manifest |
| `Invalid color format` | Use hex colors like `#RRGGBB` |
| `Asset not found` | Check paths in `assets` section |

---

## 📚 Resources

- **WinAmp Skin Archive**: [winamp.com/skins](https://winamp.com/skins) (for inspiration)
- **Color Palette Tools**: [coolors.co](https://coolors.co)
- **PulseDeck GitHub**: [github.com/kindwaredev/pulsedeck](https://github.com/kindwaredev)

---

## 💡 Theme Ideas

- **WinAmp Classic Ports** — Recreate famous Winamp skins
- **Modern Dark** — Sleek, minimal dark themes  
- **Neon/Cyberpunk** — Bright glows on dark backgrounds
- **Retro CRT** — Scanlines and phosphor glow
- **DJ Branded** — Custom themes for DJs
- **Holiday Themes** — Seasonal color schemes

---

## 📝 Changelog

### v1.0 (2026-01-23)
- Initial theme format specification
- JSON manifest with palette, fonts, effects, assets
- Support for custom preview images

---

---

## Design Guidelines

### Goals

PulseDeck themes preserve a WinAmp-era aesthetic with modern readability. Keep beveled edges, LED readouts, and high-contrast accents.

### Contribution Rules

- Preserve the PulseDeck PRO branding and "WinAmp-classic" feel
- Avoid flat "vibecode" styles; keep bevels, LED glow, metallic frame
- Test in both light and dark environments

---

*Made with 💚 by LAZYFROG-KZ @ kindware.dev*
