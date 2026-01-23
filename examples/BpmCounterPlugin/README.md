# 🎵 PulseDeck BPM Counter Plugin

> **Example Plugin** by LAZYFROG-KZ | [kindware.dev](https://kindware.dev)

A sample DJ plugin demonstrating the PulseDeck plugin architecture.

---

## 📋 What This Plugin Does

- Detects BPM (beats per minute) when a track is loaded
- Displays tempo in the PulseDeck status bar
- Demonstrates the `IDjPlugin` interface implementation

---

## 🚀 Building the Plugin

### Prerequisites
- .NET 9.0 SDK
- Visual Studio 2022 or VS Code

### Build Steps

```bash
cd examples/BpmCounterPlugin
dotnet build -c Release
```

The output DLL will be in `bin/Release/net9.0-windows/`.

---

## 📦 Installation (Future)

Once plugin loading is implemented in PulseDeck:

1. Copy `PulseDeck.BpmCounter.dll` to the `/plugins/` folder
2. Restart PulseDeck
3. The plugin will appear in the Dev Hub

---

## 🔧 Code Structure

```
BpmCounterPlugin/
├── BpmCounterPlugin.csproj   # Project file
├── BpmCounterPlugin.cs       # Main plugin class
└── README.md                 # This file
```

---

## 📝 Key Concepts Demonstrated

### 1. Plugin Interface

```csharp
public class BpmCounterPlugin : IDjPlugin
{
    public string Id => "pulsedeck.examples.bpmcounter";
    public string Name => "BPM Counter";
    public string Version => "1.0.0";
    // ...
}
```

### 2. Initialization

```csharp
public void Initialize(IDjPluginContext context)
{
    _context = context;
    _context.SetStatus($"{Name} loaded");
}
```

### 3. Track Events

```csharp
public void OnTrackChanged(Track? track)
{
    // Respond to new tracks
    AnalyzeBpm(track);
}
```

---

## 🛠️ Extending This Example

Ideas for enhancement:

- **Real BPM detection** using FFT onset analysis
- **Tap tempo** button for manual BPM entry
- **Beat sync** with visual cues
- **History tracking** of analyzed tracks

---

## 📄 License

MIT License - Part of the PulseDeck Project

---

*See [DEVKIT.md](../../docs/DEVKIT.md) for full plugin development guide.*
