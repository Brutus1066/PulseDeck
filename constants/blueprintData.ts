
export const BLUEPRINT_CONTENT = {
  executive: {
    name: "PulseDeck",
    version: "1.0.0",
    creator: "LAZYFROG-KZ",
    website: "kindware.dev",
    tagline: "The Future of Desktop Nostalgia",
    summary: "PulseDeck is a high-performance Windows 11 audio player that bridges the gap between the tactile, modular feel of 1998-era software and the clean, hardware-accelerated capabilities of modern .NET. It is designed for audiophiles who miss 'physical' interfaces without sacrificing high-resolution audio support (FLAC/OGG) or library scale.",
    stackReasoning: "The .NET 8/9 + WPF (Windows Presentation Foundation) stack is selected for its deep integration with Windows desktop features, hardware acceleration via DirectX, and robust MVVM support. NAudio provides the precision needed for low-latency audio processing and FFT data extraction for visualization."
  },
  architecture: {
    pattern: "Model-View-ViewModel (MVVM)",
    modules: [
      { name: "AudioEngine", desc: "Core playback wrapper around NAudio. Handles buffering, device routing, and stream decoding." },
      { name: "PlaylistService", desc: "Manages the active queue, shuffling logic, and M3U/PLS serialization." },
      { name: "LibraryIndexService", desc: "A SQLite-backed service for rapid indexing of multi-terabyte music collections." },
      { name: "SkinEngine", desc: "JSON-driven runtime UI layout and asset applicator." },
      { name: "VisualizerEngine", desc: "Real-time FFT processor for spectral and oscillographic data." }
    ],
    folderStructure: `
/src
  /PulseDeck.Core
    /Audio         <- NAudio wrappers
    /Services      <- Logic & Data access
    /Models        <- Plain C# objects
  /PulseDeck.UI
    /ViewModels    <- Logic for View state
    /Views         <- XAML Files
    /Controls      <- Custom Beveled Widgets
    /Assets        <- PNG Skin regions
  /PulseDeck.Tests <- Unit/Integration tests
`
  },
  models: {
    track: "Guid Id, string Title, string Artist, string Album, TimeSpan Duration, string FilePath",
    playlist: "string Name, List<Track> Items, DateTime LastModified",
    skin: "string SkinName, string Author, Dictionary<string, Rect> ImageMap, Color AccentColor"
  },
  milestones: [
    { id: "M0", name: "Core Scaffolding", criteria: "App boots, empty window shows, DI container initialized." },
    { id: "M1", name: "NAudio Integration", criteria: "Can play local MP3/WAV/FLAC with volume control." },
    { id: "M2", name: "Playlist Management", criteria: "Drag-and-drop files to list; Save/Load M3U files." },
    { id: "M3", name: "Visualizer Stage", criteria: "Canvas rendering spectrum bars at 60fps based on audio buffer." },
    { id: "M4", name: "Library Indexing", criteria: "Scan folder of 10k tracks in under 10 seconds; instant search." },
    { id: "M5", name: "Theming System", criteria: "Switch between 'Default' and 'Neon' skins via JSON config." }
  ]
};
