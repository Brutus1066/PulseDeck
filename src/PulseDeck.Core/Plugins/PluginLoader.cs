using System.Reflection;
using System.Text.Json;

namespace PulseDeck.Core.Plugins;

/// <summary>
/// Loads and manages DJ plugins with AssemblyLoadContext isolation.
/// Scans /plugins/ folder for manifest.json files.
/// </summary>
public class PluginLoader : IPluginLoader
{
    private readonly List<PluginManifest> _discovered = new();
    private readonly List<LoadedPlugin> _loaded = new();
    private bool _disposed;

    public event EventHandler<PluginEventArgs>? PluginChanged;

    public IReadOnlyList<PluginManifest> DiscoveredPlugins => _discovered.AsReadOnly();
    public IReadOnlyList<LoadedPlugin> LoadedPlugins => _loaded.AsReadOnly();

    public async Task ScanAndLoadAsync(string pluginsFolder, IDjPluginContext context)
    {
        _discovered.Clear();

        if (!Directory.Exists(pluginsFolder))
        {
            Directory.CreateDirectory(pluginsFolder);
            return;
        }

        // Scan for plugin folders containing manifest.json
        foreach (var dir in Directory.GetDirectories(pluginsFolder))
        {
            var manifestPath = Path.Combine(dir, "manifest.json");
            if (!File.Exists(manifestPath)) continue;

            try
            {
                var json = await File.ReadAllTextAsync(manifestPath);
                var manifest = JsonSerializer.Deserialize<PluginManifest>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (manifest == null) continue;

                manifest.FolderPath = dir;
                _discovered.Add(manifest);

                // Load if enabled
                if (manifest.Enabled)
                    await LoadPluginAsync(manifest, context);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to parse manifest in {dir}: {ex.Message}");
            }
        }
    }

    private async Task LoadPluginAsync(PluginManifest manifest, IDjPluginContext context)
    {
        if (_loaded.Any(p => p.Manifest.Id == manifest.Id))
            return; // Already loaded

        var dllPath = Path.Combine(manifest.FolderPath, manifest.EntryPoint);
        if (!File.Exists(dllPath))
        {
            PluginChanged?.Invoke(this, new PluginEventArgs(manifest.Id, false, $"DLL not found: {manifest.EntryPoint}"));
            return;
        }

        try
        {
            // Create isolated load context
            var loadContext = new PluginLoadContext(dllPath);

            // Load assembly
            var assembly = await Task.Run(() => loadContext.LoadFromAssemblyPath(dllPath));

            // Find plugin class
            var pluginType = assembly.GetType(manifest.PluginClass);
            if (pluginType == null || !typeof(IDjPlugin).IsAssignableFrom(pluginType))
            {
                loadContext.Unload();
                PluginChanged?.Invoke(this, new PluginEventArgs(manifest.Id, false, $"Plugin class not found or invalid: {manifest.PluginClass}"));
                return;
            }

            // Instantiate plugin
            var instance = (IDjPlugin?)Activator.CreateInstance(pluginType);
            if (instance == null)
            {
                loadContext.Unload();
                PluginChanged?.Invoke(this, new PluginEventArgs(manifest.Id, false, "Failed to create plugin instance"));
                return;
            }

            // Initialize plugin
            instance.Initialize(context);

            var loaded = new LoadedPlugin
            {
                Manifest = manifest,
                Instance = instance,
                LoadContext = loadContext,
                IsEnabled = true
            };

            _loaded.Add(loaded);
            PluginChanged?.Invoke(this, new PluginEventArgs(manifest.Id, true));
        }
        catch (Exception ex)
        {
            PluginChanged?.Invoke(this, new PluginEventArgs(manifest.Id, false, ex.Message));
        }
    }

    public async Task<bool> EnablePluginAsync(string pluginId, IDjPluginContext context)
    {
        // Check if already loaded
        var existing = _loaded.FirstOrDefault(p => p.Manifest.Id == pluginId);
        if (existing != null)
        {
            existing.IsEnabled = true;
            return true;
        }

        // Find manifest and load
        var manifest = _discovered.FirstOrDefault(m => m.Id == pluginId);
        if (manifest == null) return false;

        await LoadPluginAsync(manifest, context);
        return _loaded.Any(p => p.Manifest.Id == pluginId);
    }

    public bool DisablePlugin(string pluginId)
    {
        var plugin = _loaded.FirstOrDefault(p => p.Manifest.Id == pluginId);
        if (plugin == null) return false;

        UnloadPlugin(plugin);
        return true;
    }

    private void UnloadPlugin(LoadedPlugin plugin)
    {
        try
        {
            plugin.Instance.Shutdown();
        }
        catch { /* Ignore shutdown errors */ }

        _loaded.Remove(plugin);

        // Unload assembly context
        plugin.LoadContext?.Unload();

        PluginChanged?.Invoke(this, new PluginEventArgs(plugin.Manifest.Id, false));
    }

    public void UnloadAll()
    {
        foreach (var plugin in _loaded.ToList())
            UnloadPlugin(plugin);
    }

    public void NotifyTrackChanged(PulseDeck.Core.Models.Track? track)
    {
        foreach (var plugin in _loaded.Where(p => p.IsEnabled))
        {
            try
            {
                plugin.Instance.OnTrackChanged(track);
            }
            catch (Exception ex)
            {
                plugin.ErrorMessage = ex.Message;
            }
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        UnloadAll();
        GC.SuppressFinalize(this);
    }
}
