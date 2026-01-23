// ============================================================================
// PulseDeck - Dev Hub Entry Model
// Author: LAZYFROG-KZ | Website: kindware.dev
// Description: Lightweight metadata container for Dev Hub lists
// ============================================================================

namespace PulseDeck.UI.ViewModels;

/// <summary>
/// Represents a theme or plugin entry displayed in the Dev Hub.
/// </summary>
public sealed class DevHubEntry
{
    /// <summary>
    /// Display name for the entry.
    /// </summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Author or vendor label.
    /// </summary>
    public string Author { get; init; } = string.Empty;

    /// <summary>
    /// Semantic version string.
    /// </summary>
    public string Version { get; init; } = string.Empty;

    /// <summary>
    /// Current status (e.g., Built-in, Ready, Experimental).
    /// </summary>
    public string Status { get; init; } = string.Empty;
}
