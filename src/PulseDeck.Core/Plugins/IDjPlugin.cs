// ============================================================================
// PulseDeck - DJ Plugin Contract
// Author: LAZYFROG-KZ | Website: kindware.dev
// Description: Extensibility contract for DJ tooling modules
// ============================================================================

using PulseDeck.Core.Models;

namespace PulseDeck.Core.Plugins;

/// <summary>
/// Defines a DJ plugin that can extend the playback toolkit.
/// </summary>
public interface IDjPlugin
{
    /// <summary>
    /// Unique plugin identifier.
    /// </summary>
    string Id { get; }

    /// <summary>
    /// Display name for UI and diagnostics.
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Short description shown in the plugin registry.
    /// </summary>
    string Description { get; }

    /// <summary>
    /// Plugin semantic version.
    /// </summary>
    string Version { get; }

    /// <summary>
    /// Called when the plugin is loaded into the host.
    /// </summary>
    /// <param name="context">Host context provided by PulseDeck.</param>
    void Initialize(IDjPluginContext context);

    /// <summary>
    /// Handles track changes for plugins that need to respond to new audio.
    /// </summary>
    /// <param name="track">The currently active track.</param>
    void OnTrackChanged(Track? track);

    /// <summary>
    /// Called when the plugin is being unloaded.
    /// </summary>
    void Shutdown();
}
