namespace PulseDeck.Core.Plugins;

/// <summary>
/// Plugin manifest loaded from manifest.json in plugin folder.
/// </summary>
public record PluginManifest(
    string Id,
    string Name,
    string Version,
    string Author,
    string EntryPoint,
    string PluginClass,
    bool Enabled = true)
{
    /// <summary>Short description shown in Dev Hub.</summary>
    public string Description { get; init; } = "";

    /// <summary>Website or repo URL.</summary>
    public string Url { get; init; } = "";

    /// <summary>Minimum PulseDeck version required.</summary>
    public string MinHostVersion { get; init; } = "1.0.0";

    /// <summary>Plugin folder path (set at load time).</summary>
    public string FolderPath { get; set; } = "";
}

/// <summary>
/// Runtime state of a loaded plugin.
/// </summary>
public class LoadedPlugin
{
    public required PluginManifest Manifest { get; init; }
    public required IDjPlugin Instance { get; init; }
    public PluginLoadContext? LoadContext { get; init; }
    public bool IsEnabled { get; set; } = true;
    public string? ErrorMessage { get; set; }
}
