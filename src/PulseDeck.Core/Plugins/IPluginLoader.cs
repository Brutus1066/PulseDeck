namespace PulseDeck.Core.Plugins;

/// <summary>
/// Interface for loading and managing DJ plugins.
/// </summary>
public interface IPluginLoader : IDisposable
{
    /// <summary>Fired when a plugin is loaded or unloaded.</summary>
    event EventHandler<PluginEventArgs>? PluginChanged;

    /// <summary>All discovered plugins (loaded or not).</summary>
    IReadOnlyList<PluginManifest> DiscoveredPlugins { get; }

    /// <summary>Currently loaded and enabled plugins.</summary>
    IReadOnlyList<LoadedPlugin> LoadedPlugins { get; }

    /// <summary>Scan plugins folder and load enabled plugins.</summary>
    Task ScanAndLoadAsync(string pluginsFolder, IDjPluginContext context);

    /// <summary>Enable a plugin by ID (loads if not loaded).</summary>
    Task<bool> EnablePluginAsync(string pluginId, IDjPluginContext context);

    /// <summary>Disable a plugin by ID (unloads).</summary>
    bool DisablePlugin(string pluginId);

    /// <summary>Unload all plugins.</summary>
    void UnloadAll();

    /// <summary>Notify all plugins of track change.</summary>
    void NotifyTrackChanged(PulseDeck.Core.Models.Track? track);
}

public class PluginEventArgs : EventArgs
{
    public string PluginId { get; }
    public bool IsLoaded { get; }
    public string? Error { get; }

    public PluginEventArgs(string pluginId, bool isLoaded, string? error = null)
    {
        PluginId = pluginId;
        IsLoaded = isLoaded;
        Error = error;
    }
}
