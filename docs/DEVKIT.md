# 🔧 PulseDeck Dev Kit

> **Branding**: LAZYFROG-KZ | [kindware.dev](https://kindware.dev)
> **Version**: 1.1.0 | **Status**: ✅ Plugin System Implemented

Build plugins and tools that extend PulseDeck without breaking core playback.

---

## 📋 Table of Contents

1. [Purpose](#purpose)
2. [Quick Start](#quick-start)
3. [Plugin Contracts](#plugin-contracts)
4. [DJ Plugin Workflow](#dj-plugin-workflow)
5. [Plugin Loading Architecture](#plugin-loading-architecture)
6. [Manifest Format](#manifest-format)
7. [Sandboxing & Security](#sandboxing--security)
8. [Logging & Diagnostics](#logging--diagnostics)
9. [Theme Pack Loader](#theme-pack-loader)
10. [Plugin Registry](#plugin-registry)
11. [Style Guidelines](#style-guidelines)
12. [Roadmap](#roadmap)

---

## Purpose

Provide a **safe extension surface** for theme creators and DJ tool builders without breaking core playback stability.

---

## Quick Start

### Create a Plugin in 5 Steps

```bash
# 1. Create plugin project
mkdir plugins/MyPlugin && cd plugins/MyPlugin
dotnet new classlib -n MyPlugin -f net9.0

# 2. Add PulseDeck.Core reference
dotnet add reference ../../src/PulseDeck.Core/PulseDeck.Core.csproj

# 3. Implement IDjPlugin (see DJ Plugin Workflow)

# 4. Create manifest.json (see Manifest Format)

# 5. Build and restart PulseDeck
dotnet build -c Release
```

Your plugin will be discovered and loaded automatically!

---

## Plugin Contracts

Contracts live in `src/PulseDeck.Core/Plugins/`:

| Interface | Description |
|-----------|-------------|
| `IDjPlugin` | Main plugin interface with lifecycle methods |
| `IDjPluginContext` | Context for accessing audio/EQ/playlist services |

### IDjPlugin Interface

```csharp
public interface IDjPlugin
{
    string Id { get; }           // Unique identifier
    string Name { get; }         // Display name
    string Description { get; }  // Short description
    string Version { get; }      // Semantic version

    void Initialize(IDjPluginContext context);  // Called on load
    void OnTrackChanged(Track? track);          // Track change event
    void Shutdown();                            // Called on unload
}
```

---

## DJ Plugin Workflow

### Complete Example

```csharp
using PulseDeck.Core.Models;
using PulseDeck.Core.Plugins;

public class BpmCounterPlugin : IDjPlugin
{
    private IDjPluginContext? _context;

    public string Id => "bpm-counter";
    public string Name => "BPM Counter";
    public string Description => "Displays current track BPM";
    public string Version => "1.0.0";

    public void Initialize(IDjPluginContext context)
    {
        _context = context;
        // Access services via context
        // _context.AudioService, _context.EqualizerService, etc.
    }

    public void OnTrackChanged(Track? track)
    {
        if (track == null) return;

        // Analyze BPM, update UI, etc.
        System.Diagnostics.Debug.WriteLine($"Now playing: {track.Title}");
    }

    public void Shutdown()
    {
        // Cleanup resources
        _context = null;
    }
}
```

> 💡 **See the complete example:** [examples/BpmCounterPlugin/](../examples/BpmCounterPlugin/)

---

## Plugin Loading Architecture

### Current Status (v1.1.0)
The plugin system is **fully implemented** with:
- ✅ AssemblyLoadContext isolation
- ✅ Manifest-based discovery
- ✅ Runtime enable/disable
- ✅ Track change notifications

### Folder Structure

```
/plugins/
  ├── MyPlugin/
  │   ├── manifest.json      # Required: Plugin metadata
  │   ├── MyPlugin.dll       # Required: Main assembly (EntryPoint)
  │   └── dependencies/      # Optional: Plugin-specific deps
  └── AnotherPlugin/
      └── ...
```

### Load Sequence

```
┌─────────────────────────────────────────────────────────────────┐
│                      PulseDeck Startup                          │
├─────────────────────────────────────────────────────────────────┤
│ 1. PluginLoader.ScanAndLoadAsync("/plugins/")                   │
│    ├── Scan directory for plugin folders                        │
│    └── For each folder with manifest.json:                      │
│                                                                 │
│ 2. Parse manifest.json                                          │
│    ├── Deserialize to PluginManifest                           │
│    └── Add to DiscoveredPlugins list                           │
│                                                                 │
│ 3. If manifest.Enabled == true:                                 │
│    ├── Create PluginLoadContext (isolated AssemblyLoadContext) │
│    ├── Load assembly from EntryPoint path                       │
│    ├── Find class matching manifest.PluginClass                │
│    ├── Verify implements IDjPlugin                             │
│    ├── Create instance via Activator.CreateInstance()          │
│    └── Call plugin.Initialize(context)                         │
│                                                                 │
│ 4. Add to LoadedPlugins list                                    │
│    └── Fire PluginChanged event                                │
└─────────────────────────────────────────────────────────────────┘
```

### Runtime Management

```csharp
// Enable a plugin at runtime
await pluginLoader.EnablePluginAsync("plugin-id", context);

// Disable (unload) a plugin
pluginLoader.DisablePlugin("plugin-id");

// Notify all plugins of track change
pluginLoader.NotifyTrackChanged(currentTrack);

// Unload all plugins (on shutdown)
pluginLoader.UnloadAll();
```

---

## Manifest Format

### Required Fields

```json
{
  "id": "my-plugin",
  "name": "My Plugin",
  "version": "1.0.0",
  "author": "Your Name",
  "description": "What this plugin does",
  "entryPoint": "MyPlugin.dll",
  "pluginClass": "MyPlugin.MyPluginClass"
}
```

### Full Example

```json
{
  "id": "bpm-counter",
  "name": "BPM Counter",
  "version": "1.0.0",
  "author": "LAZYFROG-KZ",
  "description": "Displays current track BPM with tap tempo support",
  "entryPoint": "BpmCounterPlugin.dll",
  "pluginClass": "BpmCounterPlugin.BpmCounterPlugin",
  "enabled": true,
  "compatibility": "PulseDeck >= 1.1.0",
  "homepage": "https://github.com/LAZYFROG-KZ/BpmCounterPlugin",
  "tags": ["dj", "bpm", "tempo"]
}
```

### Field Reference

| Field | Required | Description |
|-------|----------|-------------|
| `id` | ✅ | Unique identifier (lowercase, hyphens) |
| `name` | ✅ | Display name |
| `version` | ✅ | Semantic version (X.Y.Z) |
| `author` | ✅ | Plugin author |
| `description` | ✅ | Short description |
| `entryPoint` | ✅ | DLL filename relative to plugin folder |
| `pluginClass` | ✅ | Full class name implementing IDjPlugin |
| `enabled` | ❌ | Auto-load on startup (default: true) |
| `compatibility` | ❌ | PulseDeck version requirement |
| `homepage` | ❌ | Plugin homepage URL |
| `tags` | ❌ | Searchable tags array |

---

## 🔒 Sandboxing & Security

### Current Implementation (v1.1.0)

| Feature | Description | Status |
|---------|-------------|--------|
| **Assembly Isolation** | Plugins load in separate `AssemblyLoadContext` | ✅ Done |
| **Collectible Contexts** | Assemblies can be fully unloaded | ✅ Done |
| **Error Isolation** | Plugin exceptions don't crash host | ✅ Done |

### Planned Security Features

| Feature | Description | Status |
|---------|-------------|--------|
| **Permission System** | Plugins declare required permissions | 🔜 v1.2 |
| **API Restrictions** | Limited access to core services | 🔜 v1.2 |
| **Signature Verification** | Signed plugins from trusted sources | 🔜 v1.3 |

### Permission Levels (Planned for v1.2)

```json
{
  "permissions": {
    "audio.read": true,      // Listen to audio events
    "audio.control": false,  // Cannot control playback
    "ui.overlay": true,      // Can show overlays
    "filesystem": false      // No file system access
  }
}
```

---

## 📊 Logging & Diagnostics

### Current Implementation (v1.1.0)

- **Debug Output** — Plugin load/error messages via `System.Diagnostics.Debug`
- **PluginChanged Event** — Fires on load/unload with success/error status
- **Error Messages** — Stored in `LoadedPlugin.ErrorMessage` property

### Planned Logging Features (v1.2)

| Feature | Description |
|---------|-------------|
| **Plugin Logs** | Per-plugin log files in `/logs/plugins/` |
| **Load Status** | Visual indicators in Dev Hub |
| **Error Capture** | Automatic exception logging |
| **Performance** | CPU/memory monitoring per plugin |

### Log Levels

```
[DEBUG] Plugin 'MyTool' method called
[INFO]  Plugin 'MyTool' initialized successfully
[WARN]  Plugin 'MyTool' using deprecated API
[ERROR] Plugin 'MyTool' threw exception: ...
```

### Dev Hub Integration (Planned)

- **Green dot** = Plugin healthy
- **Yellow dot** = Plugin has warnings
- **Red dot** = Plugin failed to load
- **View Logs** button for each plugin

---

## Theme Pack Loader

The Dev Hub includes a **theme pack loader stub** that accepts:

- `.pdtheme` files (PulseDeck theme package)
- `.zip` archives (compressed theme folder)

### Installation Flow (Planned)

1. User drags file onto "Install from File" area
2. Archive extracted to temp folder
3. `manifest.json` validated
4. Preview shown with theme colors
5. User confirms installation
6. Theme copied to `/user-themes/`

---

## Plugin Registry

The Dev Hub includes an **Install from Folder** stub for future plugin installation.

### Registry Features (Planned)

- Validate plugin manifest
- Check version compatibility
- Register plugin with manager
- Enable/disable per plugin
- Update detection

---

## Style Guidelines

When building plugins:

| Do | Don't |
|----|-------|
| ✅ Use PulseDeck color tokens | ❌ Hardcode colors |
| ✅ Follow LED/retro aesthetic | ❌ Use flat/generic UI |
| ✅ Match existing button styles | ❌ Create clashing elements |
| ✅ Respect spacing/margins | ❌ Overcrowd the interface |

### Example UI Resources

```xml
<Button Style="{StaticResource PulseDeckButton}"
        Background="{DynamicResource ButtonBackground}"
        Foreground="{DynamicResource LedText}">
    My Plugin
</Button>
```

---

## 🗺️ Roadmap

| Version | Feature | Status |
|---------|---------|--------|
| v1.0 | Plugin contracts & stubs | ✅ Done |
| v1.1 | AssemblyLoadContext isolation | ✅ Done |
| v1.1 | Manifest-based discovery | ✅ Done |
| v1.1 | Runtime enable/disable | ✅ Done |
| v1.1 | Track change notifications | ✅ Done |
| v1.2 | Permission system | 📋 Planned |
| v1.2 | Enhanced plugin logging | 📋 Planned |
| v1.2 | Plugin marketplace | 📋 Planned |
| v1.3 | Signed plugins | 📋 Planned |
| v1.3 | Plugin settings UI | 📋 Planned |

---

## 🤝 Contributing

Want to build a plugin? See [CONTRIBUTING.md](CONTRIBUTING.md) for guidelines.

Questions? Open an issue on [GitHub](https://github.com/Brutus1066/PulseDeck).

---

*Part of the PulseDeck Project by LAZYFROG-KZ | kindware.dev*

