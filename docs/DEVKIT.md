# 🔧 PulseDeck Dev Kit

> **Branding**: LAZYFROG-KZ | [kindware.dev](https://kindware.dev)

Build plugins and tools that extend PulseDeck without breaking core playback.

---

## 📋 Table of Contents

1. [Purpose](#purpose)
2. [Plugin Contracts](#plugin-contracts)
3. [DJ Plugin Workflow](#dj-plugin-workflow)
4. [Plugin Loading Architecture](#plugin-loading-architecture)
5. [Sandboxing & Security](#sandboxing--security)
6. [Logging & Diagnostics](#logging--diagnostics)
7. [Theme Pack Loader](#theme-pack-loader)
8. [Plugin Registry](#plugin-registry)
9. [Style Guidelines](#style-guidelines)
10. [Roadmap](#roadmap)

---

## Purpose

Provide a **safe extension surface** for theme creators and DJ tool builders without breaking core playback stability.

---

## Plugin Contracts

Contracts live in `src/PulseDeck.Core/Plugins/`:

| Interface | Description |
|-----------|-------------|
| `IDjPlugin` | Main plugin interface |
| `IDjPluginContext` | Context for accessing services |

---

## DJ Plugin Workflow

```csharp
// 1. Create a class library project
// 2. Reference PulseDeck.Core
// 3. Implement IDjPlugin

public class MyPlugin : IDjPlugin
{
    public string Name => "My DJ Tool";
    public string Version => "1.0.0";
    public string Author => "Your Name";
    
    public void Initialize(IDjPluginContext context)
    {
        // Access AudioService, EqualizerService, etc.
        var audio = context.AudioService;
    }
    
    public void Dispose() { }
}
```

> 💡 **See the complete example:** [examples/BpmCounterPlugin/](../examples/BpmCounterPlugin/)

---

## Plugin Loading Architecture

### Current Status
The plugin system is **stub-ready** with UI in the Dev Hub.

### Planned Architecture

```
/plugins/
  ├── MyPlugin/
  │   ├── manifest.json      # Plugin metadata
  │   ├── MyPlugin.dll       # Main assembly
  │   └── dependencies/      # Plugin-specific deps
  └── AnotherPlugin/
      └── ...
```

### Load Sequence (Planned)

1. **Scan** `/plugins/` folder on startup
2. **Validate** manifest.json for required fields
3. **Load** assemblies in isolated context
4. **Initialize** plugins via `IDjPlugin.Initialize()`
5. **Register** with the plugin manager

---

## 🔒 Sandboxing & Security

> ⚠️ **Coming Soon** - Plugin isolation is a priority for v1.1

### Planned Security Features

| Feature | Description | Status |
|---------|-------------|--------|
| **Assembly Isolation** | Load plugins in separate `AssemblyLoadContext` | 🔜 v1.1 |
| **Permission System** | Plugins declare required permissions | 🔜 v1.2 |
| **API Restrictions** | Limited access to core services | 🔜 v1.1 |
| **Signature Verification** | Signed plugins from trusted sources | 🔜 v1.3 |

### Permission Levels (Planned)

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

> ⚠️ **Coming Soon** - Comprehensive plugin logging in v1.1

### Planned Logging Features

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
| v1.1 | Basic plugin loading | 🔜 Next |
| v1.1 | Assembly sandboxing | 🔜 Next |
| v1.1 | Plugin logging | 🔜 Next |
| v1.2 | Permission system | 📋 Planned |
| v1.2 | Plugin marketplace | 📋 Planned |
| v1.3 | Signed plugins | 📋 Planned |

---

## 🤝 Contributing

Want to build a plugin? See [CONTRIBUTING.md](CONTRIBUTING.md) for guidelines.

Questions? Open an issue on [GitHub](https://github.com/LAZYFROG-KZ/PulseDeck).

---

*Part of the PulseDeck Project by LAZYFROG-KZ*

